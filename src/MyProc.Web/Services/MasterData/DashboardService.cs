using Microsoft.EntityFrameworkCore;
using MyProc.Web.Data;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Interfaces;
using MyProc.Web.ViewModels.Dashboard;

namespace MyProc.Web.Services.MasterData;

/// <summary>
/// Queries summary metrics for the internal workspace dashboard.
/// </summary>
public class DashboardService(
    AppDbContext db,
    ICurrentUserService currentUser) : IDashboardService
{
    public async Task<DashboardViewModel> GetInternalDashboardAsync(CancellationToken cancellationToken = default)
    {
        var vm = new DashboardViewModel
        {
            FullName = currentUser.FullName ?? "-",
            Email = currentUser.Email ?? "-",
            Role = currentUser.Role ?? "-"
        };

        if (currentUser.IsInRole(RoleNames.Master))
        {
            var counts = await db.MasterUsers
                .AsNoTracking()
                .GroupBy(u => u.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            vm.TotalInternalUsers = counts.Sum(x => x.Count);
            vm.PendingUsersCount = counts.FirstOrDefault(x => x.Status == UserStatus.PENDING)?.Count ?? 0;
            vm.ActiveUsersCount = counts.FirstOrDefault(x => x.Status == UserStatus.ACTIVE)?.Count ?? 0;
        }

        if (currentUser.IsInRole(RoleNames.Master) || currentUser.IsInRole(RoleNames.Purchasing))
        {
            var vendorCounts = await db.MasterVendors
                .AsNoTracking()
                .GroupBy(v => v.ActiveStatus)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            vm.TotalVendors = vendorCounts.Sum(x => x.Count);
            vm.PendingVendorsCount = vendorCounts.FirstOrDefault(x => x.Status == VendorStatus.PENDING)?.Count ?? 0;
            vm.ActiveVendorsCount = vendorCounts.FirstOrDefault(x => x.Status == VendorStatus.ACTIVE)?.Count ?? 0;
        }

        return vm;
    }
}
