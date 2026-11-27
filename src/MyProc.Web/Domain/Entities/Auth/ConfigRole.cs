using MyProc.Web.Domain.Entities.User;
using MyProc.Web.Domain.Enums;

namespace MyProc.Web.Domain.Entities.Auth;

/// <summary>
/// Master role configuration for internal company users.
/// </summary>
public class ConfigRole
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = string.Empty;

    public string RoleDescription { get; set; } = string.Empty;

    public RoleStatus StatusRole { get; set; } = RoleStatus.ACTIVE;

    public DateTimeOffset ModifyDate { get; set; } = DateTimeOffset.UtcNow;

    public string? ModifyBy { get; set; }

    public ICollection<MasterUser> Users { get; set; } = [];
}
