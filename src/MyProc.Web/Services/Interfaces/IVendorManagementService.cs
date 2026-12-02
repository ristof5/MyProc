using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Auth;
using MyProc.Web.ViewModels.Vendors;

namespace MyProc.Web.Services.Interfaces;

/// <summary>
/// Manages external vendor accounts from the internal portal (Master and Purchasing).
/// </summary>
public interface IVendorManagementService
{
    Task<VendorIndexViewModel> GetVendorsAsync(
        string? searchTerm,
        VendorStatus? status,
        CancellationToken cancellationToken = default);

    Task<ServiceResult> CreateVendorAsync(CreateVendorViewModel model, CancellationToken cancellationToken = default);

    Task<EditVendorViewModel?> GetVendorForEditAsync(string rVendorId, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateVendorAsync(EditVendorViewModel model, CancellationToken cancellationToken = default);

    Task<ServiceResult> ApproveVendorAsync(string rVendorId, CancellationToken cancellationToken = default);

    Task<ServiceResult> RejectVendorAsync(string rVendorId, CancellationToken cancellationToken = default);

    Task<ServiceResult> ToggleActiveStatusAsync(string rVendorId, CancellationToken cancellationToken = default);

    Task<ResetVendorPasswordViewModel?> GetVendorForResetPasswordAsync(string rVendorId, CancellationToken cancellationToken = default);

    Task<ServiceResult> ResetVendorPasswordAsync(ResetVendorPasswordViewModel model, CancellationToken cancellationToken = default);
}
