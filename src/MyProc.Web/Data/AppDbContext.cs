using Microsoft.EntityFrameworkCore;
using MyProc.Web.Domain.Entities.Auth;
using MyProc.Web.Domain.Entities.Master;
using MyProc.Web.Domain.Entities.User;

namespace MyProc.Web.Data;

/// <summary>
/// Application database context for MyProc using PostgreSQL.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ConfigRole> ConfigRoles => Set<ConfigRole>();

    public DbSet<MasterUser> MasterUsers => Set<MasterUser>();

    public DbSet<MasterVendor> MasterVendors => Set<MasterVendor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
