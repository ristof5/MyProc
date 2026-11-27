using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Interfaces;

namespace MyProc.Web.Controllers;

[Authorize(Roles = RoleNames.InternalRoles)]
public class DashboardController(IDashboardService dashboardService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await dashboardService.GetInternalDashboardAsync(cancellationToken);
        return View(model);
    }
}
