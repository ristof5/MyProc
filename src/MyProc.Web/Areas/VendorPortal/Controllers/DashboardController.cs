using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Interfaces;

namespace MyProc.Web.Areas.VendorPortal.Controllers;

[Area("VendorPortal")]
[Authorize(Roles = RoleNames.Vendor)]
public class DashboardController(IVendorAuthService vendorAuthService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await vendorAuthService.GetCurrentVendorDashboardAsync(cancellationToken);
        if (model is null)
        {
            return RedirectToAction("AccessDenied", "Auth", new { area = "VendorPortal" });
        }

        return View(model);
    }
}
