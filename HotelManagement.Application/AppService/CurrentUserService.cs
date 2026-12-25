using HotelManagement.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace HotelManagement.Application.AppService;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    public ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public string? UserId =>
        Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
        Principal?.FindFirst("sub")?.Value;

    public bool IsInRole(string role) =>
        !string.IsNullOrWhiteSpace(role) && (Principal?.IsInRole(role) ?? false);
    public Guid GetRequiredUserId()
    {
        if (string.IsNullOrWhiteSpace(UserId) || !Guid.TryParse(UserId, out var userId))
        {
            throw new UnauthorizedAccessException("Geçerli bir kullanıcı kimliği bulunamadı.");
        }

        return userId;
    }
}
