using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyProc.Web.Areas.VendorPortal.ViewModels;
using MyProc.Web.Data;
using MyProc.Web.Domain.Entities.Master;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Interfaces;

namespace MyProc.Web.Services.Auth;

/// <summary>
/// Business logic for external vendor portal login, self-registration, and row-level isolated dashboard access.
/// </summary>
public class VendorAuthService(
    AppDbContext db,
    IPasswordHasher<MasterVendor> passwordHasher,
    ICurrentUserService currentUser) : IVendorAuthService
{
    public async Task<AuthSignInResult> LoginVendorAsync(
        VendorLoginViewModel model,
        CancellationToken cancellationToken = default)
    {
        var rawIdentifier = model.LoginIdentifier.Trim();
        var lowerEmail = rawIdentifier.ToLowerInvariant();
        var upperCode = rawIdentifier.ToUpperInvariant();

        var vendor = await db.MasterVendors
            .FirstOrDefaultAsync(
                v => v.Email == lowerEmail || v.VendorLoginCode == upperCode,
                cancellationToken);

        if (vendor is null)
        {
            return AuthSignInResult.Failure("Kode vendor / email atau password tidak valid.");
        }

        var verification = passwordHasher.VerifyHashedPassword(vendor, vendor.PasswordHash, model.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return AuthSignInResult.Failure("Kode vendor / email atau password tidak valid.");
        }

        switch (vendor.ActiveStatus)
        {
            case VendorStatus.PENDING:
                return AuthSignInResult.Failure("Akun vendor Anda masih menunggu persetujuan tim Purchasing / Super Administrator.");
            case VendorStatus.INACTIVE:
                return AuthSignInResult.Failure("Akun vendor Anda sedang dinonaktifkan. Silakan hubungi tim Purchasing.");
            case VendorStatus.REJECT:
                return AuthSignInResult.Failure("Pengajuan akun vendor Anda ditolak.");
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            vendor.PasswordHash = passwordHasher.HashPassword(vendor, model.Password);
        }

        vendor.LastLoginAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        var principal = BuildVendorPrincipal(vendor);
        return AuthSignInResult.Success(principal, vendor.FlagInitialChangePassword);
    }

    public async Task<ServiceResult> RegisterVendorAsync(
        VendorRegisterViewModel model,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = model.Email.Trim().ToLowerInvariant();

        if (await db.MasterVendors.AnyAsync(v => v.Email == normalizedEmail, cancellationToken))
        {
            return ServiceResult.Failure("Email sudah terdaftar sebagai vendor.");
        }

        var now = DateTimeOffset.UtcNow;
        var vendor = new MasterVendor
        {
            RVendorId = Guid.NewGuid().ToString("N"),
            VendorLoginCode = null,
            VendorName = model.VendorName.Trim(),
            Email = normalizedEmail,
            FlagInitialChangePassword = false,
            ActiveStatus = VendorStatus.PENDING,
            RequestDate = now,
            ApproveDate = null,
            ModifyDate = now,
            ModifyBy = normalizedEmail
        };

        vendor.PasswordHash = passwordHasher.HashPassword(vendor, model.Password);

        await db.MasterVendors.AddAsync(vendor, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<AuthSignInResult> ChangePasswordAsync(
        int vendorId,
        VendorChangePasswordViewModel model,
        CancellationToken cancellationToken = default)
    {
        var vendor = await db.MasterVendors
            .FirstOrDefaultAsync(v => v.VendorId == vendorId, cancellationToken);

        if (vendor is null)
        {
            return AuthSignInResult.Failure("Data vendor tidak ditemukan.");
        }

        var verification = passwordHasher.VerifyHashedPassword(vendor, vendor.PasswordHash, model.CurrentPassword);
        if (verification == PasswordVerificationResult.Failed)
        {
            return AuthSignInResult.Failure("Password saat ini tidak sesuai.");
        }

        var now = DateTimeOffset.UtcNow;
        vendor.PasswordHash = passwordHasher.HashPassword(vendor, model.NewPassword);
        vendor.FlagInitialChangePassword = false;
        vendor.DateLastChangePassword = now;
        vendor.ModifyDate = now;
        vendor.ModifyBy = vendor.Email;

        await db.SaveChangesAsync(cancellationToken);

        var principal = BuildVendorPrincipal(vendor);
        return AuthSignInResult.Success(principal, mustChangePassword: false);
    }

    public async Task<VendorDashboardViewModel?> GetCurrentVendorDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        if (currentUser.VendorId is null || !currentUser.IsInRole(RoleNames.Vendor))
        {
            return null;
        }

        var vendorId = currentUser.VendorId.Value;

        return await db.MasterVendors
            .AsNoTracking()
            .Where(v => v.VendorId == vendorId)
            .Select(v => new VendorDashboardViewModel
            {
                VendorId = v.VendorId,
                VendorLoginCode = v.VendorLoginCode ?? "-",
                VendorName = v.VendorName,
                Email = v.Email,
                ActiveStatus = v.ActiveStatus,
                LastLoginAt = v.LastLoginAt
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static ClaimsPrincipal BuildVendorPrincipal(MasterVendor vendor)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, vendor.VendorId.ToString()),
            new(ClaimTypesEx.RUserId, vendor.RVendorId),
            new(ClaimTypes.Email, vendor.Email),
            new(ClaimTypes.Name, vendor.VendorName),
            new(ClaimTypes.Role, RoleNames.Vendor),
            new(ClaimTypesEx.AccountScope, "Vendor"),
            new(ClaimTypesEx.VendorId, vendor.VendorId.ToString()),
            new(ClaimTypesEx.MustChangePassword, vendor.FlagInitialChangePassword.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }
}
