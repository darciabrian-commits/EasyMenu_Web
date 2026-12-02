using System.Globalization;
using System.Net;
using System.Text.Json;
using EasyMenu.Web.Filters;
using EasyMenu.Web.Models;
using EasyMenu.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace EasyMenu.Web.Controllers;

[RequireRole("CAJERO", "ADMINISTRADOR")]
public sealed class CajaController(EasyMenuApiClient apiClient) : Controller
{
    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> SolicitudesReembolso(CancellationToken cancellationToken)
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return IrAlLogin();
        }

        try
        {
            using var response = await apiClient.ObtenerPagosAsync(token, cancellationToken);
            if (EsSinAutorizacion(response))
            {
                return IrAlLogin();
            }

            if (!response.IsSuccessStatusCode)
            {
                return PartialView("_SolicitudesReembolso", new SolicitudesReembolsoViewModel
                {
                    Mensaje = await LeerMensajeErrorAsync(response, cancellationToken)
                });
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var documento = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            if (!IntentarObtenerPagos(documento.RootElement, out var pagos))
            {
                return PartialView("_SolicitudesReembolso", new SolicitudesReembolsoViewModel
                {
                    Mensaje = "La respuesta de pagos no tiene un formato válido."
                });
            }

            var solicitudes = new List<SolicitudReembolsoCajaViewModel>();
            var advertencias = new List<string>();
            foreach (var pago in pagos.Where(pago =>
                         ObtenerTexto(pago, "estadoPedido") == "PENDIENTE_REEMBOLSO"))
            {
                var pedidoId = ObtenerTexto(pago, "pedidoId") ?? string.Empty;
                var idPago = ObtenerTexto(pago, "id") ?? string.Empty;
                var codigoPedido = "No disponible";
                var identificadoresValidos = false;
                if (!long.TryParse(pedidoId, NumberStyles.None, CultureInfo.InvariantCulture, out var idPedido)
                    || idPedido <= 0
                    || !long.TryParse(idPago, NumberStyles.None, CultureInfo.InvariantCulture, out var pagoIdNumerico)
                    || pagoIdNumerico <= 0)
                {
                    advertencias.Add("Una solicitud no contiene identificadores válidos y no puede resolverse desde Web.");
                }
                else
                {
                    identificadoresValidos = true;
                    var consultaPedido = await ObtenerCodigoPedidoAsync(
                        idPedido.ToString(CultureInfo.InvariantCulture),
                        token,
                        cancellationToken);
                    if (consultaPedido.SinAutorizacion)
                    {
                        return IrAlLogin();
                    }

                    codigoPedido = consultaPedido.Codigo ?? codigoPedido;
                    if (consultaPedido.Problema)
                    {
                        advertencias.Add("No fue posible consultar el código de uno o más pedidos.");
                    }
                }

                solicitudes.Add(new SolicitudReembolsoCajaViewModel
                {
                    PagoId = idPago,
                    PedidoId = pedidoId,
                    CodigoPedido = codigoPedido,
                    ClienteOMesa = ObtenerTexto(pago, "clienteOMesa") ?? "Sin dato",
                    ProductoFaltante = ObtenerTexto(pago, "productoFaltanteNombre") ?? "Sin dato",
                    MotivoSolicitud = ObtenerTexto(pago, "motivoSolicitudReembolso") ?? "Sin dato",
                    Responsable = ObtenerTexto(pago, "solicitadoPor") ?? "Sin dato",
                    FechaSolicitud = ObtenerFechaHora(pago, "fechaSolicitudReembolso"),
                    ImporteTotal = ObtenerDecimal(pago, "montoTotal") ?? 0m,
                    EstadoPedido = ObtenerTexto(pago, "estadoPedido") ?? "Sin dato",
                    EstadoPago = ObtenerTexto(pago, "estado") ?? "Sin dato",
                    PuedeResolver = identificadoresValidos
                        && ObtenerTexto(pago, "estado") == "COMPLETADO"
                });
            }

            return PartialView("_SolicitudesReembolso", new SolicitudesReembolsoViewModel
            {
                Solicitudes = solicitudes,
                Mensaje = advertencias.Count == 0 ? null : string.Join(" ", advertencias.Distinct())
            });
        }
        catch (HttpRequestException)
        {
            return PartialView("_SolicitudesReembolso", new SolicitudesReembolsoViewModel
            {
                Mensaje = "No fue posible conectar con el servidor. Inténtalo nuevamente."
            });
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return PartialView("_SolicitudesReembolso", new SolicitudesReembolsoViewModel
            {
                Mensaje = "El servidor tardó demasiado en responder. Inténtalo nuevamente."
            });
        }
        catch (JsonException)
        {
            return PartialView("_SolicitudesReembolso", new SolicitudesReembolsoViewModel
            {
                Mensaje = "La respuesta de pagos no tiene un formato válido."
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> PedidosPorCobrar(CancellationToken cancellationToken)
    {
        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return IrAlLogin();
        }

        try
        {
            using var response = await apiClient.ObtenerPedidosPorEstadoAsync(
                "PENDIENTE_PAGO",
                token,
                cancellationToken);

            if (EsSinAutorizacion(response))
            {
                return IrAlLogin();
            }

            if (!response.IsSuccessStatusCode)
            {
                return PartialView("_PedidosPorCobrar", new PedidosPorCobrarViewModel
                {
                    Mensaje = await LeerMensajeErrorAsync(response, cancellationToken)
                });
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var documento = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (!IntentarObtenerPedidos(documento.RootElement, out var pedidos))
            {
                return PartialView("_PedidosPorCobrar", new PedidosPorCobrarViewModel
                {
                    Mensaje = "La respuesta de pedidos no tiene un formato válido."
                });
            }

            return PartialView("_PedidosPorCobrar", new PedidosPorCobrarViewModel
            {
                Pedidos = pedidos.Select(ConvertirPedido).ToList()
            });
        }
        catch (HttpRequestException)
        {
            return PartialView("_PedidosPorCobrar", new PedidosPorCobrarViewModel
            {
                Mensaje = "No fue posible conectar con el servidor. Inténtalo nuevamente."
            });
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return PartialView("_PedidosPorCobrar", new PedidosPorCobrarViewModel
            {
                Mensaje = "El servidor tardó demasiado en responder. Inténtalo nuevamente."
            });
        }
        catch (JsonException)
        {
            return PartialView("_PedidosPorCobrar", new PedidosPorCobrarViewModel
            {
                Mensaje = "La respuesta de pedidos no tiene un formato válido."
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Pedido(
        string codigoCorto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(codigoCorto))
        {
            return PartialView("_Pedido", new PedidoCajaViewModel
            {
                Mensaje = "Escribe el código corto del pedido."
            });
        }

        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return IrAlLogin();
        }

        try
        {
            var codigoBuscado = codigoCorto.Trim();
            using var response = await apiClient.ObtenerPedidosAsync(
                token,
                cancellationToken);

            if (EsSinAutorizacion(response))
            {
                return IrAlLogin();
            }

            if (!response.IsSuccessStatusCode)
            {
                return PartialView("_Pedido", new PedidoCajaViewModel
                {
                    Mensaje = await LeerMensajeErrorAsync(
                        response,
                        cancellationToken)
                });
            }

            await using var stream = await response.Content.ReadAsStreamAsync(
                cancellationToken);

            using var documento = await JsonDocument.ParseAsync(
                stream,
                cancellationToken: cancellationToken);

            if (!IntentarObtenerPedidos(documento.RootElement, out var pedidos))
            {
                return PartialView("_Pedido", new PedidoCajaViewModel
                {
                    Mensaje = "La respuesta de pedidos no tiene un formato válido."
                });
            }

            var coincidencias = pedidos
                .Select(ConvertirPedido)
                .Where(pedido => string.Equals(
                    pedido.CodigoCorto,
                    codigoBuscado,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (coincidencias.Count == 0)
            {
                return PartialView("_Pedido", new PedidoCajaViewModel
                {
                    Mensaje = "No se encontró un pedido con ese código."
                });
            }

            if (coincidencias.Count > 1)
            {
                return PartialView("_Pedido", new PedidoCajaViewModel
                {
                    Mensaje = "El código coincide con más de un pedido. No se puede cobrar hasta verificarlo."
                });
            }

            var pedido = coincidencias[0];

            // El cobro requiere un identificador interno válido.
            if (!long.TryParse(
                    pedido.Id,
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out var id)
                || id <= 0)
            {
                return PartialView("_Pedido", new PedidoCajaViewModel
                {
                    Mensaje = "No se pudo obtener el identificador interno del pedido para cobrarlo."
                });
            }

            var pedidoId = id.ToString(CultureInfo.InvariantCulture);
            var resultadoPago = await ObtenerPagoAsync(
                pedidoId,
                token,
                cancellationToken);

            if (resultadoPago.SinAutorizacion)
            {
                return IrAlLogin();
            }

            return PartialView("_Pedido", new PedidoCajaViewModel
            {
                Id = pedidoId,
                CodigoCorto = pedido.CodigoCorto,
                ClienteOMesa = pedido.ClienteOMesa,
                Estado = pedido.Estado,
                Total = pedido.Total,
                Productos = pedido.Productos,
                Pago = resultadoPago.Pago,
                MensajePago = resultadoPago.Mensaje,
                PuedeCobrar = string.Equals(
                        pedido.Estado,
                        "PENDIENTE_PAGO",
                        StringComparison.OrdinalIgnoreCase)
                    && resultadoPago.Pago is null
                    && resultadoPago.Mensaje is null
            });
        }
        catch (HttpRequestException)
        {
            return PartialView("_Pedido", new PedidoCajaViewModel
            {
                Mensaje = "No fue posible conectar con el servidor. Inténtalo nuevamente."
            });
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return PartialView("_Pedido", new PedidoCajaViewModel
            {
                Mensaje = "El servidor tardó demasiado en responder. Inténtalo nuevamente."
            });
        }
        catch (JsonException)
        {
            return PartialView("_Pedido", new PedidoCajaViewModel
            {
                Mensaje = "La respuesta del pedido no tiene un formato válido."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cobrar(
        string pedidoId,
        string metodoPago,
        decimal? montoRecibido,
        CancellationToken cancellationToken)
    {
        metodoPago = metodoPago?.ToUpperInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(pedidoId)
            || metodoPago is not ("EFECTIVO" or "TARJETA" or "TRANSFERENCIA"))
        {
            return BadRequest(new
            {
                mensaje = "Revisa el método de pago y el monto recibido."
            });
        }

        if (!long.TryParse(
                pedidoId,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var pedidoIdNumerico)
            || pedidoIdNumerico <= 0)
        {
            return BadRequest(new
            {
                mensaje = "El identificador del pedido no es válido."
            });
        }

        pedidoId = pedidoIdNumerico.ToString(CultureInfo.InvariantCulture);

        var token = HttpContext.Session.GetString("Token");
        if (string.IsNullOrEmpty(token))
        {
            return IrAlLogin();
        }

        try
        {
            using var pedidoResponse = await apiClient.ObtenerPedidoAsync(
                pedidoId,
                token,
                cancellationToken);

            if (EsSinAutorizacion(pedidoResponse))
            {
                return IrAlLogin();
            }

            if (!pedidoResponse.IsSuccessStatusCode)
            {
                return StatusCode((int)pedidoResponse.StatusCode, new
                {
                    mensaje = await LeerMensajeErrorAsync(
                        pedidoResponse,
                        cancellationToken)
                });
            }

            await using var pedidoStream =
                await pedidoResponse.Content.ReadAsStreamAsync(
                    cancellationToken);

            using var pedidoDocumento = await JsonDocument.ParseAsync(
                pedidoStream,
                cancellationToken: cancellationToken);

            var pedidoJson = BuscarObjeto(
                    pedidoDocumento.RootElement,
                    "pedido")
                ?? BuscarObjeto(
                    pedidoDocumento.RootElement,
                    "data")
                ?? pedidoDocumento.RootElement;

            var pedido = ConvertirPedido(pedidoJson);

            if (string.IsNullOrWhiteSpace(pedido.Id)
                || !string.Equals(
                    pedido.Id,
                    pedidoId,
                    StringComparison.Ordinal))
            {
                return StatusCode((int)HttpStatusCode.BadGateway, new
                {
                    mensaje = "La respuesta del pedido no coincide con el pedido solicitado."
                });
            }

            if (metodoPago == "EFECTIVO"
                && (!montoRecibido.HasValue
                    || montoRecibido.Value < pedido.Total))
            {
                return BadRequest(new
                {
                    mensaje = "El monto recibido no puede ser menor que el total del pedido."
                });
            }

            var pagoExistente = await ObtenerPagoAsync(
                pedidoId,
                token,
                cancellationToken);

            if (pagoExistente.SinAutorizacion)
            {
                return IrAlLogin();
            }

            if (pagoExistente.Mensaje is not null)
            {
                return StatusCode((int)HttpStatusCode.BadGateway, new
                {
                    mensaje = pagoExistente.Mensaje
                });
            }

            if (pagoExistente.Pago is not null)
            {
                return Conflict(new
                {
                    mensaje = $"El pedido ya tiene un pago registrado (estado: {pagoExistente.Pago.Estado}). No vuelvas a cobrarlo."
                });
            }

            if (!string.Equals(
                    pedido.Estado,
                    "PENDIENTE_PAGO",
                    StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new
                {
                    mensaje = "El pedido ya no está pendiente de pago."
                });
            }

            using var response = await apiClient.CobrarPedidoAsync(
                pedidoIdNumerico,
                metodoPago,
                metodoPago == "EFECTIVO" ? montoRecibido : null,
                token,
                cancellationToken);

            if (EsSinAutorizacion(response))
            {
                return IrAlLogin();
            }

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new
                {
                    mensaje = await LeerMensajeErrorAsync(
                        response,
                        cancellationToken)
                });
            }

            await using var stream =
                await response.Content.ReadAsStreamAsync(
                    cancellationToken);

            using var documento = await JsonDocument.ParseAsync(
                stream,
                cancellationToken: cancellationToken);

            var datos = BuscarObjeto(
                    documento.RootElement,
                    "pago")
                ?? BuscarObjeto(
                    documento.RootElement,
                    "data")
                ?? documento.RootElement;

            if (BuscarObjeto(datos, "pago") is { } pagoAnidado)
            {
                datos = pagoAnidado;
            }

            var totalRespuesta = ObtenerDecimal(
                datos,
                "total",
                "montoTotal",
                "totalPedido");

            var cambio = ObtenerDecimal(
                datos,
                "cambio");

            var metodoRespuesta = ObtenerTexto(
                datos,
                "metodoPago",
                "metodo");

            if (!totalRespuesta.HasValue
                || !cambio.HasValue
                || string.IsNullOrWhiteSpace(metodoRespuesta))
            {
                throw new JsonException(
                    "La respuesta del pago no contiene los datos requeridos.");
            }

            var montoRespuesta = ObtenerDecimal(
                datos,
                "montoRecibido");

            return PartialView("_Comprobante", new ComprobanteCajaViewModel
            {
                Total = totalRespuesta.Value,
                MetodoPago = metodoRespuesta,
                MontoRecibido = montoRespuesta,
                Cambio = cambio.Value
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode((int)HttpStatusCode.ServiceUnavailable, new
            {
                mensaje = "No fue posible conectar con el servidor. Inténtalo nuevamente."
            });
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode((int)HttpStatusCode.ServiceUnavailable, new
            {
                mensaje = "El servidor tardó demasiado en responder. Inténtalo nuevamente."
            });
        }
        catch (JsonException)
        {
            return StatusCode((int)HttpStatusCode.BadGateway, new
            {
                mensaje = "La respuesta del cobro no tiene un formato válido."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reembolsar(
        string pagoId,
        string motivo,
        CancellationToken cancellationToken)
    {
        if (!long.TryParse(pagoId, NumberStyles.None, CultureInfo.InvariantCulture, out var pagoIdNumerico)
            || pagoIdNumerico <= 0
            || string.IsNullOrWhiteSpace(motivo)
            || motivo.Length > 255)
        {
            return BadRequest(new
            {
                mensaje = "Escribe un motivo de reembolso válido de hasta 255 caracteres."
            });
        }

        var token = HttpContext.Session.GetString("Token");

        if (string.IsNullOrEmpty(token))
        {
            return IrAlLogin();
        }

        try
        {
            using var pagoPrevio = await apiClient.ObtenerPagoAsync(
                pagoIdNumerico.ToString(CultureInfo.InvariantCulture),
                token,
                cancellationToken);
            if (EsSinAutorizacion(pagoPrevio))
            {
                return IrAlLogin();
            }

            if (!pagoPrevio.IsSuccessStatusCode)
            {
                return StatusCode((int)pagoPrevio.StatusCode, new
                {
                    mensaje = await LeerMensajeErrorAsync(
                        pagoPrevio,
                        cancellationToken)
                });
            }

            var pagoAntesDeReembolsar = await LeerPagoJsonAsync(pagoPrevio, cancellationToken);
            if (pagoAntesDeReembolsar.Id != pagoIdNumerico.ToString(CultureInfo.InvariantCulture))
            {
                return StatusCode((int)HttpStatusCode.BadGateway, new
                {
                    mensaje = "La consulta devolvió un pago distinto. No se realizó el reembolso."
                });
            }

            if (pagoAntesDeReembolsar.Estado == "REEMBOLSADO")
            {
                return Conflict(new { mensaje = "Este pago ya fue reembolsado." });
            }

            if (pagoAntesDeReembolsar.Estado != "COMPLETADO")
            {
                return Conflict(new { mensaje = "Solo se pueden reembolsar pagos completados." });
            }
        }
        catch (HttpRequestException)
        {
            return StatusCode((int)HttpStatusCode.BadGateway, new
            {
                mensaje = "No fue posible verificar el estado del pago. No se envió el reembolso."
            });
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode((int)HttpStatusCode.ServiceUnavailable, new
            {
                mensaje = "No fue posible verificar el estado del pago. No se envió el reembolso."
            });
        }
        catch (JsonException)
        {
            return StatusCode((int)HttpStatusCode.BadGateway, new
            {
                mensaje = "No se pudo validar el pago. No se envió el reembolso."
            });
        }

        try
        {
            using var response = await apiClient.ReembolsarPagoAsync(
                pagoIdNumerico.ToString(CultureInfo.InvariantCulture),
                motivo.Trim(),
                token,
                cancellationToken);

            if (EsSinAutorizacion(response))
            {
                return IrAlLogin();
            }

            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var pagoRespuesta = await LeerPagoJsonAsync(response, cancellationToken);
                    if (PagoReembolsadoEsperado(pagoRespuesta, pagoIdNumerico))
                    {
                        return Ok(new { mensaje = "Reembolso total confirmado por el servidor." });
                    }
                }
                catch (JsonException)
                {
                    return await ConfirmarReembolsoAsync(pagoIdNumerico, token, cancellationToken);
                }

                return await ConfirmarReembolsoAsync(pagoIdNumerico, token, cancellationToken);
            }

            if ((int)response.StatusCode >= 500)
            {
                return await ConfirmarReembolsoAsync(pagoIdNumerico, token, cancellationToken);
            }

            return StatusCode((int)response.StatusCode, new
            {
                mensaje = await LeerMensajeErrorAsync(response, cancellationToken)
            });
        }
        catch (HttpRequestException)
        {
            return await ConfirmarReembolsoAsync(pagoIdNumerico, token, cancellationToken);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return await ConfirmarReembolsoAsync(pagoIdNumerico, token, cancellationToken);
        }
    }

    private async Task<IActionResult> ConfirmarReembolsoAsync(
        long pagoId,
        string token,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await apiClient.ObtenerPagoAsync(
                pagoId.ToString(CultureInfo.InvariantCulture),
                token,
                cancellationToken);
            if (EsSinAutorizacion(response))
            {
                return IrAlLogin();
            }

            if (response.IsSuccessStatusCode)
            {
                var pago = await LeerPagoJsonAsync(response, cancellationToken);
                if (PagoReembolsadoEsperado(pago, pagoId))
                {
                    return Ok(new { mensaje = "Reembolso total confirmado por el servidor." });
                }
            }
        }
        catch (HttpRequestException)
        {
            return ResultadoReembolsoIndeterminado();
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ResultadoReembolsoIndeterminado();
        }
        catch (JsonException)
        {
            return ResultadoReembolsoIndeterminado();
        }

        return ResultadoReembolsoIndeterminado();
    }

    private IActionResult ResultadoReembolsoIndeterminado()
    {
        return StatusCode((int)HttpStatusCode.ServiceUnavailable, new
        {
            mensaje = "No se pudo confirmar el resultado del reembolso. Consulta nuevamente el pago antes de repetir la operación."
        });
    }

    private async Task<(string? Codigo, bool SinAutorizacion, bool Problema)> ObtenerCodigoPedidoAsync(
        string pedidoId,
        string token,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await apiClient.ObtenerPedidoAsync(pedidoId, token, cancellationToken);
            if (EsSinAutorizacion(response))
            {
                return (null, true, false);
            }

            if (!response.IsSuccessStatusCode)
            {
                return (null, false, true);
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var documento = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var pedido = BuscarObjeto(documento.RootElement, "pedido") ?? documento.RootElement;
            return (ObtenerTexto(pedido, "codigoCorto"), false, false);
        }
        catch (HttpRequestException)
        {
            return (null, false, true);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (null, false, true);
        }
        catch (JsonException)
        {
            return (null, false, true);
        }
    }

    private static bool IntentarObtenerPagos(JsonElement elemento, out List<JsonElement> pagos)
    {
        if (elemento.ValueKind == JsonValueKind.Array)
        {
            pagos = elemento.EnumerateArray().ToList();
            return pagos.All(pago => pago.ValueKind == JsonValueKind.Object);
        }

        if (elemento.ValueKind == JsonValueKind.Object)
        {
            foreach (var nombre in new[] { "pagos", "content", "data", "results", "resultado" })
            {
                if (ObtenerPropiedad(elemento, nombre, out var contenido)
                    && IntentarObtenerPagos(contenido, out pagos))
                {
                    return true;
                }
            }
        }

        pagos = [];
        return false;
    }

    private static async Task<PagoCajaViewModel> LeerPagoJsonAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var documento = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var pago = BuscarObjeto(documento.RootElement, "pago")
            ?? BuscarObjeto(documento.RootElement, "data")
            ?? documento.RootElement;
        return new PagoCajaViewModel
        {
            Id = ObtenerTexto(pago, "id") ?? string.Empty,
            Estado = ObtenerTexto(pago, "estado")?.ToUpperInvariant() ?? string.Empty,
            EstadoPedido = ObtenerTexto(pago, "estadoPedido")?.ToUpperInvariant() ?? string.Empty
        };
    }

    private static bool PagoReembolsadoEsperado(PagoCajaViewModel pago, long pagoId)
    {
        return pago.Id == pagoId.ToString(CultureInfo.InvariantCulture)
            && pago.Estado == "REEMBOLSADO"
            && pago.EstadoPedido == "REEMBOLSADO";
    }

    private async Task<ResultadoPago> ObtenerPagoAsync(
        string pedidoId,
        string token,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await apiClient.ObtenerPagoPorPedidoAsync(
                pedidoId,
                token,
                cancellationToken);

            if (EsSinAutorizacion(response))
            {
                return new ResultadoPago(null, null, true);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return new ResultadoPago(null, null, false);
            }

            if (!response.IsSuccessStatusCode)
            {
                return new ResultadoPago(
                    null,
                    await LeerMensajeErrorAsync(
                        response,
                        cancellationToken),
                    false);
            }

            await using var stream =
                await response.Content.ReadAsStreamAsync(
                    cancellationToken);

            using var documento = await JsonDocument.ParseAsync(
                stream,
                cancellationToken: cancellationToken);

            var datos = BuscarObjeto(
                    documento.RootElement,
                    "pago")
                ?? BuscarObjeto(
                    documento.RootElement,
                    "data")
                ?? documento.RootElement;

            return new ResultadoPago(
                new PagoCajaViewModel
                {
                    Id = ObtenerTexto(
                        datos,
                        "id",
                        "pagoId") ?? string.Empty,

                    Estado = ObtenerTexto(
                        datos,
                        "estado",
                        "estadoPago")?.ToUpperInvariant() ?? string.Empty,

                    MetodoPago = ObtenerTexto(
                        datos,
                        "metodoPago",
                        "metodo") ?? string.Empty,

                    Total = ObtenerDecimal(
                        datos,
                        "total",
                        "montoTotal",
                        "totalPedido") ?? 0m,

                    MontoRecibido = ObtenerDecimal(
                        datos,
                        "montoRecibido"),

                    Cambio = ObtenerDecimal(
                        datos,
                        "cambio"),

                    MotivoReembolso = ObtenerTexto(
                        datos,
                        "motivoReembolso"),

                    EstadoPedido = ObtenerTexto(datos, "estadoPedido")?.ToUpperInvariant() ?? string.Empty,
                    ProductoFaltanteNombre = ObtenerTexto(datos, "productoFaltanteNombre"),
                    MotivoSolicitudReembolso = ObtenerTexto(datos, "motivoSolicitudReembolso"),
                    SolicitadoPor = ObtenerTexto(datos, "solicitadoPor"),
                    FechaSolicitudReembolso = ObtenerFechaHora(datos, "fechaSolicitudReembolso")
                },
                null,
                false);
        }
        catch (HttpRequestException)
        {
            return new ResultadoPago(
                null,
                "No fue posible consultar el pago. Inténtalo nuevamente.",
                false);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new ResultadoPago(
                null,
                "El servidor tardó demasiado en responder. Inténtalo nuevamente.",
                false);
        }
        catch (JsonException)
        {
            return new ResultadoPago(
                null,
                "La respuesta del pago no tiene un formato válido.",
                false);
        }
    }

    private IActionResult IrAlLogin()
    {
        HttpContext.Session.Clear();

        return RedirectToAction(
            "Login",
            "Account",
            new
            {
                aviso = "La sesión venció o no tienes permiso. Inicia sesión nuevamente."
            });
    }

    private static bool EsSinAutorizacion(HttpResponseMessage response)
    {
        return response.StatusCode is
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden;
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
                await response.Content.ReadAsStreamAsync(
                    cancellationToken),
                cancellationToken: cancellationToken);

            return ObtenerTexto(
                documento.RootElement,
                "mensaje")
                ?? mensajePredeterminado;
        }
        catch (JsonException)
        {
            return mensajePredeterminado;
        }
    }

    private static bool IntentarObtenerPedidos(
        JsonElement elemento,
        out List<JsonElement> pedidos)
    {
        if (elemento.ValueKind == JsonValueKind.Array)
        {
            pedidos = elemento.EnumerateArray().ToList();
            return true;
        }

        if (elemento.ValueKind == JsonValueKind.Object)
        {
            foreach (var nombre in new[]
            {
                "pedidos",
                "content",
                "data",
                "results",
                "resultado"
            })
            {
                if (ObtenerPropiedad(
                        elemento,
                        nombre,
                        out var contenido)
                    && IntentarObtenerPedidos(
                        contenido,
                        out pedidos))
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

    private static PedidoCajaViewModel ConvertirPedido(JsonElement pedido)
    {
        pedido = BuscarObjeto(pedido, "pedido") ?? pedido;

        var productos = ObtenerPropiedad(
                pedido,
                "productos",
                out var listaProductos)
            || ObtenerPropiedad(
                pedido,
                "detalles",
                out listaProductos)
            || ObtenerPropiedad(
                pedido,
                "items",
                out listaProductos)
            ? ObtenerElementos(listaProductos)
                .Select(ConvertirProducto)
                .ToList()
            : [];

        var total = ObtenerDecimal(
                pedido,
                "total",
                "montoTotal",
                "totalPedido",
                "importeTotal")
            ?? productos.Sum(producto => producto.Subtotal);

        return new PedidoCajaViewModel
        {
            Id = ObtenerTexto(
                pedido,
                "id",
                "pedidoId") ?? string.Empty,

            CodigoCorto = ObtenerTexto(
                pedido,
                "codigoCorto",
                "codigo",
                "codigoPedido") ?? "Pedido",

            ClienteOMesa = ObtenerClienteOMesa(pedido),

            Estado = ObtenerTexto(
                pedido,
                "estado") ?? string.Empty,

            Total = total,

            Productos = productos
        };
    }

    private static ProductoCajaViewModel ConvertirProducto(JsonElement producto)
    {
        var datosProducto = BuscarObjeto(
            producto,
            "producto") ?? producto;

        var nombre = ObtenerTexto(
                producto,
                "nombreProducto",
                "productoNombre",
                "nombre")
            ?? ObtenerTexto(
                datosProducto,
                "nombreProducto",
                "productoNombre",
                "nombre");

        var cantidadTexto = ObtenerTexto(
            producto,
            "cantidad",
            "quantity") ?? "1";

        var cantidad = decimal.TryParse(
            cantidadTexto,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var cantidadNumerica)
                ? cantidadNumerica
                : 1m;

        var subtotal = ObtenerDecimal(
                producto,
                "subtotal",
                "subTotal",
                "importe")
            ?? cantidad * (
                ObtenerDecimal(
                    producto,
                    "precioUnitario",
                    "precio",
                    "precioProducto")
                ?? ObtenerDecimal(
                    datosProducto,
                    "precio")
                ?? 0m);

        return new ProductoCajaViewModel
        {
            Nombre = nombre ?? "Producto",
            Cantidad = cantidadTexto,
            Subtotal = subtotal
        };
    }

    private static string ObtenerClienteOMesa(JsonElement pedido)
    {
        var clienteOMesa = ObtenerTexto(
            pedido,
            "clienteOMesa");

        if (!string.IsNullOrWhiteSpace(clienteOMesa))
        {
            return clienteOMesa;
        }

        var cliente = ObtenerTexto(
            pedido,
            "clienteNombre",
            "nombreCliente",
            "cliente");

        var mesa = ObtenerTexto(
            pedido,
            "mesaNombre",
            "numeroMesa",
            "mesa");

        return string.Join(" · ", new[]
        {
            string.IsNullOrWhiteSpace(cliente)
                ? null
                : $"Cliente: {cliente}",

            string.IsNullOrWhiteSpace(mesa)
                ? null
                : $"Mesa: {mesa}"
        }.Where(valor => valor is not null));
    }

    private static IEnumerable<JsonElement> ObtenerElementos(
        JsonElement elemento)
    {
        return elemento.ValueKind == JsonValueKind.Array
            ? elemento.EnumerateArray().ToArray()
            : [];
    }

    private static JsonElement? BuscarObjeto(
        JsonElement elemento,
        string nombre)
    {
        return ObtenerPropiedad(
                elemento,
                nombre,
                out var valor)
            && valor.ValueKind == JsonValueKind.Object
                ? valor
                : null;
    }

    private static string? ObtenerTexto(
        JsonElement elemento,
        params string[] nombres)
    {
        foreach (var nombre in nombres)
        {
            if (!ObtenerPropiedad(
                    elemento,
                    nombre,
                    out var valor))
            {
                continue;
            }

            if (valor.ValueKind is
                JsonValueKind.String or JsonValueKind.Number)
            {
                return valor.ToString();
            }

            if (valor.ValueKind == JsonValueKind.Object)
            {
                var textoAnidado = ObtenerTexto(
                    valor,
                    "nombre",
                    "numero",
                    "nombreCompleto");

                if (!string.IsNullOrWhiteSpace(textoAnidado))
                {
                    return textoAnidado;
                }
            }
        }

        return null;
    }

    private static decimal? ObtenerDecimal(
        JsonElement elemento,
        params string[] nombres)
    {
        foreach (var nombre in nombres)
        {
            if (!ObtenerPropiedad(
                    elemento,
                    nombre,
                    out var valor))
            {
                continue;
            }

            if (valor.ValueKind == JsonValueKind.Number
                && valor.TryGetDecimal(out var numero))
            {
                return numero;
            }

            if (valor.ValueKind == JsonValueKind.String
                && decimal.TryParse(
                    valor.GetString(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out numero))
            {
                return numero;
            }
        }

        return null;
    }

    private static DateTime? ObtenerFechaHora(JsonElement elemento, string nombre)
    {
        var texto = ObtenerTexto(elemento, nombre);
        return DateTime.TryParse(
            texto,
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind,
            out var fecha)
                ? fecha
                : null;
    }

    private static bool ObtenerPropiedad(
        JsonElement elemento,
        string nombre,
        out JsonElement valor)
    {
        if (elemento.ValueKind == JsonValueKind.Object)
        {
            foreach (var propiedad in elemento.EnumerateObject())
            {
                if (string.Equals(
                    propiedad.Name,
                    nombre,
                    StringComparison.OrdinalIgnoreCase))
                {
                    valor = propiedad.Value;
                    return true;
                }
            }
        }

        valor = default;
        return false;
    }

    private readonly record struct ResultadoPago(
        PagoCajaViewModel? Pago,
        string? Mensaje,
        bool SinAutorizacion);
}