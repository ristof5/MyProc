namespace MyProc.Web.Services.Interfaces;

/// <summary>
/// Provides read-only access to the currently authenticated user's claims.
/// </summary>
public interface ICurrentUserService
{
    bool IsAuthenticated { get; }
    int? UserId { get; }
    string? RUserId { get; }
    string? Email { get; }
    string? FullName { get; }
    string? Role { get; }
    string? AccountScope { get; }
    int? VendorId { get; }
    bool MustChangePassword { get; }
    bool IsInRole(string role);
}
