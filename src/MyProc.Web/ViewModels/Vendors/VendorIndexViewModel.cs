using MyProc.Web.Domain.Enums;

namespace MyProc.Web.ViewModels.Vendors;

public class VendorListItemViewModel
{
    public string RVendorId { get; set; } = string.Empty;
    public string? VendorLoginCode { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public VendorStatus ActiveStatus { get; set; }
    public DateTimeOffset RequestDate { get; set; }
    public DateTimeOffset? ApproveDate { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
}

public class VendorIndexViewModel
{
    public string? SearchTerm { get; set; }
    public VendorStatus? Status { get; set; }

    public int TotalCount { get; set; }
    public int PendingCount { get; set; }
    public int ActiveCount { get; set; }
    public int InactiveCount { get; set; }
    public int RejectCount { get; set; }

    public IReadOnlyList<VendorListItemViewModel> Vendors { get; set; } = [];
}
