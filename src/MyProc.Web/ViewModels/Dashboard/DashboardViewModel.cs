namespace MyProc.Web.ViewModels.Dashboard;

public class DashboardViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int TotalInternalUsers { get; set; }
    public int PendingUsersCount { get; set; }
    public int ActiveUsersCount { get; set; }

    public int TotalVendors { get; set; }
    public int PendingVendorsCount { get; set; }
    public int ActiveVendorsCount { get; set; }
}
