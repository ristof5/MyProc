using MyProc.Web.Areas.VendorPortal.ViewModels;
using MyProc.Web.Services.Auth;

namespace MyProc.Web.Services.Interfaces;

/// <summary>
/// Handles external vendor authentication, registration, password updates, and isolated dashboard retrieval.
/// </summary>
public interface IVendorAuthService
{
    Task<AuthSignInResult> LoginVendorAsync(VendorLoginViewModel model, CancellationToken cancellationToken = default);
    Task<ServiceResult> RegisterVendorAsync(VendorRegisterViewModel model, CancellationToken cancellationToken = default);
    Task<AuthSignInResult> ChangePasswordAsync(int vendorId, VendorChangePasswordViewModel model, CancellationToken cancellationToken = default);
    Task<VendorDashboardViewModel?> GetCurrentVendorDashboardAsync(CancellationToken cancellationToken = default);
}
