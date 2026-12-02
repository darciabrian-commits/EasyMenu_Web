using EasyMenu.Web.Filters;
using EasyMenu.Web.Models;
using EasyMenu.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text.Json;
using System.Net;

namespace EasyMenu.Web.Controllers;

[RequireRole("COCINA", "ADMINISTRADOR")]
public sealed class CocinaController(EasyMenuApiClient apiClient) : Controller
{
    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> Tablero(CancellationToken cancellationToken)
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return IrAlLogin();
        }

        var estados = new[] { "RECIBIDO", "EN_PREPARACION", "LISTO", "ENTREGADO", "PENDIENTE_REEMBOLSO" };
        var solicitudes = estados
            .Select(estado => CargarPedidosAsync(estado, token, cancellationToken))
            .ToArray();
        var resultados = await Task.WhenAll(solicitudes);

        if (resultados.Any(resultado => resultado.SinAutorizacion))
        {
            return IrAlLogin();
        }

        var modelo = new TableroCocinaViewModel
        {
            Recibidos = resultados[0].Pedidos,
            EnPreparacion = resultados[1].Pedidos,
            Listos = resultados[2].Pedidos,
            Entregados = resultados[3].Pedidos,
            PendientesReembolso = resultados[4].Pedidos,
            Mensaje = string.Join(" ", resultados
                .Select(resultado => resultado.Mensaje)
                .Where(mensaje => !string.IsNullOrWhiteSpace(mensaje)))
        };

        return PartialView("_Tablero", modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(
        string id,
        string estadoActual,
        string estado,
        CancellationToken cancellationToken)
    {
        var siguienteEstado = estadoActual switch
        {
            "RECIBIDO" => "EN_PREPARACION",
            "EN_PREPARACION" => "LISTO",
            "LISTO" => "ENTREGADO",
            _ => null
        };

        if (!long.TryParse(id, NumberStyles.None, CultureInfo.InvariantCulture, out var pedidoId)
            || pedidoId <= 0
            || siguienteEstado != estado)
        {
            return BadRequest(new { mensaje = "No se pudo validar el cambio de estado del pedido." });
        }

        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return IrAlLogin();
        }

        try
        {
            using var pedidoActual = await apiClient.ObtenerPedidoAsync(
                pedidoId.ToString(CultureInfo.InvariantCulture),
                token,
                cancellationToken);

            if (pedidoActual.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                return IrAlLogin();
            }

            if (!pedidoActual.IsSuccessStatusCode)
            {
                return StatusCode((int)pedidoActual.StatusCode, new
                {
                    mensaje = await LeerMensajeErrorAsync(pedidoActual, cancellationToken)
                });
            }

            await using var pedidoStream = await pedidoActual.Content.ReadAsStreamAsync(cancellationToken);
            using var pedidoDocumento = await JsonDocument.ParseAsync(
                pedidoStream,
                cancellationToken: cancellationToken);
            var pedidoJson = pedidoDocumento.RootElement;
            if (ObtenerPropiedad(pedidoJson, "pedido", out var pedidoAnidado))
            {
                pedidoJson = pedidoAnidado;
            }

            if (ObtenerTexto(pedidoJson, "id") != pedidoId.ToString(CultureInfo.InvariantCulture))
            {
                return StatusCode((int)HttpStatusCode.BadGateway, new
                {
                    mensaje = "La consulta devolvió un pedido distinto. No se cambió su estado."
                });
            }

            var estadoPedido = ObtenerTexto(pedidoJson, "estado");
            if (estadoPedido == "PENDIENTE_REEMBOLSO")
            {
                return Conflict(new { mensaje = "No se puede preparar ni entregar un pedido pendiente de reembolso." });
            }

            if (!string.Equals(estadoPedido, estadoActual, StringComparison.Ordinal))
            {
                return Conflict(new { mensaje = "El pedido cambió de estado. Actualiza el tablero antes de continuar." });
            }

            using var response = await apiClient.CambiarEstadoPedidoAsync(
                pedidoId.ToString(CultureInfo.InvariantCulture),
                estado,
                token,
                cancellationToken);

            if (response.StatusCode is System.Net.HttpStatusCode.Unauthorized
                or System.Net.HttpStatusCode.Forbidden)
            {
                return IrAlLogin();
            }

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new
                {
                    mensaje = await LeerMensajeErrorAsync(response, cancellationToken)
                });
            }

            return Json(new { exito = true });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new { mensaje = "No fue posible conectar con el servidor. Inténtalo nuevamente." });
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode(503, new { mensaje = "El servidor tardó demasiado en responder. Inténtalo nuevamente." });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SolicitarReembolso(
        string pedidoId,
        string detallePedidoId,
        string motivo,
        bool confirmacionReembolsoCompleto,
        CancellationToken cancellationToken)
    {
        if (!long.TryParse(pedidoId, NumberStyles.None, CultureInfo.InvariantCulture, out var idPedido)
            || idPedido <= 0
            || !long.TryParse(detallePedidoId, NumberStyles.None, CultureInfo.InvariantCulture, out var idDetalle)
            || idDetalle <= 0
            || string.IsNullOrWhiteSpace(motivo)
            || motivo.Length > 255
            || !confirmacionReembolsoCompleto)
        {
            return BadRequest(new
            {
                mensaje = "Selecciona un producto y escribe un motivo obligatorio de hasta 255 caracteres."
            });
        }

        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return IrAlLogin();
        }

        motivo = motivo.Trim();
        var envioIniciado = false;

        try
        {
            using var pedidoResponse = await apiClient.ObtenerPedidoAsync(
                idPedido.ToString(CultureInfo.InvariantCulture),
                token,
                cancellationToken);

            if (pedidoResponse.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                return IrAlLogin();
            }

            if (!pedidoResponse.IsSuccessStatusCode)
            {
                return StatusCode((int)pedidoResponse.StatusCode, new
                {
                    mensaje = await LeerMensajeErrorAsync(pedidoResponse, cancellationToken)
                });
            }

            await using var pedidoStream = await pedidoResponse.Content.ReadAsStreamAsync(cancellationToken);
            using var pedidoDocumento = await JsonDocument.ParseAsync(
                pedidoStream,
                cancellationToken: cancellationToken);
            var pedido = ObtenerPropiedad(pedidoDocumento.RootElement, "pedido", out var anidado)
                ? anidado
                : pedidoDocumento.RootElement;
            var estadoPedido = ObtenerTexto(pedido, "estado");
            if (ObtenerTexto(pedido, "id") != idPedido.ToString(CultureInfo.InvariantCulture))
            {
                return StatusCode((int)HttpStatusCode.BadGateway, new
                {
                    mensaje = "La consulta devolvió un pedido distinto. No se envió la solicitud."
                });
            }


            if (estadoPedido == "PENDIENTE_REEMBOLSO")
            {
                return Conflict(new { mensaje = "El pedido ya tiene una solicitud pendiente de reembolso." });
            }

            if (estadoPedido is not ("RECIBIDO" or "EN_PREPARACION" or "LISTO" or "ENTREGADO"))
            {
                return Conflict(new { mensaje = "El estado actual del pedido no admite una solicitud de reembolso." });
            }

            if (!ObtenerPropiedad(pedido, "detalles", out var detalles)
                || detalles.ValueKind != JsonValueKind.Array
                || !detalles.EnumerateArray().Any(detalle =>
                    ObtenerTexto(detalle, "id") == idDetalle.ToString(CultureInfo.InvariantCulture)))
            {
                return BadRequest(new { mensaje = "El producto seleccionado no pertenece a este pedido." });
            }

            envioIniciado = true;
            using var response = await apiClient.SolicitarReembolsoAsync(
                idPedido,
                idDetalle,
                motivo,
                token,
                cancellationToken);

            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                return IrAlLogin();
            }

            if (response.IsSuccessStatusCode)
            {
                if (await RespuestaSolicitudValidaAsync(
                        response,
                        idPedido,
                        idDetalle,
                        cancellationToken))
                {
                    return Ok(new { exito = true, mensaje = "Solicitud de reembolso registrada." });
                }

                return await ResolverResultadoSolicitudAmbiguoAsync(
                    idPedido,
                    token,
                    cancellationToken);
            }

            if ((int)response.StatusCode >= 500)
            {
                return await ResolverResultadoSolicitudAmbiguoAsync(
                    idPedido,
                    token,
                    cancellationToken);
            }

            return StatusCode((int)response.StatusCode, new
            {
                mensaje = await LeerMensajeErrorAsync(response, cancellationToken)
            });
        }
        catch (HttpRequestException)
        {
            return envioIniciado
                ? await ResolverResultadoSolicitudAmbiguoAsync(idPedido, token, cancellationToken)
                : ResultadoSolicitudNoEnviada();
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return envioIniciado
                ? await ResolverResultadoSolicitudAmbiguoAsync(idPedido, token, cancellationToken)
                : ResultadoSolicitudNoEnviada();
        }
        catch (JsonException)
        {
            return envioIniciado
                ? await ResolverResultadoSolicitudAmbiguoAsync(idPedido, token, cancellationToken)
                : ResultadoSolicitudNoEnviada();
        }
    }

    private IActionResult ResultadoSolicitudNoEnviada()
    {
        return StatusCode((int)HttpStatusCode.ServiceUnavailable, new
        {
            mensaje = "No se pudo consultar el pedido antes de enviar la solicitud. No se envió el cambio."
        });
    }

    private async Task<IActionResult> ResolverResultadoSolicitudAmbiguoAsync(
        long pedidoId,
        string token,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await apiClient.ObtenerPedidoAsync(
                pedidoId.ToString(CultureInfo.InvariantCulture),
                token,
                cancellationToken);

            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                return IrAlLogin();
            }

            if (response.IsSuccessStatusCode)
            {
                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                using var documento = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
                var pedido = ObtenerPropiedad(documento.RootElement, "pedido", out var anidado)
                    ? anidado
                    : documento.RootElement;
                if (ObtenerTexto(pedido, "estado") == "PENDIENTE_REEMBOLSO")
                {
                    return Ok(new
                    {
                        exito = true,
                        pendiente = true,
                        mensaje = "El pedido ya figura pendiente de reembolso. No vuelvas a enviar la solicitud."
                    });
                }
            }
        }
        catch (HttpRequestException)
        {
            return ResultadoSolicitudIndeterminada();
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ResultadoSolicitudIndeterminada();
        }
        catch (JsonException)
        {
            return ResultadoSolicitudIndeterminada();
        }

        return ResultadoSolicitudIndeterminada();
    }

    private IActionResult ResultadoSolicitudIndeterminada()
    {
        return StatusCode((int)HttpStatusCode.ServiceUnavailable, new
        {
            mensaje = "El resultado de la solicitud no se pudo confirmar. Actualiza el tablero antes de volver a intentarlo."
        });
    }

    private static async Task<bool> RespuestaSolicitudValidaAsync(
        HttpResponseMessage response,
        long pedidoId,
        long detallePedidoId,
        CancellationToken cancellationToken)
    {
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var documento = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var raiz = documento.RootElement;
        return ObtenerTexto(raiz, "pedidoId") == pedidoId.ToString(CultureInfo.InvariantCulture)
            && ObtenerTexto(raiz, "detallePedidoId") == detallePedidoId.ToString(CultureInfo.InvariantCulture)
            && ObtenerTexto(raiz, "estadoPedido") == "PENDIENTE_REEMBOLSO"
            && ObtenerTexto(raiz, "estadoPago") == "COMPLETADO";
    }

    private async Task<(List<PedidoCocinaViewModel> Pedidos, string? Mensaje, bool SinAutorizacion)> CargarPedidosAsync(
        string estado,
        string token,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await apiClient.ObtenerPedidosPorEstadoAsync(
                estado,
                token,
                cancellationToken);

            if (response.StatusCode is System.Net.HttpStatusCode.Unauthorized
                or System.Net.HttpStatusCode.Forbidden)
            {
                return ([], null, true);
            }

            if (!response.IsSuccessStatusCode)
            {
                return ([], await LeerMensajeErrorAsync(response, cancellationToken), false);
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var documento = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            if (!IntentarObtenerPedidos(documento.RootElement, out var pedidos))
            {
                return ([], "La respuesta de pedidos no tiene un formato válido.", false);
            }

            return (pedidos.Select(ConvertirPedido).ToList(), null, false);
        }
        catch (HttpRequestException)
        {
            return ([], "No fue posible conectar con el servidor. Inténtalo nuevamente.", false);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ([], "El servidor tardó demasiado en responder. Inténtalo nuevamente.", false);
        }
        catch (JsonException)
        {
            return ([], "La respuesta de pedidos no tiene un formato válido.", false);
        }
    }

    private IActionResult IrAlLogin()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(
            "Login",
            "Account",
            new { aviso = "La sesión venció o no tienes permiso. Inicia sesión nuevamente." });
    }

    private static async Task<string> LeerMensajeErrorAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var mensajePredeterminado = (int)response.StatusCode == 429
            ? "El servicio recibió demasiadas solicitudes. Espera un momento e inténtalo nuevamente."
            : "No fue posible completar la operación.";

        try
        {
            using var documento = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(cancellationToken),
                cancellationToken: cancellationToken);
            return ObtenerTexto(documento.RootElement, "mensaje")
                ?? mensajePredeterminado;
        }
        catch (JsonException)
        {
            return mensajePredeterminado;
        }
    }

    private static bool IntentarObtenerPedidos(JsonElement elemento, out List<JsonElement> pedidos)
    {
        if (elemento.ValueKind == JsonValueKind.Array)
        {
            pedidos = elemento.EnumerateArray().ToList();
            return true;
        }

        if (elemento.ValueKind == JsonValueKind.Object)
        {
            foreach (var nombre in new[] { "pedidos", "content", "data", "results", "resultado" })
            {
                if (ObtenerPropiedad(elemento, nombre, out var contenido)
                    && IntentarObtenerPedidos(contenido, out pedidos))
                {
                    return true;
                }
            }

            if (ObtenerPropiedad(elemento, "id", out _))
            {
                pedidos = [elemento];
                return true;
            }
        }

        pedidos = [];
        return false;
    }

    private static PedidoCocinaViewModel ConvertirPedido(JsonElement pedido)
    {
        var clienteOMesa = ObtenerTexto(pedido, "clienteOMesa");
        var cliente = ObtenerTexto(pedido, "clienteNombre", "nombreCliente", "cliente");
        var mesa = ObtenerTexto(pedido, "mesaNombre", "numeroMesa", "mesa");
        var productos = ObtenerPropiedad(pedido, "productos", out var listaProductos)
            || ObtenerPropiedad(pedido, "detalles", out listaProductos)
            || ObtenerPropiedad(pedido, "items", out listaProductos)
            ? ObtenerElementos(listaProductos).Select(ConvertirProducto).ToList()
            : [];

        return new PedidoCocinaViewModel
        {
            Id = ObtenerTexto(pedido, "id") ?? string.Empty,
            CodigoCorto = ObtenerTexto(pedido, "codigoCorto", "codigo", "codigoPedido") ?? "Pedido",
            ClienteOMesa = clienteOMesa ?? string.Join(" · ", new[]
            {
                string.IsNullOrWhiteSpace(cliente) ? null : $"Cliente: {cliente}",
                string.IsNullOrWhiteSpace(mesa) ? null : $"Mesa: {mesa}"
            }.Where(valor => valor is not null)),
            Productos = productos
        };
    }

    private static ProductoPedidoViewModel ConvertirProducto(JsonElement producto)
    {
        var elementoProducto = producto;
        var nombre = ObtenerTexto(producto, "nombreProducto", "productoNombre", "nombre");
        if (ObtenerPropiedad(producto, "producto", out var datosProducto))
        {
            nombre ??= datosProducto.ValueKind == JsonValueKind.String
                ? datosProducto.GetString()
                : ObtenerTexto(datosProducto, "nombreProducto", "productoNombre", "nombre");
        }

        return new ProductoPedidoViewModel
        {
            Id = ObtenerTexto(elementoProducto, "id") ?? string.Empty,
            Nombre = nombre ?? "Producto",
            Cantidad = ObtenerTexto(elementoProducto, "cantidad", "quantity") ?? "1",
            Notas = ObtenerTexto(elementoProducto, "notas", "nota", "observaciones", "comentario")
        };
    }

    private static IEnumerable<JsonElement> ObtenerElementos(JsonElement elemento)
    {
        return elemento.ValueKind == JsonValueKind.Array
            ? elemento.EnumerateArray().ToArray()
            : [];
    }

    private static string? ObtenerTexto(JsonElement elemento, params string[] nombres)
    {
        foreach (var nombre in nombres)
        {
            if (!ObtenerPropiedad(elemento, nombre, out var valor))
            {
                continue;
            }

            if (valor.ValueKind is JsonValueKind.String or JsonValueKind.Number)
            {
                return valor.ToString();
            }

            if (valor.ValueKind == JsonValueKind.Object)
            {
                var textoAnidado = ObtenerTexto(valor, "nombre", "numero", "nombreCompleto");
                if (!string.IsNullOrWhiteSpace(textoAnidado))
                {
                    return textoAnidado;
                }
            }
        }

        return null;
    }

    private static bool ObtenerPropiedad(JsonElement elemento, string nombre, out JsonElement valor)
    {
        if (elemento.ValueKind == JsonValueKind.Object)
        {
            foreach (var propiedad in elemento.EnumerateObject())
            {
                if (string.Equals(propiedad.Name, nombre, StringComparison.OrdinalIgnoreCase))
                {
                    valor = propiedad.Value;
                    return true;
                }
            }
        }

        valor = default;
        return false;
    }
}
