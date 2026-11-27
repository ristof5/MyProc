using Microsoft.AspNetCore.Mvc.Rendering;
using MyProc.Web.Domain.Enums;
using MyProc.Web.Services.Auth;
using MyProc.Web.ViewModels.Users;

namespace MyProc.Web.Services.Interfaces;

/// <summary>
/// Provides Master-level user management, approval, status toggling, and password reset operations.
/// </summary>
public interface IUserManagementService
{
    Task<UserIndexViewModel> GetUsersAsync(
        string? searchTerm,
        int? roleId,
        UserStatus? status,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SelectListItem>> GetActiveRolesAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult> CreateUserAsync(CreateUserViewModel model, CancellationToken cancellationToken = default);

    Task<EditUserViewModel?> GetUserForEditAsync(string rUserId, CancellationToken cancellationToken = default);

    Task<ServiceResult> UpdateUserAsync(EditUserViewModel model, CancellationToken cancellationToken = default);

    Task<ServiceResult> ApproveUserAsync(string rUserId, CancellationToken cancellationToken = default);

    Task<ServiceResult> RejectUserAsync(string rUserId, CancellationToken cancellationToken = default);

    Task<ServiceResult> ToggleActiveStatusAsync(string rUserId, CancellationToken cancellationToken = default);

    Task<ResetPasswordViewModel?> GetUserForResetPasswordAsync(string rUserId, CancellationToken cancellationToken = default);

    Task<ServiceResult> ResetPasswordAsync(ResetPasswordViewModel model, CancellationToken cancellationToken = default);
}
