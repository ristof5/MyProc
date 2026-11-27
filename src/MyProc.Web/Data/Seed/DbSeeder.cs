using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyProc.Web.Domain.Entities.Auth;
using MyProc.Web.Domain.Entities.User;
using MyProc.Web.Domain.Enums;

namespace MyProc.Web.Data.Seed;

/// <summary>
/// Seeds default role configuration and initial Super Administrator account.
/// </summary>
public static class DbSeeder
{
    public const string DefaultMasterEmail = "superadmin@gmail.com";
    public const string DefaultMasterPassword = "Admin@123!";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<MasterUser>>();

        await SeedRolesAsync(db, cancellationToken);
        await SeedInitialMasterUserAsync(db, passwordHasher, cancellationToken);
    }

    private static async Task SeedRolesAsync(AppDbContext db, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var requiredRoles = new[]
        {
            new ConfigRole
            {
                RoleName = RoleNames.Master,
                RoleDescription = "Super Administrator",
                StatusRole = RoleStatus.ACTIVE,
                ModifyDate = now,
                ModifyBy = "system-seeder"
            },
            new ConfigRole
            {
                RoleName = RoleNames.User,
                RoleDescription = "Internal User / Requester",
                StatusRole = RoleStatus.ACTIVE,
                ModifyDate = now,
                ModifyBy = "system-seeder"
            },
            new ConfigRole
            {
                RoleName = RoleNames.Purchasing,
                RoleDescription = "Purchasing Team / Buyer",
                StatusRole = RoleStatus.ACTIVE,
                ModifyDate = now,
                ModifyBy = "system-seeder"
            }
        };

        var existingNames = await db.ConfigRoles
            .Select(r => r.RoleName)
            .ToListAsync(cancellationToken);

        var missingRoles = requiredRoles
            .Where(r => !existingNames.Contains(r.RoleName, StringComparer.OrdinalIgnoreCase))
            .ToList();

        if (missingRoles.Count > 0)
        {
            await db.ConfigRoles.AddRangeAsync(missingRoles, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private static async Task SeedInitialMasterUserAsync(
        AppDbContext db,
        IPasswordHasher<MasterUser> passwordHasher,
        CancellationToken cancellationToken)
    {
        if (await db.MasterUsers.AnyAsync(cancellationToken))
        {
            return;
        }

        var masterRole = await db.ConfigRoles
            .FirstAsync(r => r.RoleName == RoleNames.Master, cancellationToken);

        var now = DateTimeOffset.UtcNow;
        var admin = new MasterUser
        {
            RUserId = Guid.NewGuid().ToString("N"),
            Email = DefaultMasterEmail,
            FirstName = "Super",
            LastName = "Administrator",
            Site = null,
            Department = "IT / System",
            Position = "Super Administrator",
            RoleId = masterRole.RoleId,
            Status = UserStatus.ACTIVE,
            FlagInitialChangePassword = false,
            RequestDate = now,
            ApproveDate = now,
            ModifyDate = now,
            ModifyBy = "system-seeder"
        };

        admin.PasswordHash = passwordHasher.HashPassword(admin, DefaultMasterPassword);

        await db.MasterUsers.AddAsync(admin, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}
