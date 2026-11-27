using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Interfaces;
using MyProc.Web.ViewModels.Users;

namespace MyProc.Web.Controllers;

[Authorize(Roles = RoleNames.Master)]
public class UsersController(IUserManagementService userService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? searchTerm,
        int? roleId,
        UserStatus? status,
        CancellationToken cancellationToken)
    {
        var model = await userService.GetUsersAsync(searchTerm, roleId, status, cancellationToken);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new CreateUserViewModel
        {
            AvailableRoles = await userService.GetActiveRolesAsync(cancellationToken)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableRoles = await userService.GetActiveRolesAsync(cancellationToken);
            return View(model);
        }

        var result = await userService.CreateUserAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Gagal membuat user.");
            model.AvailableRoles = await userService.GetActiveRolesAsync(cancellationToken);
            return View(model);
        }

        TempData["SuccessMessage"] = "User internal baru berhasil dibuat dengan status ACTIVE.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id, CancellationToken cancellationToken)
    {
        var model = await userService.GetUserForEditAsync(id, cancellationToken);
        if (model is null)
        {
            TempData["ErrorMessage"] = "Data user tidak ditemukan.";
            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableRoles = await userService.GetActiveRolesAsync(cancellationToken);
            return View(model);
        }

        var result = await userService.UpdateUserAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Gagal memperbarui data user.");
            model.AvailableRoles = await userService.GetActiveRolesAsync(cancellationToken);
            return View(model);
        }

        TempData["SuccessMessage"] = "Data user berhasil diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(string id, CancellationToken cancellationToken)
    {
        var result = await userService.ApproveUserAsync(id, cancellationToken);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] =
            result.Succeeded ? "Pengajuan user berhasil disetujui (ACTIVE)." : result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(string id, CancellationToken cancellationToken)
    {
        var result = await userService.RejectUserAsync(id, cancellationToken);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] =
            result.Succeeded ? "Pengajuan user ditolak (REJECT)." : result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(string id, CancellationToken cancellationToken)
    {
        var result = await userService.ToggleActiveStatusAsync(id, cancellationToken);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] =
            result.Succeeded ? "Status aktif user berhasil diubah." : result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ResetPassword(string id, CancellationToken cancellationToken)
    {
        var model = await userService.GetUserForResetPasswordAsync(id, cancellationToken);
        if (model is null)
        {
            TempData["ErrorMessage"] = "Data user tidak ditemukan.";
            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await userService.ResetPasswordAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Gagal mereset password.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Password user berhasil direset.";
        return RedirectToAction(nameof(Index));
    }
}
