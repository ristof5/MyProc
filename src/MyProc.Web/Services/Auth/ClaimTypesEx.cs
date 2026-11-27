namespace MyProc.Web.Services.Auth;

/// <summary>
/// Custom claim type constants stored in the authentication cookie.
/// </summary>
public static class ClaimTypesEx
{
    public const string RUserId = "r_user_id";
    public const string AccountScope = "account_scope";
    public const string VendorId = "vendor_id";
    public const string MustChangePassword = "must_change_password";
}
