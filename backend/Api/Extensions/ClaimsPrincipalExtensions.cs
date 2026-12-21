using System.Security.Claims;

namespace Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Id do usuário autenticado. Aceita tanto a claim "id" quanto NameIdentifier
    /// (o TokenService emite NameIdentifier). Retorna null se ausente ou inválida.
    /// </summary>
    public static int? GetUserId(this ClaimsPrincipal? principal)
    {
        var claim = principal?.FindFirst("id")?.Value
                    ?? principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return int.TryParse(claim, out var id) ? id : null;
    }

    public static string GetUserName(this ClaimsPrincipal? principal, string fallback = "Adventurer")
        => principal?.FindFirst(ClaimTypes.Name)?.Value ?? fallback;
}
