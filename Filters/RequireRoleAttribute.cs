using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace EasyMenu.Web.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class RequireRoleAttribute(params string[] rolesPermitidos) : ActionFilterAttribute
{
    private static readonly HashSet<string> RolesReconocidos = new(StringComparer.Ordinal)
    {
        "ADMINISTRADOR",
        "CAJERO",
        "COCINA"
    };

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var sesion = context.HttpContext.Session;
        var token = sesion.GetString("Token");
        var rol = sesion.GetString("Rol");

        if (string.IsNullOrWhiteSpace(token)
            || string.IsNullOrWhiteSpace(rol)
            || !RolesReconocidos.Contains(rol)
            || TokenExpirado(token))
        {
            sesion.Clear();
            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        if (!rolesPermitidos.Contains(rol, StringComparer.Ordinal))
        {
            context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
        }
    }

    private static bool TokenExpirado(string token)
    {
        var partes = token.Split('.');
        if (partes.Length != 3)
        {
            return false;
        }

        try
        {
            var carga = partes[1].Replace('-', '+').Replace('_', '/');
            carga = carga.PadRight(carga.Length + (4 - carga.Length % 4) % 4, '=');
            using var documento = JsonDocument.Parse(Convert.FromBase64String(carga));
            if (!documento.RootElement.TryGetProperty("exp", out var expira)
                || !expira.TryGetInt64(out var segundosExpiracion))
            {
                return false;
            }

            return segundosExpiracion <= DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
        catch (FormatException)
        {
            return true;
        }
        catch (JsonException)
        {
            return true;
        }
    }
}
