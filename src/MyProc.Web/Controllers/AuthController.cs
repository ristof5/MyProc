using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Interfaces;
using MyProc.Web.ViewModels.Auth;

namespace MyProc.Web.Controllers;

public class AuthController(
    IAuthService authService,
    ICurrentUserService currentUser) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (currentUser.IsAuthenticated && !currentUser.IsInRole(RoleNames.Vendor))
        {
            return RedirectToAction("Index", "Dashboard");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await authService.LoginInternalAsync(model, cancellationToken);
        if (!result.Succeeded || result.Principal is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Gagal login.");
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

        return RedirectToAction("Index", "Dashboard");
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Register(CancellationToken cancellationToken)
    {
        if (currentUser.IsAuthenticated && !currentUser.IsInRole(RoleNames.Vendor))
        {
            return RedirectToAction("Index", "Dashboard");
        }

        var vm = new RegisterViewModel
        {
            AvailableRoles = await authService.GetRegistrableRolesAsync(cancellationToken)
        };

        return View(vm);
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableRoles = await authService.GetRegistrableRolesAsync(cancellationToken);
            return View(model);
        }

        var result = await authService.RegisterInternalAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Pendaftaran gagal.");
            model.AvailableRoles = await authService.GetRegistrableRolesAsync(cancellationToken);
            return View(model);
        }

        TempData["SuccessMessage"] = "Pengajuan akun berhasil dikirim dan berstatus PENDING. Silakan tunggu persetujuan Super Administrator sebelum login.";
        return RedirectToAction(nameof(Login));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [Authorize(Roles = RoleNames.InternalRoles)]
    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [Authorize(Roles = RoleNames.InternalRoles)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (currentUser.UserId is null)
        {
            return RedirectToAction(nameof(Login));
        }

        var result = await authService.ChangePasswordAsync(currentUser.UserId.Value, model, cancellationToken);
        if (!result.Succeeded || result.Principal is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Gagal mengubah password.");
            return View(model);
        }

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            result.Principal);

        TempData["SuccessMessage"] = "Password berhasil diperbarui.";
        return RedirectToAction("Index", "Dashboard");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
