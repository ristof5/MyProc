using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProc.Web.Areas.VendorPortal.ViewModels;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Interfaces;

namespace MyProc.Web.Areas.VendorPortal.Controllers;

[Area("VendorPortal")]
public class AuthController(
    IVendorAuthService vendorAuthService,
    ICurrentUserService currentUser) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (currentUser.IsAuthenticated && currentUser.IsInRole(RoleNames.Vendor))
        {
            return RedirectToAction("Index", "Dashboard", new { area = "VendorPortal" });
        }

        return View(new VendorLoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(VendorLoginViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await vendorAuthService.LoginVendorAsync(model, cancellationToken);
        if (!result.Succeeded || result.Principal is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Gagal login ke Vendor Portal.");
            return View(model);
        }

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = model.RememberMe,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(model.RememberMe ? 24 * 7 : 8)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            result.Principal,
            authProperties);

        if (result.MustChangePassword)
        {
            TempData["WarningMessage"] = "Untuk keamanan, silakan ubah password awal Anda terlebih dahulu.";
            return RedirectToAction(nameof(ChangePassword));
        }

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return LocalRedirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Dashboard", new { area = "VendorPortal" });
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (currentUser.IsAuthenticated && currentUser.IsInRole(RoleNames.Vendor))
        {
            return RedirectToAction("Index", "Dashboard", new { area = "VendorPortal" });
        }

        return View(new VendorRegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(VendorRegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await vendorAuthService.RegisterVendorAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Pendaftaran vendor gagal.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Pendaftaran vendor berhasil dikirim dan berstatus PENDING. Silakan tunggu persetujuan tim Purchasing.";
        return RedirectToAction(nameof(Login));
    }

    [Authorize(Roles = RoleNames.Vendor)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [Authorize(Roles = RoleNames.Vendor)]
    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new VendorChangePasswordViewModel());
    }

    [Authorize(Roles = RoleNames.Vendor)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(VendorChangePasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (currentUser.VendorId is null)
        {
            return RedirectToAction(nameof(Login));
        }

        var result = await vendorAuthService.ChangePasswordAsync(currentUser.VendorId.Value, model, cancellationToken);
        if (!result.Succeeded || result.Principal is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Gagal mengubah password.");
            return View(model);
        }

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            result.Principal);

        TempData["SuccessMessage"] = "Password akun vendor berhasil diperbarui.";
        return RedirectToAction("Index", "Dashboard", new { area = "VendorPortal" });
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
