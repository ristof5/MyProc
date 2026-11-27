using Microsoft.AspNetCore.Mvc.Rendering;
using MyProc.Web.Services.Auth;
using MyProc.Web.ViewModels.Auth;

namespace MyProc.Web.Services.Interfaces;

/// <summary>
/// Handles internal user authentication, registration, and password changes.
/// </summary>
public interface IAuthService
{
    Task<AuthSignInResult> LoginInternalAsync(LoginViewModel model, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SelectListItem>> GetRegistrableRolesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult> RegisterInternalAsync(RegisterViewModel model, CancellationToken cancellationToken = default);
    Task<AuthSignInResult> ChangePasswordAsync(int userId, ChangePasswordViewModel model, CancellationToken cancellationToken = default);
}
