using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Models;
using MyProc.Web.Services.Interfaces;

namespace MyProc.Web.Controllers;

public class HomeController(ICurrentUserService currentUser) : Controller
{
    public IActionResult Index()
    {
        if (!currentUser.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (currentUser.IsInRole(RoleNames.Vendor))
        {
            return RedirectToAction("Index", "Dashboard", new { area = "VendorPortal" });
        }

        return RedirectToAction("Index", "Dashboard");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
