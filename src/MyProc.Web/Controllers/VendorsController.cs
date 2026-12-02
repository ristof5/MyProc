using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Interfaces;
using MyProc.Web.ViewModels.Vendors;

namespace MyProc.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Master},{RoleNames.Purchasing}")]
public class VendorsController(IVendorManagementService vendorService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? searchTerm,
        VendorStatus? status,
        CancellationToken cancellationToken)
    {
        var model = await vendorService.GetVendorsAsync(searchTerm, status, cancellationToken);
        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateVendorViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateVendorViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await vendorService.CreateVendorAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Gagal menambahkan vendor.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Akun vendor baru berhasil dibuat dengan status ACTIVE.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id, CancellationToken cancellationToken)
    {
        var model = await vendorService.GetVendorForEditAsync(id, cancellationToken);
        if (model is null)
        {
            TempData["ErrorMessage"] = "Data vendor tidak ditemukan.";
            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditVendorViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await vendorService.UpdateVendorAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Gagal memperbarui data vendor.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Data vendor berhasil diperbarui.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(string id, CancellationToken cancellationToken)
    {
        var result = await vendorService.ApproveVendorAsync(id, cancellationToken);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] =
            result.Succeeded ? "Vendor berhasil disetujui (ACTIVE)." : result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(string id, CancellationToken cancellationToken)
    {
        var result = await vendorService.RejectVendorAsync(id, cancellationToken);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] =
            result.Succeeded ? "Pengajuan vendor ditolak (REJECT)." : result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(string id, CancellationToken cancellationToken)
    {
        var result = await vendorService.ToggleActiveStatusAsync(id, cancellationToken);
        TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] =
            result.Succeeded ? "Status aktif vendor berhasil diubah." : result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ResetPassword(string id, CancellationToken cancellationToken)
    {
        var model = await vendorService.GetVendorForResetPasswordAsync(id, cancellationToken);
        if (model is null)
        {
            TempData["ErrorMessage"] = "Data vendor tidak ditemukan.";
            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetVendorPasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await vendorService.ResetVendorPasswordAsync(model, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Gagal mereset password vendor.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Password vendor berhasil direset.";
        return RedirectToAction(nameof(Index));
    }
}
