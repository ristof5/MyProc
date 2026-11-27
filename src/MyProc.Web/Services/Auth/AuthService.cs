using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyProc.Web.Data;
using MyProc.Web.Domain.Entities.User;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Interfaces;
using MyProc.Web.ViewModels.Auth;

namespace MyProc.Web.Services.Auth;

/// <summary>
/// Business logic for internal user login, self-registration, and password updates.
/// </summary>
public class AuthService(
    AppDbContext db,
    IPasswordHasher<MasterUser> passwordHasher) : IAuthService
{
    public async Task<AuthSignInResult> LoginInternalAsync(
        LoginViewModel model,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = NormalizeEmail(model.Email);

        var user = await db.MasterUsers
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null)
        {
            return AuthSignInResult.Failure("Email atau password tidak valid.");
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return AuthSignInResult.Failure("Email atau password tidak valid.");
        }

        switch (user.Status)
        {
            case UserStatus.PENDING:
                return AuthSignInResult.Failure("Akun Anda masih menunggu persetujuan Super Administrator.");
            case UserStatus.INACTIVE:
                return AuthSignInResult.Failure("Akun Anda sedang dinonaktifkan. Silakan hubungi Super Administrator.");
            case UserStatus.REJECT:
                return AuthSignInResult.Failure("Pengajuan akun Anda ditolak oleh Super Administrator.");
        }

        if (user.Role is null || user.Role.StatusRole != RoleStatus.ACTIVE)
        {
            return AuthSignInResult.Failure("Role akun Anda sedang tidak aktif.");
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, model.Password);
        }

        user.LastLoginAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        var principal = BuildInternalPrincipal(user, user.Role.RoleName);
        return AuthSignInResult.Success(principal, user.FlagInitialChangePassword);
    }

    public async Task<IReadOnlyList<SelectListItem>> GetRegistrableRolesAsync(
        CancellationToken cancellationToken = default)
    {
        return await db.ConfigRoles
            .AsNoTracking()
            .Where(r => r.StatusRole == RoleStatus.ACTIVE && r.RoleName != RoleNames.Master)
            .OrderBy(r => r.RoleId)
            .Select(r => new SelectListItem
            {
                Value = r.RoleId.ToString(),
                Text = $"{r.RoleName} — {r.RoleDescription}"
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceResult> RegisterInternalAsync(
        RegisterViewModel model,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = NormalizeEmail(model.Email);

        var emailExists = await db.MasterUsers
            .AnyAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (emailExists)
        {
            return ServiceResult.Failure("Email sudah terdaftar. Silakan gunakan email lain atau login.");
        }

        var selectedRole = await db.ConfigRoles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                r => r.RoleId == model.RoleId
                    && r.StatusRole == RoleStatus.ACTIVE
                    && r.RoleName != RoleNames.Master,
                cancellationToken);

        if (selectedRole is null)
        {
            return ServiceResult.Failure("Role yang dipilih tidak valid untuk pendaftaran.");
        }

        var now = DateTimeOffset.UtcNow;
        var newUser = new MasterUser
        {
            RUserId = Guid.NewGuid().ToString("N"),
            Email = normalizedEmail,
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Site = string.IsNullOrWhiteSpace(model.Site) ? null : model.Site.Trim(),
            Department = model.Department.Trim(),
            Position = model.Position.Trim(),
            RoleId = selectedRole.RoleId,
            Status = UserStatus.PENDING,
            FlagInitialChangePassword = false,
            RequestDate = now,
            ApproveDate = null,
            ModifyDate = now,
            ModifyBy = normalizedEmail
        };

        newUser.PasswordHash = passwordHasher.HashPassword(newUser, model.Password);

        await db.MasterUsers.AddAsync(newUser, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<AuthSignInResult> ChangePasswordAsync(
        int userId,
        ChangePasswordViewModel model,
        CancellationToken cancellationToken = default)
    {
        var user = await db.MasterUsers
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

        if (user is null || user.Role is null)
        {
            return AuthSignInResult.Failure("Data pengguna tidak ditemukan.");
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.CurrentPassword);
        if (verification == PasswordVerificationResult.Failed)
        {
            return AuthSignInResult.Failure("Password saat ini tidak sesuai.");
        }

        var now = DateTimeOffset.UtcNow;
        user.PasswordHash = passwordHasher.HashPassword(user, model.NewPassword);
        user.FlagInitialChangePassword = false;
        user.DateLastChangePassword = now;
        user.ModifyDate = now;
        user.ModifyBy = user.Email;

        await db.SaveChangesAsync(cancellationToken);

        var principal = BuildInternalPrincipal(user, user.Role.RoleName);
        return AuthSignInResult.Success(principal, mustChangePassword: false);
    }

    private static ClaimsPrincipal BuildInternalPrincipal(MasterUser user, string roleName)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypesEx.RUserId, user.RUserId),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, roleName),
            new(ClaimTypesEx.AccountScope, "Internal"),
            new(ClaimTypesEx.MustChangePassword, user.FlagInitialChangePassword.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
