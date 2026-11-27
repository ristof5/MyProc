using System.Security.Claims;
using MyProc.Web.Services.Interfaces;

namespace MyProc.Web.Services.Auth;

/// <summary>
/// Reads authenticated user context from <see cref="IHttpContextAccessor"/>.
/// </summary>
public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    public int? UserId =>
        int.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public string? RUserId => Principal?.FindFirstValue(ClaimTypesEx.RUserId);

    public string? Email => Principal?.FindFirstValue(ClaimTypes.Email);

    public string? FullName => Principal?.FindFirstValue(ClaimTypes.Name);

    public string? Role => Principal?.FindFirstValue(ClaimTypes.Role);

    public string? AccountScope => Principal?.FindFirstValue(ClaimTypesEx.AccountScope);

    public int? VendorId =>
        int.TryParse(Principal?.FindFirstValue(ClaimTypesEx.VendorId), out var id) ? id : null;

    public bool MustChangePassword =>
        bool.TryParse(Principal?.FindFirstValue(ClaimTypesEx.MustChangePassword), out var flag) && flag;

    public bool IsInRole(string role) => Principal?.IsInRole(role) ?? false;
}
