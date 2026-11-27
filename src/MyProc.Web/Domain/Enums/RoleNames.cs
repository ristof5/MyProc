namespace MyProc.Web.Domain.Enums;

/// <summary>
/// Canonical role names used for claims and authorization attributes.
/// </summary>
public static class RoleNames
{
    public const string Master = "Master";
    public const string User = "User";
    public const string Purchasing = "Purchasing";
    public const string Vendor = "Vendor";

    public const string InternalRoles = $"{Master},{User},{Purchasing}";
}
