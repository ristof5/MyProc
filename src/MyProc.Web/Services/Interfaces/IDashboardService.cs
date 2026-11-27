using MyProc.Web.ViewModels.Dashboard;

namespace MyProc.Web.Services.Interfaces;

/// <summary>
/// Provides summary data for internal dashboards.
/// </summary>
public interface IDashboardService
{
    Task<DashboardViewModel> GetInternalDashboardAsync(CancellationToken cancellationToken = default);
}
