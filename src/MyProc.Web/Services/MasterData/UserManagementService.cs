using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyProc.Web.Data;
using MyProc.Web.Domain.Entities.User;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Auth;
using MyProc.Web.Services.Interfaces;
using MyProc.Web.ViewModels.Users;

namespace MyProc.Web.Services.MasterData;

/// <summary>
/// Manages internal user lifecycle, approvals, and credentials for Super Administrators.
/// </summary>
public class UserManagementService(
    AppDbContext db,
    IPasswordHasher<MasterUser> passwordHasher,
    ICurrentUserService currentUser) : IUserManagementService
{
    public async Task<UserIndexViewModel> GetUsersAsync(
        string? searchTerm,
        int? roleId,
        UserStatus? status,
        CancellationToken cancellationToken = default)
    {
        var statusCounts = await db.MasterUsers
            .AsNoTracking()
            .GroupBy(u => u.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var query = db.MasterUsers
            .AsNoTracking()
            .Include(u => u.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var pattern = $"%{searchTerm.Trim()}%";
            query = query.Where(u =>
                EF.Functions.ILike(u.Email, pattern) ||
                EF.Functions.ILike(u.FirstName, pattern) ||
                EF.Functions.ILike(u.LastName, pattern) ||
                EF.Functions.ILike(u.Department, pattern) ||
                EF.Functions.ILike(u.Position, pattern));
        }

        if (roleId.HasValue)
        {
            query = query.Where(u => u.RoleId == roleId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(u => u.Status == status.Value);
        }

        var currentUserId = currentUser.UserId;

        var users = await query
            .OrderBy(u => u.Status == UserStatus.PENDING ? 0 : 1)
            .ThenByDescending(u => u.RequestDate)
            .Select(u => new UserListItemViewModel
            {
                RUserId = u.RUserId,
                Email = u.Email,
                FullName = u.FirstName + " " + u.LastName,
                Site = u.Site,
                Department = u.Department,
                Position = u.Position,
                RoleName = u.Role != null ? u.Role.RoleName : "-",
                Status = u.Status,
                RequestDate = u.RequestDate,
                ApproveDate = u.ApproveDate,
                LastLoginAt = u.LastLoginAt,
                IsCurrentUser = currentUserId.HasValue && u.UserId == currentUserId.Value
            })
            .ToListAsync(cancellationToken);

        return new UserIndexViewModel
        {
            SearchTerm = searchTerm,
            RoleId = roleId,
            Status = status,
            TotalCount = statusCounts.Sum(x => x.Count),
            PendingCount = statusCounts.FirstOrDefault(x => x.Status == UserStatus.PENDING)?.Count ?? 0,
            ActiveCount = statusCounts.FirstOrDefault(x => x.Status == UserStatus.ACTIVE)?.Count ?? 0,
            InactiveCount = statusCounts.FirstOrDefault(x => x.Status == UserStatus.INACTIVE)?.Count ?? 0,
            RejectCount = statusCounts.FirstOrDefault(x => x.Status == UserStatus.REJECT)?.Count ?? 0,
            Roles = await GetActiveRolesAsync(cancellationToken),
            Users = users
        };
    }

    public async Task<IReadOnlyList<SelectListItem>> GetActiveRolesAsync(CancellationToken cancellationToken = default)
    {
        return await db.ConfigRoles
            .AsNoTracking()
            .Where(r => r.StatusRole == RoleStatus.ACTIVE)
            .OrderBy(r => r.RoleId)
            .Select(r => new SelectListItem
            {
                Value = r.RoleId.ToString(),
                Text = $"{r.RoleName} — {r.RoleDescription}"
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceResult> CreateUserAsync(
        CreateUserViewModel model,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = NormalizeEmail(model.Email);

        if (await db.MasterUsers.AnyAsync(u => u.Email == normalizedEmail, cancellationToken))
        {
            return ServiceResult.Failure("Email sudah terdaftar. Gunakan email lain.");
        }

        var roleExists = await db.ConfigRoles
            .AnyAsync(r => r.RoleId == model.RoleId && r.StatusRole == RoleStatus.ACTIVE, cancellationToken);

        if (!roleExists)
        {
            return ServiceResult.Failure("Role yang dipilih tidak ditemukan atau tidak aktif.");
        }

        var now = DateTimeOffset.UtcNow;
        var user = new MasterUser
        {
            RUserId = Guid.NewGuid().ToString("N"),
            Email = normalizedEmail,
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Site = NormalizeOptional(model.Site),
            Department = model.Department.Trim(),
            Position = model.Position.Trim(),
            RoleId = model.RoleId,
            Status = UserStatus.ACTIVE,
            FlagInitialChangePassword = model.RequirePasswordChange,
            RequestDate = now,
            ApproveDate = now,
            ModifyDate = now,
            ModifyBy = currentUser.Email
        };

        user.PasswordHash = passwordHasher.HashPassword(user, model.Password);

        await db.MasterUsers.AddAsync(user, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<EditUserViewModel?> GetUserForEditAsync(
        string rUserId,
        CancellationToken cancellationToken = default)
    {
        var user = await db.MasterUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.RUserId == rUserId, cancellationToken);

        if (user is null)
        {
            return null;
        }

        return new EditUserViewModel
        {
            RUserId = user.RUserId,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Site = user.Site,
            Department = user.Department,
            Position = user.Position,
            RoleId = user.RoleId,
            CurrentStatus = user.Status,
            AvailableRoles = await GetActiveRolesAsync(cancellationToken)
        };
    }

    public async Task<ServiceResult> UpdateUserAsync(
        EditUserViewModel model,
        CancellationToken cancellationToken = default)
    {
        var user = await db.MasterUsers
            .FirstOrDefaultAsync(u => u.RUserId == model.RUserId, cancellationToken);

        if (user is null)
        {
            return ServiceResult.Failure("Data user tidak ditemukan.");
        }

        var normalizedEmail = NormalizeEmail(model.Email);
        var emailUsedByOther = await db.MasterUsers
            .AnyAsync(u => u.Email == normalizedEmail && u.UserId != user.UserId, cancellationToken);

        if (emailUsedByOther)
        {
            return ServiceResult.Failure("Email sudah digunakan oleh user lain.");
        }

        var selectedRole = await db.ConfigRoles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.RoleId == model.RoleId && r.StatusRole == RoleStatus.ACTIVE, cancellationToken);

        if (selectedRole is null)
        {
            return ServiceResult.Failure("Role yang dipilih tidak ditemukan atau tidak aktif.");
        }

        if (currentUser.UserId == user.UserId && selectedRole.RoleName != RoleNames.Master)
        {
            return ServiceResult.Failure("Anda tidak dapat mengubah role akun Master Anda sendiri.");
        }

        user.Email = normalizedEmail;
        user.FirstName = model.FirstName.Trim();
        user.LastName = model.LastName.Trim();
        user.Site = NormalizeOptional(model.Site);
        user.Department = model.Department.Trim();
        user.Position = model.Position.Trim();
        user.RoleId = selectedRole.RoleId;
        user.ModifyDate = DateTimeOffset.UtcNow;
        user.ModifyBy = currentUser.Email;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ApproveUserAsync(string rUserId, CancellationToken cancellationToken = default)
    {
        var user = await db.MasterUsers
            .FirstOrDefaultAsync(u => u.RUserId == rUserId, cancellationToken);

        if (user is null)
        {
            return ServiceResult.Failure("Data user tidak ditemukan.");
        }

        if (user.Status != UserStatus.PENDING)
        {
            return ServiceResult.Failure("Hanya akun berstatus PENDING yang dapat disetujui.");
        }

        var now = DateTimeOffset.UtcNow;
        user.Status = UserStatus.ACTIVE;
        user.ApproveDate = now;
        user.ModifyDate = now;
        user.ModifyBy = currentUser.Email;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> RejectUserAsync(string rUserId, CancellationToken cancellationToken = default)
    {
        var user = await db.MasterUsers
            .FirstOrDefaultAsync(u => u.RUserId == rUserId, cancellationToken);

        if (user is null)
        {
            return ServiceResult.Failure("Data user tidak ditemukan.");
        }

        if (user.Status != UserStatus.PENDING)
        {
            return ServiceResult.Failure("Hanya akun berstatus PENDING yang dapat ditolak.");
        }

        user.Status = UserStatus.REJECT;
        user.ModifyDate = DateTimeOffset.UtcNow;
        user.ModifyBy = currentUser.Email;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ToggleActiveStatusAsync(string rUserId, CancellationToken cancellationToken = default)
    {
        var user = await db.MasterUsers
            .FirstOrDefaultAsync(u => u.RUserId == rUserId, cancellationToken);

        if (user is null)
        {
            return ServiceResult.Failure("Data user tidak ditemukan.");
        }

        if (currentUser.UserId == user.UserId)
        {
            return ServiceResult.Failure("Anda tidak dapat menonaktifkan akun Anda sendiri.");
        }

        if (user.Status != UserStatus.ACTIVE && user.Status != UserStatus.INACTIVE)
        {
            return ServiceResult.Failure("Hanya akun ACTIVE atau INACTIVE yang dapat diubah status aktifnya.");
        }

        user.Status = user.Status == UserStatus.ACTIVE ? UserStatus.INACTIVE : UserStatus.ACTIVE;
        user.ModifyDate = DateTimeOffset.UtcNow;
        user.ModifyBy = currentUser.Email;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    public async Task<ResetPasswordViewModel?> GetUserForResetPasswordAsync(
        string rUserId,
        CancellationToken cancellationToken = default)
    {
        var user = await db.MasterUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.RUserId == rUserId, cancellationToken);

        if (user is null)
        {
            return null;
        }

        return new ResetPasswordViewModel
        {
            RUserId = user.RUserId,
            UserFullName = user.FullName,
            UserEmail = user.Email,
            RequirePasswordChange = true
        };
    }

    public async Task<ServiceResult> ResetPasswordAsync(
        ResetPasswordViewModel model,
        CancellationToken cancellationToken = default)
    {
        var user = await db.MasterUsers
            .FirstOrDefaultAsync(u => u.RUserId == model.RUserId, cancellationToken);

        if (user is null)
        {
            return ServiceResult.Failure("Data user tidak ditemukan.");
        }

        var now = DateTimeOffset.UtcNow;
        user.PasswordHash = passwordHasher.HashPassword(user, model.NewPassword);
        user.FlagInitialChangePassword = model.RequirePasswordChange;
        user.DateLastChangePassword = now;
        user.ModifyDate = now;
        user.ModifyBy = currentUser.Email;

        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success();
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
