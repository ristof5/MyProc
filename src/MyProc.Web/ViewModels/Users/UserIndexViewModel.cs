using Microsoft.AspNetCore.Mvc.Rendering;
using MyProc.Web.Domain.Enums;

namespace MyProc.Web.ViewModels.Users;

public class UserListItemViewModel
{
    public string RUserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Site { get; set; }
    public string Department { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public UserStatus Status { get; set; }
    public DateTimeOffset RequestDate { get; set; }
    public DateTimeOffset? ApproveDate { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
    public bool IsCurrentUser { get; set; }
}

public class UserIndexViewModel
{
    public string? SearchTerm { get; set; }
    public int? RoleId { get; set; }
    public UserStatus? Status { get; set; }

    public int TotalCount { get; set; }
    public int PendingCount { get; set; }
    public int ActiveCount { get; set; }
    public int InactiveCount { get; set; }
    public int RejectCount { get; set; }

    public IEnumerable<SelectListItem> Roles { get; set; } = [];
    public IReadOnlyList<UserListItemViewModel> Users { get; set; } = [];
}
