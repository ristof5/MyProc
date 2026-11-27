using System.ComponentModel.DataAnnotations.Schema;
using MyProc.Web.Domain.Entities.Auth;
using MyProc.Web.Domain.Enums;

namespace MyProc.Web.Domain.Entities.User;

/// <summary>
/// Internal company user account (Master, User, or Purchasing).
/// </summary>
public class MasterUser
{
    public int UserId { get; set; }

    public string RUserId { get; set; } = Guid.NewGuid().ToString("N");

    public string Email { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? Site { get; set; }

    public string Department { get; set; } = string.Empty;

    public string Position { get; set; } = string.Empty;

    public int RoleId { get; set; }

    public ConfigRole? Role { get; set; }

    public UserStatus Status { get; set; } = UserStatus.PENDING;

    public string PasswordHash { get; set; } = string.Empty;

    public bool FlagInitialChangePassword { get; set; }

    public DateTimeOffset? DateLastChangePassword { get; set; }

    public DateTimeOffset? LastLoginAt { get; set; }

    public DateTimeOffset RequestDate { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? ApproveDate { get; set; }

    public DateTimeOffset ModifyDate { get; set; } = DateTimeOffset.UtcNow;

    public string? ModifyBy { get; set; }

    [NotMapped]
    public string FullName => $"{FirstName} {LastName}".Trim();
}
