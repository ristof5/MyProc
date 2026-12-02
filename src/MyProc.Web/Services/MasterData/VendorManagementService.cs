using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyProc.Web.Data;
using MyProc.Web.Domain.Entities.Master;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Auth;
using MyProc.Web.Services.Interfaces;
using MyProc.Web.ViewModels.Vendors;

namespace MyProc.Web.Services.MasterData;

/// <summary>
/// Internal management service for <see cref="MasterVendor"/> accounts.
/// </summary>
public class VendorManagementService(
    AppDbContext db,
    IPasswordHasher<MasterVendor> passwordHasher,
    ICurrentUserService currentUser) : IVendorManagementService
{
    public async Task<VendorIndexViewModel> GetVendorsAsync(
        string? searchTerm,
        VendorStatus? status,
        CancellationToken cancellationToken = default)
    {
        var counts = await db.MasterVendors
            .AsNoTracking()
            .GroupBy(v => v.ActiveStatus)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var query = db.MasterVendors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var pattern = $"%{searchTerm.Trim()}%";
            query = query.Where(v =>
                EF.Functions.ILike(v.VendorName, pattern) ||
                EF.Functions.ILike(v.Email, pattern) ||
                (v.VendorLoginCode != null && EF.Functions.ILike(v.VendorLoginCode, pattern)));
        }

        if (status.HasValue)
        {
            query = query.Where(v => v.ActiveStatus == status.Value);
        }

        var vendors = await query
            .OrderBy(v => v.ActiveStatus == VendorStatus.PENDING ? 0 : 1)
            .ThenByDescending(v => v.RequestDate)
            .Select(v => new VendorListItemViewModel
            {
                RVendorId = v.RVendorId,
                VendorLoginCode = v.VendorLoginCode,
                VendorName = v.VendorName,
                Email = v.Email,
                ActiveStatus = v.ActiveStatus,
                RequestDate = v.RequestDate,
                ApproveDate = v.ApproveDate,
                LastLoginAt = v.LastLoginAt
            })
            .ToListAsync(cancellationToken);

        return new VendorIndexViewModel
        {
            SearchTerm = searchTerm,
            Status = status,
            TotalCount = counts.Sum(x => x.Count),
            PendingCount = counts.FirstOrDefault(x => x.Status == VendorStatus.PENDING)?.Count ?? 0,
            ActiveCount = counts.FirstOrDefault(x => x.Status == VendorStatus.ACTIVE)?.Count ?? 0,
            InactiveCount = counts.FirstOrDefault(x => x.Status == VendorStatus.INACTIVE)?.Count ?? 0,
            RejectCount = counts.FirstOrDefault(x => x.Status == VendorStatus.REJECT)?.Count ?? 0,
            Vendors = vendors
        };
    }

    public async Task<ServiceResult> CreateVendorAsync(
        CreateVendorViewModel model,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = NormalizeEmail(model.Email);
        if (await db.MasterVendors.AnyAsync(v => v.Email == normalizedEmail, cancellationToken))
        {
            return ServiceResult.Failure("Email vendor sudah terdaftar.");
        }

        var loginCode = NormalizeCode(model.VendorLoginCode);
        if (!string.IsNullOrEmpty(loginCode))
        {
            if (await db.MasterVendors.AnyAsync(v => v.VendorLoginCode == loginCode, cancellationToken))
            {
                return ServiceResult.Failure("Kode login vendor sudah digunakan.");
            }
        }
        else
        {
            loginCode = await GenerateUniqueVendorCodeAsync(cancellationToken);
        }

        var now = DateTimeOffset.UtcNow;
        var vendor = new MasterVendor
        {
            RVendorId = Guid.NewGuid().ToString("N"),
            VendorLoginCode = loginCode,
            VendorName = model.VendorName.Trim(),
            Email = normalizedEmail,
            FlagInitialChangePassword = model.RequirePasswordChange,
            ActiveStatus = VendorStatus.ACTIVE,
            RequestDate = now,
            ApproveDate = now,
            ModifyDate = now,
            ModifyBy = currentUser.Email
        };

        vendor.PasswordHash = passwordHasher.HashPassword(vendor, model.Password);

        await db.MasterVendors.AddAsync(vendor, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<EditVendorViewModel?> GetVendorForEditAsync(
        string rVendorId,
        CancellationToken cancellationToken = default)
    {
        var vendor = await db.MasterVendors
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.RVendorId == rVendorId, cancellationToken);

        if (vendor is null)
        {
            return null;
        }

        return new EditVendorViewModel
        {
            RVendorId = vendor.RVendorId,
            VendorLoginCode = vendor.VendorLoginCode,
            VendorName = vendor.VendorName,
            Email = vendor.Email,
            CurrentStatus = vendor.ActiveStatus
        };
    }

    public async Task<ServiceResult> UpdateVendorAsync(
        EditVendorViewModel model,
        CancellationToken cancellationToken = default)
    {
        var vendor = await db.MasterVendors
            .FirstOrDefaultAsync(v => v.RVendorId == model.RVendorId, cancellationToken);

        if (vendor is null)
        {
            return ServiceResult.Failure("Data vendor tidak ditemukan.");
        }

        var normalizedEmail = NormalizeEmail(model.Email);
        var emailExists = await db.MasterVendors
            .AnyAsync(v => v.Email == normalizedEmail && v.VendorId != vendor.VendorId, cancellationToken);

        if (emailExists)
        {
            return ServiceResult.Failure("Email sudah digunakan oleh vendor lain.");
        }

        var loginCode = NormalizeCode(model.VendorLoginCode);
        if (!string.IsNullOrEmpty(loginCode))
        {
            var codeExists = await db.MasterVendors
                .AnyAsync(v => v.VendorLoginCode == loginCode && v.VendorId != vendor.VendorId, cancellationToken);

            if (codeExists)
            {
                return ServiceResult.Failure("Kode login vendor sudah digunakan oleh vendor lain.");
            }
        }
        else if (vendor.ActiveStatus == VendorStatus.ACTIVE)
        {
            return ServiceResult.Failure("Kode login wajib diisi untuk vendor yang berstatus ACTIVE.");
        }

        vendor.VendorLoginCode = loginCode;
        vendor.VendorName = model.VendorName.Trim();
        vendor.Email = normalizedEmail;
        vendor.ModifyDate = DateTimeOffset.UtcNow;
        vendor.ModifyBy = currentUser.Email;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ApproveVendorAsync(
        string rVendorId,
        CancellationToken cancellationToken = default)
    {
        var vendor = await db.MasterVendors
            .FirstOrDefaultAsync(v => v.RVendorId == rVendorId, cancellationToken);

        if (vendor is null)
        {
            return ServiceResult.Failure("Data vendor tidak ditemukan.");
        }

        if (vendor.ActiveStatus != VendorStatus.PENDING)
        {
            return ServiceResult.Failure("Hanya vendor berstatus PENDING yang dapat disetujui.");
        }

        var now = DateTimeOffset.UtcNow;
        if (string.IsNullOrWhiteSpace(vendor.VendorLoginCode))
        {
            vendor.VendorLoginCode = await GenerateUniqueVendorCodeAsync(cancellationToken);
        }

        vendor.ActiveStatus = VendorStatus.ACTIVE;
        vendor.ApproveDate = now;
        vendor.ModifyDate = now;
        vendor.ModifyBy = currentUser.Email;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> RejectVendorAsync(
        string rVendorId,
        CancellationToken cancellationToken = default)
    {
        var vendor = await db.MasterVendors
            .FirstOrDefaultAsync(v => v.RVendorId == rVendorId, cancellationToken);

        if (vendor is null)
        {
            return ServiceResult.Failure("Data vendor tidak ditemukan.");
        }

        if (vendor.ActiveStatus != VendorStatus.PENDING)
        {
            return ServiceResult.Failure("Hanya vendor berstatus PENDING yang dapat ditolak.");
        }

        vendor.ActiveStatus = VendorStatus.REJECT;
        vendor.ModifyDate = DateTimeOffset.UtcNow;
        vendor.ModifyBy = currentUser.Email;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ToggleActiveStatusAsync(
        string rVendorId,
        CancellationToken cancellationToken = default)
    {
        var vendor = await db.MasterVendors
            .FirstOrDefaultAsync(v => v.RVendorId == rVendorId, cancellationToken);

        if (vendor is null)
        {
            return ServiceResult.Failure("Data vendor tidak ditemukan.");
        }

        if (vendor.ActiveStatus != VendorStatus.ACTIVE && vendor.ActiveStatus != VendorStatus.INACTIVE)
        {
            return ServiceResult.Failure("Hanya vendor ACTIVE atau INACTIVE yang dapat diubah status aktifnya.");
        }

        vendor.ActiveStatus = vendor.ActiveStatus == VendorStatus.ACTIVE
            ? VendorStatus.INACTIVE
            : VendorStatus.ACTIVE;
        vendor.ModifyDate = DateTimeOffset.UtcNow;
        vendor.ModifyBy = currentUser.Email;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ResetVendorPasswordViewModel?> GetVendorForResetPasswordAsync(
        string rVendorId,
        CancellationToken cancellationToken = default)
    {
        var vendor = await db.MasterVendors
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.RVendorId == rVendorId, cancellationToken);

        if (vendor is null)
        {
            return null;
        }

        return new ResetVendorPasswordViewModel
        {
            RVendorId = vendor.RVendorId,
            VendorName = vendor.VendorName,
            VendorEmail = vendor.Email,
            RequirePasswordChange = true
        };
    }

    public async Task<ServiceResult> ResetVendorPasswordAsync(
        ResetVendorPasswordViewModel model,
        CancellationToken cancellationToken = default)
    {
        var vendor = await db.MasterVendors
            .FirstOrDefaultAsync(v => v.RVendorId == model.RVendorId, cancellationToken);

        if (vendor is null)
        {
            return ServiceResult.Failure("Data vendor tidak ditemukan.");
        }

        var now = DateTimeOffset.UtcNow;
        vendor.PasswordHash = passwordHasher.HashPassword(vendor, model.NewPassword);
        vendor.FlagInitialChangePassword = model.RequirePasswordChange;
        vendor.DateLastChangePassword = now;
        vendor.ModifyDate = now;
        vendor.ModifyBy = currentUser.Email;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    private async Task<string> GenerateUniqueVendorCodeAsync(CancellationToken cancellationToken)
    {
        var nextNumber = (await db.MasterVendors.MaxAsync(v => (int?)v.VendorId, cancellationToken) ?? 0) + 1;

        while (true)
        {
            var candidate = $"VND-{nextNumber:D4}";
            var exists = await db.MasterVendors.AnyAsync(v => v.VendorLoginCode == candidate, cancellationToken);
            if (!exists)
            {
                return candidate;
            }
            nextNumber++;
        }
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static string? NormalizeCode(string? code) =>
        string.IsNullOrWhiteSpace(code) ? null : code.Trim().ToUpperInvariant();
}
