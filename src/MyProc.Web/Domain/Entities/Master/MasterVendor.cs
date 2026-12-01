using MyProc.Web.Domain.Enums;

namespace MyProc.Web.Domain.Entities.Master;

/// <summary>
/// External vendor account and core authentication entity (expanded with business fields in Phase 2).
/// </summary>
public class MasterVendor
{
    public int VendorId { get; set; }

    public string RVendorId { get; set; } = Guid.NewGuid().ToString("N");

    public string? VendorLoginCode { get; set; }

    public string VendorName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool FlagInitialChangePassword { get; set; }

    public DateTimeOffset? DateLastChangePassword { get; set; }

    public VendorStatus ActiveStatus { get; set; } = VendorStatus.PENDING;

    public DateTimeOffset? LastLoginAt { get; set; }

    public DateTimeOffset RequestDate { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? ApproveDate { get; set; }

    public DateTimeOffset ModifyDate { get; set; } = DateTimeOffset.UtcNow;

    public string? ModifyBy { get; set; }
}
