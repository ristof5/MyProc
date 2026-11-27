using System.Security.Claims;

namespace MyProc.Web.Services.Auth;

/// <summary>
/// Represents the outcome of a service operation.
/// </summary>
public class ServiceResult
{
    public bool Succeeded { get; protected init; }
    public string? ErrorMessage { get; protected init; }

    public static ServiceResult Success() => new() { Succeeded = true };
    public static ServiceResult Failure(string errorMessage) => new() { Succeeded = false, ErrorMessage = errorMessage };
}

/// <summary>
/// Represents the outcome of an authentication operation carrying a claims principal.
/// </summary>
public class AuthSignInResult : ServiceResult
{
    public ClaimsPrincipal? Principal { get; private init; }
    public bool MustChangePassword { get; private init; }

    public static AuthSignInResult Success(ClaimsPrincipal principal, bool mustChangePassword) =>
        new()
        {
            Succeeded = true,
            Principal = principal,
            MustChangePassword = mustChangePassword
        };

    public new static AuthSignInResult Failure(string errorMessage) =>
        new()
        {
            Succeeded = false,
            ErrorMessage = errorMessage
        };
}
