using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;
using EasyMenu.Web.Controllers;
using EasyMenu.Web.Filters;
using EasyMenu.Web.Models;
using EasyMenu.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;

var fallos = 0;
await Ejecutar("Reservas usa rutas, métodos, DTO y autenticación de servicio", ReservasClienteRespetaContrato);
await Ejecutar("Reservas convierte errores HTTP y JSON inválido en resultados controlados", ReservasClienteManejaErroresHttp);
await Ejecutar("Reservas no envía solicitudes sin configuración válida", ReservasClienteExigeConfiguracion);
await Ejecutar("Reservas controla errores de conexión y timeout", ReservasClienteManejaErroresDeTransporte);
await Ejecutar("mesas lista y consulta por identificador mediante Reservas", MesasListaYConsulta);
await Ejecutar("mesas crea y edita con el contrato completo", MesasCreaYEdita);
await Ejecutar("mesas activa y desactiva mediante PUT con estado vigente", MesasCambiaEstadoMediantePut);
await Ejecutar("mesas rechaza datos inválidos y conserva el formulario", MesasRechazaDatosInvalidos);
await Ejecutar("mesas muestra errores 400, 404 y 409 sin perder los datos", MesasManejaErroresHttp);
await Ejecutar("mesas conserva la sesión ante errores 401 y 403 de Reservas", MesasConservaSesionAnteErroresDeReservas);
await Ejecutar("mesas permite consulta a los tres roles y limita modificaciones", MesasProtegePorRol);
await Ejecutar("reservas lista todas mediante GET", ReservasListaGeneral);
await Ejecutar("reservas busca por fecha mediante GET", ReservasBuscaPorFecha);
await Ejecutar("reservas consulta el detalle individual", ReservasConsultaIndividual);
await Ejecutar("reservas crea con el DTO del contrato", ReservasCreaConDtoCorrecto);
await Ejecutar("reservas edita con el DTO del contrato", ReservasEditaConDtoCorrecto);
await Ejecutar("reservas cambia estado mediante PATCH", ReservasCambiaEstado);
await Ejecutar("reservas cancela mediante PATCH sin DELETE", ReservasCancelaMedianteEstado);
await Ejecutar("reservas reactivan canceladas solo a estados permitidos", ReservasReactivaCanceladas);
await Ejecutar("reservas atendidas no pueden editarse ni cambiarse", ReservasAtendidasSonInmutables);
await Ejecutar("reservas rechaza fechas pasadas", ReservasRechazaFechasPasadas);
await Ejecutar("reservas valida fechas con la zona de El Salvador", ReservasValidaFechaEnElSalvador);
await Ejecutar("reservas rechaza cantidades inválidas", ReservasRechazaCantidadesInvalidas);
await Ejecutar("reservas conserva el error de conflicto 409", ReservasManejaConflicto);
await Ejecutar("reservas presenta el error 404", ReservasManejaNoEncontrado);
await Ejecutar("reservas aplica la autorización por rol", ReservasProtegePorRol);
await Ejecutar("cocina no recibe datos personales de reservas", CocinaNoRecibeTelefonoReserva);
await Ejecutar("cocina no puede modificar reservas", CocinaNoPuedeModificarReservas);
await Ejecutar("reservas conserva la sesión ante errores 401 y 403", ReservasConservaSesionAnteErrores);
await Ejecutar("el resumen consulta por fecha y deserializa todos sus campos", ResumenVentasConsultaFechaYDeserializaCampos);
await Ejecutar("el resumen usa la fecha actual de El Salvador", ResumenVentasUsaFechaElSalvador);
await Ejecutar("el resumen muestra los errores HTTP de la API", ResumenVentasMuestraErrorHttp);
await Ejecutar("las acciones de administración son exclusivas del administrador", AdminRechazaRolesNoPermitidos);
await Ejecutar("el personal se lista sin conservar contraseñas", PersonalListaUsuariosSinClave);
await Ejecutar("se pueden crear usuarios cajero y cocina con el contrato real", PersonalCreaRolesPermitidos);
await Ejecutar("personal rechaza roles inválidos sin llamar a la API", PersonalRechazaRolInvalido);
await Ejecutar("personal muestra errores HTTP al crear usuarios", PersonalMuestraErrorHttpAlCrear);
await Ejecutar("personal desactiva usuarios mediante PATCH", PersonalDesactivaUsuario);
await Ejecutar("el cobro consulta el pedido y usa el PagoDTO real", CobroConsultaPedidoYUsaPagoDto);
await Ejecutar("Caja busca códigos cortos de seis y diez caracteres", CajaBuscaPedidosPorCodigo);
await Ejecutar("la consulta pública por código puede omitir el ID interno", CajaConsultaPublicaDevuelveIdNulo);
await Ejecutar("Caja no encuentra pedidos ausentes en el listado autenticado", CajaCodigoNoEncontrado);
await Ejecutar("Caja rechaza pedidos sin ID interno numérico", CajaPedidoSinIdNumerico);
await Ejecutar("Caja oculta el cobro si falla la consulta previa del pago", CajaVistaBloqueaCobroSiConsultaPagoFalla);
await Ejecutar("Caja informa fallos al consultar el listado de pedidos", CajaInformaFalloAlConsultarPedidos);
await Ejecutar("el cobro rechaza identificadores internos inválidos", CobroRechazaIdInvalido);
await Ejecutar("el cobro rechaza pagos duplicados", CobroRechazaPagoDuplicado);
await Ejecutar("el cobro consulta pagos antes de decidir por el estado del pedido", CobroConsultaPagoAntesDeRechazarPedidoPagado);
await Ejecutar("el cobro se bloquea si no se puede determinar el pago existente", CobroBloqueaSiConsultaPagoFalla);
await Ejecutar("el cobro muestra el rechazo de duplicado de la API", CobroMuestraDuplicadoDeApi);
await Ejecutar("el cobro valida efectivo contra el total real", CobroValidaMontoContraTotalReal);
await Ejecutar("el reembolso rechaza motivos que superan 255 caracteres", ReembolsoRechazaMotivoLargo);
await Ejecutar("HU-13 autoriza cocina y administración y protege caja", ReembolsoPorProductoFaltanteProtegeRoles);
await Ejecutar("HU-13 envía detallePedidoId y conserva los campos del contrato", SolicitudReembolsoUsaDetalleReal);
await Ejecutar("HU-13 valida identificadores, confirmación y motivos", SolicitudReembolsoValidaEntrada);
await Ejecutar("HU-13 bloquea solicitudes repetidas", SolicitudReembolsoBloqueaDuplicados);
await Ejecutar("HU-13 conserva errores HTTP y consulta antes de enviar", SolicitudReembolsoConservaErroresApi);
await Ejecutar("HU-13 reconcilia solicitudes ambiguas sin reenviar", SolicitudReembolsoResuelveResultadoAmbiguo);
await Ejecutar("Caja recupera solicitudes pendientes desde la API", SolicitudesReembolsoSeRecuperanDesdeApi);
await Ejecutar("pagos históricos aceptan metadatos HU-13 nulos", PagoHistoricoAceptaMetadatosNulos);
await Ejecutar("Cocina separa las cinco etapas en pestañas y paneles", CocinaVistaContieneCincoPestanasPorEstado);
await Ejecutar("Cocina conserva formularios y estado de pestaña durante el refresco", CocinaVistaConservaEdicionYPestana);
await Ejecutar("Caja confirma la resolución con el DTO real", ReembolsoConfirmaEstadoFinal);
await Ejecutar("Caja reconcilia respuestas ambiguas antes de repetir", ReembolsoResuelveResultadoAmbiguo);
await Ejecutar("Cocina muestra solicitudes pendientes y bloquea su avance", CocinaBloqueaPedidosPendientesReembolso);
await Ejecutar("la caja informa respuestas 429 de la API", CajaInformaLimiteDeSolicitudes);
await Ejecutar("productos rechaza categorías manipuladas sin llamar a la API", ProductoRechazaCategoriaInvalida);
await Ejecutar("el login diferencia error del servidor de credenciales incorrectas", LoginDistingueErrorServidor);
await Ejecutar("el login informa el límite HTTP 429", LoginInformaLimiteDeIntentos);
await Ejecutar("el login exige todos los campos del DTO y limpia sesión", LoginValidaDtoYLimpiaSesion);
await Ejecutar("el logout limpia la sesión", LogoutLimpiaSesion);
await Ejecutar("RequireRole conserva la sesión y responde 403 para rol no permitido", RequireRoleRechazaRolNoPermitido);
await Ejecutar("RequireRole redirige al login cuando falta la sesión", RequireRoleRedirigeSinSesion);
await Ejecutar("RequireRole redirige cuando expira el JWT", RequireRoleRedirigeConTokenExpirado);

Console.WriteLine(fallos == 0 ? "Todas las pruebas pasaron." : $"{fallos} prueba(s) fallaron.");
Environment.ExitCode = fallos == 0 ? 0 : 1;

async Task Ejecutar(string nombre, Func<Task> prueba)
{
    try
    {
        await prueba();
        Console.WriteLine($"PASS {nombre}");
    }
    catch (Exception excepcion)
    {
        fallos++;
        Console.Error.WriteLine($"FAIL {nombre}: {excepcion.Message}");
    }
}

static async Task CajaInformaLimiteDeSolicitudes()
{
    var cliente = CrearCliente((_, _) =>
        Task.FromResult(new HttpResponseMessage(HttpStatusCode.TooManyRequests)));
    var resultado = await CrearCajaController(cliente).PedidosPorCobrar(CancellationToken.None);
    var modelo = (PedidosPorCobrarViewModel)((PartialViewResult)resultado).Model!;

    Verificar(modelo.Mensaje?.Contains("demasiadas solicitudes", StringComparison.OrdinalIgnoreCase) == true,
        "No se mostró un mensaje claro ante la respuesta 429.");
}

static async Task MesasListaYConsulta()
{
    const string mesaJson = """
        {"id":12,"numero":8,"capacidad":4,"activa":true,"fechaCreacion":"2026-01-02T03:04:05Z"}
        """;
    var rutas = new List<string>();
    var cliente = CrearClienteReservas((request, _) =>
    {
        rutas.Add($"{request.Method} {request.RequestUri!.AbsolutePath}");
        return Task.FromResult(JsonResponse(HttpStatusCode.OK, request.RequestUri.AbsolutePath switch
        {
            "/api/Mesas" => $"[{mesaJson}]",
            "/api/Mesas/12" => mesaJson,
            _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
        }));
    });
    var controller = CrearMesasController(cliente);

    var listado = await controller.ListaMesas(CancellationToken.None);
    var listadoParcial = listado as PartialViewResult;
    var modeloListado = listadoParcial?.Model as MesasAdminViewModel;
    Verificar(listadoParcial?.ViewName == "_ListaMesas" && modeloListado?.Mesas.Count == 1,
        $"No se devolvió el listado deserializado de mesas ({listadoParcial?.ViewName}, {modeloListado?.Mensaje}, {modeloListado?.Mesas.Count}).");

    var detalle = await controller.Detalle(12, CancellationToken.None);
    var detalleParcial = detalle as PartialViewResult;
    var modeloDetalle = detalleParcial?.Model as MesaDetalleViewModel;
    Verificar(detalleParcial?.ViewName == "_DetalleMesa" && modeloDetalle?.Mesa?.Id == 12,
        $"No se devolvió el detalle deserializado de la mesa ({detalleParcial?.ViewName}, {modeloDetalle?.Mensaje}, {modeloDetalle?.Mesa?.Id}).");
    Verificar(rutas.SequenceEqual(["GET /api/Mesas", "GET /api/Mesas/12"]),
        "El listado o detalle no usó la ruta GET correspondiente.");
}

static Task ResumenVentasUsaFechaElSalvador()
{
    var controller = CrearAdminController(CrearCliente((_, _) =>
        throw new InvalidOperationException("La vista inicial no debe llamar a la API.")));
    var resultado = (ViewResult)controller.ResumenVentas();
    var modelo = (ResumenVentasViewModel)resultado.Model!;
    var zonaElSalvador = TimeZoneInfo.FindSystemTimeZoneById("America/El_Salvador");
    var fechaEsperada = DateOnly.FromDateTime(
        TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, zonaElSalvador).DateTime)
        .ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    Verificar(modelo.Fecha == fechaEsperada,
        "El resumen inicial no usa la fecha comercial de El Salvador.");
    return Task.CompletedTask;
}

static async Task MesasCreaYEdita()
{
    const string mesaJson = """
        {"id":12,"numero":8,"capacidad":5,"activa":false,"fechaCreacion":"2026-01-02T03:04:05Z"}
        """;
    var solicitudes = new List<(HttpMethod Metodo, string Ruta, string Cuerpo)>();
    var cliente = CrearClienteReservas(async (request, cancellationToken) =>
    {
        var cuerpo = await request.Content!.ReadAsStringAsync(cancellationToken);
        solicitudes.Add((request.Method, request.RequestUri!.AbsolutePath, cuerpo));
        return JsonResponse(request.Method == HttpMethod.Post ? HttpStatusCode.Created : HttpStatusCode.OK, mesaJson);
    });
    var controller = CrearMesasController(cliente);

    var crear = await controller.Crear(new MesaFormularioViewModel { Numero = 8, Capacidad = 4 }, CancellationToken.None);
    var editar = await controller.Editar(12, new MesaFormularioViewModel
    {
        Numero = 8,
        Capacidad = 5,
        Activa = false
    }, CancellationToken.None);

    Verificar(crear is RedirectToActionResult { ActionName: nameof(MesasController.Index) }
        && editar is RedirectToActionResult { ActionName: nameof(MesasController.Index) },
        "La creación o edición correcta no regresó al listado.");
    Verificar(solicitudes.Select(solicitud => (solicitud.Metodo, solicitud.Ruta))
        .SequenceEqual([(HttpMethod.Post, "/api/Mesas"), (HttpMethod.Put, "/api/Mesas/12")]),
        "La creación o edición no usó el método y la ruta del contrato.");
    using var createJson = JsonDocument.Parse(solicitudes[0].Cuerpo);
    Verificar(createJson.RootElement.EnumerateObject().Select(propiedad => propiedad.Name)
            .ToHashSet(StringComparer.Ordinal).SetEquals(["numero", "capacidad"])
        && createJson.RootElement.GetProperty("numero").GetInt32() == 8
        && createJson.RootElement.GetProperty("capacidad").GetInt32() == 4,
        "La creación envió campos extra o datos incorrectos.");
    using var updateJson = JsonDocument.Parse(solicitudes[1].Cuerpo);
    Verificar(updateJson.RootElement.EnumerateObject().Select(propiedad => propiedad.Name)
            .ToHashSet(StringComparer.Ordinal).SetEquals(["numero", "capacidad", "activa"])
        && updateJson.RootElement.GetProperty("numero").GetInt32() == 8
        && updateJson.RootElement.GetProperty("capacidad").GetInt32() == 5
        && !updateJson.RootElement.GetProperty("activa").GetBoolean(),
        "La edición no envió el DTO completo de actualización.");
}

static async Task MesasCambiaEstadoMediantePut()
{
    var activa = true;
    var metodos = new List<HttpMethod>();
    var estadosEnviados = new List<bool>();
    var cliente = CrearClienteReservas(async (request, cancellationToken) =>
    {
        metodos.Add(request.Method);
        if (request.Method == HttpMethod.Put)
        {
            var cuerpo = await request.Content!.ReadAsStringAsync(cancellationToken);
            using var documento = JsonDocument.Parse(cuerpo);
            activa = documento.RootElement.GetProperty("activa").GetBoolean();
            estadosEnviados.Add(activa);
        }

        return JsonResponse(HttpStatusCode.OK,
            $$"""{"id":12,"numero":8,"capacidad":4,"activa":{{activa.ToString().ToLowerInvariant()}},"fechaCreacion":"2026-01-02T03:04:05Z"}""");
    });
    var controller = CrearMesasController(cliente);

    var desactivar = await controller.CambiarEstado(12, CancellationToken.None);
    var activar = await controller.CambiarEstado(12, CancellationToken.None);

    Verificar(desactivar is RedirectToActionResult && activar is RedirectToActionResult,
        "El cambio de estado no regresó al listado.");
    Verificar(metodos.SequenceEqual([HttpMethod.Get, HttpMethod.Put, HttpMethod.Get, HttpMethod.Put])
        && estadosEnviados.SequenceEqual([false, true]),
        "La activación o desactivación no consultó el estado vigente y usó PUT.");
    Verificar(controller.TempData["MensajeExito"] as string == "La mesa se activó correctamente.",
        "No se mostró la confirmación del último cambio de estado.");
}

static async Task MesasRechazaDatosInvalidos()
{
    var llamadasApi = 0;
    var cliente = CrearClienteReservas((_, _) =>
    {
        llamadasApi++;
        throw new InvalidOperationException("No se debía llamar a Reservas.");
    });
    var modelo = new MesaFormularioViewModel { Numero = 0, Capacidad = 0 };
    var validaciones = new List<ValidationResult>();
    var valido = Validator.TryValidateObject(
        modelo,
        new ValidationContext(modelo),
        validaciones,
        validateAllProperties: true);
    var controller = CrearMesasController(cliente);
    foreach (var validacion in validaciones)
    {
        foreach (var miembro in validacion.MemberNames)
        {
            controller.ModelState.AddModelError(miembro, validacion.ErrorMessage!);
        }
    }

    var resultado = await controller.Crear(modelo, CancellationToken.None);
    Verificar(!valido && validaciones.Count >= 2,
        "El número o capacidad igual a cero pasó la validación del modelo.");
    Verificar(resultado is ViewResult && llamadasApi == 0,
        "Se envió a la API un formulario inválido o no se conservó la vista.");
    Verificar(modelo.Numero == 0 && modelo.Capacidad == 0,
        "No se conservaron los datos ingresados al devolver el formulario inválido.");
}

static async Task MesasManejaErroresHttp()
{
    const string mensaje = "Mesa duplicada o no disponible.";
    var cliente = CrearClienteReservas((request, _) => Task.FromResult(request.Method switch
    {
        var metodo when metodo == HttpMethod.Post => JsonResponse(
            HttpStatusCode.BadRequest,
            """{"estado":400,"mensaje":"Número de mesa inválido.","fecha":"2026-11-18"}"""),
        var metodo when metodo == HttpMethod.Get => JsonResponse(
            HttpStatusCode.NotFound,
            """{"estado":404,"mensaje":"No existe la mesa.","fecha":"2026-11-18"}"""),
        _ => JsonResponse(
            HttpStatusCode.Conflict,
            $$"""{"estado":409,"mensaje":"{{mensaje}}","fecha":"2026-11-18"}""")
    }));
    var controller = CrearMesasController(cliente);

    var error400 = await controller.Crear(
        new MesaFormularioViewModel { Numero = 0, Capacidad = 2 }, CancellationToken.None);
    Verificar(error400 is ViewResult
        && controller.ModelState.Values.SelectMany(valor => valor.Errors)
            .Any(error => error.ErrorMessage == "Número de mesa inválido."),
        "No se mostró el mensaje de la API ante el error 400.");
    controller.ModelState.Clear();

    var error404 = await controller.Detalle(12, CancellationToken.None);
    Verificar(error404 is PartialViewResult
        {
            Model: MesaDetalleViewModel { Mensaje: "No existe la mesa." }
        },
        "No se mostró el mensaje de la API ante el error 404.");
    controller.ModelState.Clear();

    var error409 = await controller.Editar(12, new MesaFormularioViewModel
    {
        Numero = 8,
        Capacidad = 4,
        Activa = true
    }, CancellationToken.None);
    Verificar(error409 is ViewResult
        && controller.ModelState.Values.SelectMany(valor => valor.Errors)
            .Any(error => error.ErrorMessage == mensaje)
        && ((MesaFormularioViewModel)((ViewResult)error409).Model!).Numero == 8,
        "No se mostró el conflicto ni se conservaron los datos ante el error 409.");
}

static async Task MesasConservaSesionAnteErroresDeReservas()
{
    foreach (var estado in new[] { HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden })
    {
        var mensaje = $"Reservas rechazó la solicitud ({(int)estado}).";
        var cliente = CrearClienteReservas((_, _) => Task.FromResult(JsonResponse(
            estado,
            $$"""{"estado":{{(int)estado}},"mensaje":"{{mensaje}}","fecha":"2026-11-18"}""")));
        var sesion = new TestSession(("Token", "jwt"), ("Rol", "ADMINISTRADOR"));
        var controller = new MesasController(cliente);
        PrepararController(controller, sesion);

        var resultado = await controller.Crear(
            new MesaFormularioViewModel { Numero = 8, Capacidad = 4 },
            CancellationToken.None);

        Verificar(resultado is ViewResult
            && controller.ModelState.Values.SelectMany(valor => valor.Errors)
                .Any(error => error.ErrorMessage == mensaje),
            $"No se mostró el error {((int)estado)} de Reservas.");
        Verificar(sesion.TryGetValue("Token", out _) && sesion.TryGetValue("Rol", out _),
            $"El error {((int)estado)} de Reservas borró la sesión Web.");
    }
}

static Task MesasProtegePorRol()
{
    var atributoControlador = (RequireRoleAttribute?)Attribute.GetCustomAttribute(
        typeof(MesasController),
        typeof(RequireRoleAttribute));
    Verificar(atributoControlador is not null,
        "El controlador de mesas no requiere un rol autenticado.");

    foreach (var rol in new[] { "ADMINISTRADOR", "CAJERO", "COCINA" })
    {
        var sesionConsulta = new TestSession(("Token", "jwt"), ("Rol", rol));
        var controllerConsulta = CrearMesasController(
            CrearClienteReservas((_, _) => throw new InvalidOperationException()), rol);
        var contextoConsulta = CrearFiltroContexto(controllerConsulta, sesionConsulta);
        atributoControlador!.OnActionExecuting(contextoConsulta);
        Verificar(contextoConsulta.Result is null,
            $"El rol {rol} no pudo consultar las mesas.");
    }

    var accionesDeModificacion = new[]
    {
        nameof(MesasController.Crear),
        nameof(MesasController.Editar),
        nameof(MesasController.CambiarEstado)
    };
    foreach (var accion in accionesDeModificacion)
    {
        var metodos = typeof(MesasController).GetMethods()
            .Where(metodo => metodo.Name == accion
                && Attribute.IsDefined(metodo, typeof(RequireRoleAttribute), inherit: false));
        foreach (var metodo in metodos)
        {
            var atributo = (RequireRoleAttribute?)Attribute.GetCustomAttribute(
                metodo,
                typeof(RequireRoleAttribute),
                inherit: false);
            Verificar(atributo is not null,
                $"La acción {accion} no tiene un filtro de rol propio.");
            if (Attribute.IsDefined(metodo, typeof(HttpPostAttribute), inherit: false))
            {
                Verificar(Attribute.IsDefined(metodo, typeof(ValidateAntiForgeryTokenAttribute), inherit: false),
                    $"La acción {accion} no exige antiforgery.");
            }

            foreach (var rol in new[] { "ADMINISTRADOR", "CAJERO", "COCINA" })
            {
                var sesion = new TestSession(("Token", "jwt"), ("Rol", rol));
                var controller = CrearMesasController(
                    CrearClienteReservas((_, _) => throw new InvalidOperationException()), rol);
                var contexto = CrearFiltroContexto(controller, sesion);
                atributo!.OnActionExecuting(contexto);
                Verificar(
                    rol == "ADMINISTRADOR"
                        ? contexto.Result is null
                        : contexto.Result is StatusCodeResult { StatusCode: StatusCodes.Status403Forbidden },
                    $"El rol {rol} tuvo acceso incorrecto a {accion}.");
                Verificar(sesion.TryGetValue("Token", out _) && sesion.TryGetValue("Rol", out _),
                    $"La acción {accion} alteró la sesión del rol {rol}.");
            }
        }
    }
    return Task.CompletedTask;
}

static async Task ReservasListaGeneral()
{
    var ruta = string.Empty;
    var cliente = CrearClienteReservas((request, _) =>
    {
        ruta = $"{request.Method} {request.RequestUri!.AbsolutePath}";
        return Task.FromResult(JsonResponse(HttpStatusCode.OK, $"[{JsonReserva()}]"));
    });

    var resultado = await CrearReservasController(cliente).Lista(null, CancellationToken.None);

    Verificar(resultado is PartialViewResult { ViewName: "_ListaReservas", Model: ReservasListaViewModel { Reservas.Count: 1 } },
        "No se presentó el listado general de reservas.");
    Verificar(ruta == "GET /api/Reservas", "El listado general no usó GET /api/Reservas.");
}

static async Task ReservasBuscaPorFecha()
{
    var fecha = DateOnly.FromDateTime(DateTime.Today).AddDays(3);
    var ruta = string.Empty;
    var cliente = CrearClienteReservas((request, _) =>
    {
        ruta = $"{request.Method} {request.RequestUri!.AbsolutePath}";
        return Task.FromResult(JsonResponse(HttpStatusCode.OK, $"[{JsonReserva(fecha)}]"));
    });

    var resultado = await CrearReservasController(cliente).Lista(fecha, CancellationToken.None);

    Verificar(resultado is PartialViewResult
        {
            Model: ReservasListaViewModel { FechaFiltro: var fechaFiltro, Reservas.Count: 1 }
        } && fechaFiltro == fecha,
        "No se presentó el listado filtrado por fecha.");
    Verificar(ruta == $"GET /api/Reservas/fecha/{fecha:yyyy-MM-dd}",
        "La búsqueda no usó GET /api/Reservas/fecha/{fecha}.");
}

static async Task ReservasConsultaIndividual()
{
    var ruta = string.Empty;
    var cliente = CrearClienteReservas((request, _) =>
    {
        ruta = $"{request.Method} {request.RequestUri!.AbsolutePath}";
        return Task.FromResult(JsonResponse(HttpStatusCode.OK, JsonReserva()));
    });

    var resultado = await CrearReservasController(cliente).Detalle(42, CancellationToken.None);

    Verificar(resultado is ViewResult
        {
            Model: ReservaDetalleViewModel { Reserva: { Id: 42, NumeroMesa: 8 } }
        },
        "No se presentó la reserva individual.");
    Verificar(ruta == "GET /api/Reservas/42", "El detalle no usó GET /api/Reservas/{id}.");
}

static async Task ReservasCreaConDtoCorrecto()
{
    var solicitudes = new List<(HttpMethod Metodo, string Ruta, string Cuerpo)>();
    var cliente = CrearClienteReservas(async (request, cancellationToken) =>
    {
        var ruta = request.RequestUri!.AbsolutePath;
        if (ruta == "/api/Mesas")
        {
            return JsonResponse(HttpStatusCode.OK, JsonMesas());
        }

        var cuerpo = await request.Content!.ReadAsStringAsync(cancellationToken);
        solicitudes.Add((request.Method, ruta, cuerpo));
        return JsonResponse(HttpStatusCode.Created, JsonReserva());
    });
    var modelo = ReservaFormularioValido();
    var controller = CrearReservasController(cliente);

    var resultado = await controller.Crear(modelo, CancellationToken.None);

    Verificar(resultado is RedirectToActionResult { ActionName: nameof(ReservasController.Index) },
        "La creación correcta no regresó al listado.");
    Verificar(solicitudes.Count == 1
        && solicitudes[0].Metodo == HttpMethod.Post
        && solicitudes[0].Ruta == "/api/Reservas",
        "La creación no usó POST /api/Reservas.");
    using var documento = JsonDocument.Parse(solicitudes[0].Cuerpo);
    Verificar(documento.RootElement.EnumerateObject().Select(propiedad => propiedad.Name)
            .ToHashSet(StringComparer.Ordinal)
            .SetEquals(["nombreCliente", "telefono", "fechaReserva", "horaReserva", "cantidadPersonas", "mesaId", "observaciones"])
        && documento.RootElement.GetProperty("nombreCliente").GetString() == modelo.NombreCliente
        && documento.RootElement.GetProperty("telefono").GetString() == modelo.Telefono
        && documento.RootElement.GetProperty("cantidadPersonas").GetInt32() == modelo.CantidadPersonas
        && documento.RootElement.GetProperty("mesaId").GetInt32() == modelo.MesaId,
        "La creación no serializó el DTO requerido.");
}

static async Task ReservasEditaConDtoCorrecto()
{
    var solicitudes = new List<(HttpMethod Metodo, string Ruta, string? Cuerpo)>();
    var cliente = CrearClienteReservas(async (request, cancellationToken) =>
    {
        var ruta = request.RequestUri!.AbsolutePath;
        if (ruta == "/api/Mesas")
        {
            return JsonResponse(HttpStatusCode.OK, JsonMesas());
        }

        if (ruta == "/api/Reservas/42" && request.Method == HttpMethod.Get)
        {
            solicitudes.Add((request.Method, ruta, null));
            return JsonResponse(HttpStatusCode.OK, JsonReserva());
        }

        var cuerpo = await request.Content!.ReadAsStringAsync(cancellationToken);
        solicitudes.Add((request.Method, ruta, cuerpo));
        return JsonResponse(HttpStatusCode.OK, JsonReserva());
    });
    var modelo = ReservaFormularioValido();
    var controller = CrearReservasController(cliente);

    var resultado = await controller.Editar(42, modelo, CancellationToken.None);

    Verificar(resultado is RedirectToActionResult { ActionName: nameof(ReservasController.Index) },
        "La edición correcta no regresó al listado.");
    Verificar(solicitudes.Count == 2
        && solicitudes[0] == (HttpMethod.Get, "/api/Reservas/42", (string?)null)
        && solicitudes[1].Metodo == HttpMethod.Put
        && solicitudes[1].Ruta == "/api/Reservas/42",
        "La edición no usó PUT /api/Reservas/{id}.");
    using var documento = JsonDocument.Parse(solicitudes[1].Cuerpo!);
    Verificar(documento.RootElement.EnumerateObject().Select(propiedad => propiedad.Name)
            .ToHashSet(StringComparer.Ordinal)
            .SetEquals(["nombreCliente", "telefono", "fechaReserva", "horaReserva", "cantidadPersonas", "mesaId", "observaciones"])
        && documento.RootElement.GetProperty("nombreCliente").GetString() == modelo.NombreCliente
        && documento.RootElement.GetProperty("mesaId").GetInt32() == modelo.MesaId,
        "La edición no serializó el DTO requerido.");
}

static async Task ReservasCambiaEstado()
{
    var solicitudes = new List<(HttpMethod Metodo, string Ruta, string? Cuerpo)>();
    var cliente = CrearClienteReservas(async (request, cancellationToken) =>
    {
        var cuerpo = request.Content is null
            ? null
            : await request.Content.ReadAsStringAsync(cancellationToken);
        solicitudes.Add((request.Method, request.RequestUri!.AbsolutePath, cuerpo));
        return JsonResponse(
            HttpStatusCode.OK,
            JsonReserva(estado: request.Method == HttpMethod.Get ? "PENDIENTE" : "CONFIRMADA"));
    });

    var resultado = await CrearReservasController(cliente).CambiarEstado(
        42,
        "CONFIRMADA",
        CancellationToken.None);

    Verificar(resultado is RedirectToActionResult,
        "El cambio de estado correcto no regresó al listado.");
    Verificar(solicitudes.SequenceEqual([
            (HttpMethod.Get, "/api/Reservas/42", (string?)null),
            (HttpMethod.Patch, "/api/Reservas/42/estado", solicitudes.Last().Cuerpo)
        ])
        && solicitudes[1].Cuerpo is not null,
        "El estado no se envió mediante PATCH.");
    using var documento = JsonDocument.Parse(solicitudes[1].Cuerpo!);
    Verificar(documento.RootElement.EnumerateObject().Select(propiedad => propiedad.Name)
            .SequenceEqual(["estado"])
        && documento.RootElement.GetProperty("estado").GetString() == "CONFIRMADA",
        "El PATCH no envió el JSON {\"estado\":\"CONFIRMADA\"}.");
}

static async Task ReservasCancelaMedianteEstado()
{
    var metodos = new List<HttpMethod>();
    string? estado = null;
    var cliente = CrearClienteReservas(async (request, cancellationToken) =>
    {
        metodos.Add(request.Method);
        if (request.Method == HttpMethod.Patch)
        {
            using var documento = JsonDocument.Parse(
                await request.Content!.ReadAsStringAsync(cancellationToken));
            estado = documento.RootElement.GetProperty("estado").GetString();
        }

        return JsonResponse(
            HttpStatusCode.OK,
            JsonReserva(estado: request.Method == HttpMethod.Get ? "PENDIENTE" : "CANCELADA"));
    });

    var resultado = await CrearReservasController(cliente).Cancelar(42, CancellationToken.None);

    Verificar(resultado is RedirectToActionResult
        && metodos.SequenceEqual([HttpMethod.Get, HttpMethod.Patch])
        && estado == "CANCELADA",
        "La cancelación no cambió el estado mediante PATCH sin DELETE.");
}

static async Task ReservasReactivaCanceladas()
{
    foreach (var estadoDestino in new[] { "PENDIENTE", "CONFIRMADA" })
    {
        var solicitudes = new List<(HttpMethod Metodo, string Ruta, string? Cuerpo)>();
        var cliente = CrearClienteReservas(async (request, cancellationToken) =>
        {
            var ruta = request.RequestUri!.AbsolutePath;
            var cuerpo = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            solicitudes.Add((request.Method, ruta, cuerpo));
            return JsonResponse(
                HttpStatusCode.OK,
                JsonReserva(estado: request.Method == HttpMethod.Get ? "CANCELADA" : estadoDestino));
        });

        var resultado = await CrearReservasController(cliente).CambiarEstado(
            42,
            estadoDestino,
            CancellationToken.None);

        Verificar(resultado is RedirectToActionResult
            && solicitudes.Count == 2
            && solicitudes[0].Metodo == HttpMethod.Get
            && solicitudes[1].Metodo == HttpMethod.Patch,
            $"No se reactivó una reserva CANCELADA a {estadoDestino}.");
        using var documento = JsonDocument.Parse(solicitudes[1].Cuerpo!);
        Verificar(documento.RootElement.GetProperty("estado").GetString() == estadoDestino,
            $"La reactivación no envió el estado {estadoDestino} al endpoint real.");
    }

    var llamadasApi = 0;
    var clienteInvalido = CrearClienteReservas((_, _) =>
    {
        llamadasApi++;
        throw new InvalidOperationException("No se debe consultar la API con un estado no permitido.");
    });
    var resultadoInvalido = await CrearReservasController(clienteInvalido).CambiarEstado(
        42,
        "ATENDIDA",
        CancellationToken.None);
    Verificar(resultadoInvalido is BadRequestResult && llamadasApi == 0,
        "CambiarEstado permitió un estado fuera de las opciones de la acción.");
}

static async Task ReservasAtendidasSonInmutables()
{
    var solicitudes = new List<(HttpMethod Metodo, string Ruta)>();
    var cliente = CrearClienteReservas((request, _) =>
    {
        var ruta = request.RequestUri!.AbsolutePath;
        solicitudes.Add((request.Method, ruta));
        var cuerpo = ruta == "/api/Mesas"
            ? JsonMesas()
            : JsonReserva(estado: "ATENDIDA");
        return Task.FromResult(JsonResponse(HttpStatusCode.OK, cuerpo));
    });

    var controller = CrearReservasController(cliente);
    var editarGet = await controller.Editar(42, CancellationToken.None);
    var editarPost = await controller.Editar(42, ReservaFormularioValido(), CancellationToken.None);
    var cancelar = await controller.Cancelar(42, CancellationToken.None);

    Verificar(editarGet is RedirectToActionResult
        && editarPost is RedirectToActionResult
        && cancelar is RedirectToActionResult,
        "Una reserva ATENDIDA no fue bloqueada en el servidor.");
    Verificar(solicitudes.Count == 4
        && solicitudes.Count(solicitud => solicitud.Metodo == HttpMethod.Get
            && solicitud.Ruta == "/api/Reservas/42") == 3
        && solicitudes.Count(solicitud => solicitud.Metodo == HttpMethod.Get
            && solicitud.Ruta == "/api/Mesas") == 1
        && solicitudes.All(solicitud => solicitud.Metodo == HttpMethod.Get),
        "Se intentó editar o cambiar el estado de una reserva ATENDIDA.");
}

static async Task ReservasRechazaFechasPasadas()
{
    var llamadasCrear = 0;
    var cliente = CrearClienteReservas((request, _) => Task.FromResult(
        request.RequestUri!.AbsolutePath == "/api/Mesas"
            ? JsonResponse(HttpStatusCode.OK, JsonMesas())
            : (++llamadasCrear, JsonResponse(HttpStatusCode.Created, JsonReserva())).Item2));
    var modelo = ReservaFormularioValido();
    modelo.FechaReserva = DateOnly.FromDateTime(DateTime.Today).AddDays(-1);
    var controller = CrearReservasController(cliente);

    var resultado = await controller.Crear(modelo, CancellationToken.None);

    Verificar(resultado is ViewResult && llamadasCrear == 0
        && controller.ModelState.ContainsKey(nameof(ReservaFormularioViewModel.FechaReserva)),
        "Una fecha pasada llegó a la API o no se informó en el formulario.");
}

static async Task ReservasValidaFechaEnElSalvador()
{
    var zonaElSalvador = TimeZoneInfo.FindSystemTimeZoneById("America/El_Salvador");
    var fechaHoraFutura = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, zonaElSalvador)
        .AddHours(2);
    var fechaReserva = DateOnly.FromDateTime(fechaHoraFutura.DateTime);
    var horaReserva = TimeOnly.FromDateTime(fechaHoraFutura.DateTime);
    var zonaAnterior = Environment.GetEnvironmentVariable("TZ");
    var llamadasCrear = 0;

    try
    {
        Environment.SetEnvironmentVariable("TZ", "Pacific/Kiritimati");
        TimeZoneInfo.ClearCachedData();
        var horaLocalServidor = DateTime.Now;
        var fechaHoraReservada = fechaReserva.ToDateTime(horaReserva);
        Verificar(fechaHoraReservada <= horaLocalServidor,
            "La prueba no reprodujo la diferencia entre la zona del servidor y El Salvador.");

        var cliente = CrearClienteReservas((request, _) =>
        {
            if (request.RequestUri!.AbsolutePath == "/api/Mesas")
            {
                return Task.FromResult(JsonResponse(HttpStatusCode.OK, JsonMesas()));
            }

            llamadasCrear++;
            return Task.FromResult(JsonResponse(HttpStatusCode.Created, JsonReserva(fechaReserva)));
        });
        var modelo = ReservaFormularioValido();
        modelo.FechaReserva = fechaReserva;
        modelo.HoraReserva = horaReserva;

        var resultado = await CrearReservasController(cliente).Crear(modelo, CancellationToken.None);

        Verificar(resultado is RedirectToActionResult && llamadasCrear == 1,
            "Se rechazó una hora futura de El Salvador por usar la zona del servidor.");
    }
    finally
    {
        Environment.SetEnvironmentVariable("TZ", zonaAnterior);
        TimeZoneInfo.ClearCachedData();
    }
}

static async Task ReservasRechazaCantidadesInvalidas()
{
    var llamadasCrear = 0;
    var cliente = CrearClienteReservas((request, _) => Task.FromResult(
        request.RequestUri!.AbsolutePath == "/api/Mesas"
            ? JsonResponse(HttpStatusCode.OK, JsonMesas())
            : (++llamadasCrear, JsonResponse(HttpStatusCode.Created, JsonReserva())).Item2));
    var modelo = ReservaFormularioValido();
    modelo.CantidadPersonas = 0;
    var controller = CrearReservasController(cliente);
    AgregarValidaciones(controller, modelo);

    var resultado = await controller.Crear(modelo, CancellationToken.None);

    Verificar(resultado is ViewResult && llamadasCrear == 0
        && controller.ModelState.ContainsKey(nameof(ReservaFormularioViewModel.CantidadPersonas)),
        "Una cantidad inválida llegó a la API o no se informó en el formulario.");
}

static async Task ReservasManejaConflicto()
{
    var cliente = CrearClienteReservas((request, _) => Task.FromResult(
        request.RequestUri!.AbsolutePath == "/api/Mesas"
            ? JsonResponse(HttpStatusCode.OK, JsonMesas())
            : JsonResponse(HttpStatusCode.Conflict,
                """{"estado":409,"mensaje":"La mesa ya tiene una reserva en ese horario.","fecha":"2026-11-18"}""")));
    var modelo = ReservaFormularioValido();
    var controller = CrearReservasController(cliente);

    var resultado = await controller.Crear(modelo, CancellationToken.None);

    Verificar(resultado is ViewResult
        && controller.ModelState.Values.SelectMany(valor => valor.Errors)
            .Any(error => error.ErrorMessage == "La mesa ya tiene una reserva en ese horario.")
        && ReferenceEquals(((ViewResult)resultado).Model, modelo),
        "No se mostró el conflicto 409 o se perdieron los datos del formulario.");
}

static async Task ReservasManejaNoEncontrado()
{
    var cliente = CrearClienteReservas((_, _) => Task.FromResult(JsonResponse(
        HttpStatusCode.NotFound,
        """{"estado":404,"mensaje":"No existe la reserva solicitada.","fecha":"2026-11-18"}""")));

    var resultado = await CrearReservasController(cliente).Detalle(42, CancellationToken.None);

    Verificar(resultado is ViewResult
        {
            Model: ReservaDetalleViewModel { Mensaje: "No existe la reserva solicitada.", Reserva: null }
        },
        "No se presentó claramente el error 404.");
}

static Task ReservasProtegePorRol()
{
    var atributoControlador = (RequireRoleAttribute?)Attribute.GetCustomAttribute(
        typeof(ReservasController),
        typeof(RequireRoleAttribute));
    Verificar(atributoControlador is not null, "Reservas no requiere una sesión con rol autorizado.");

    foreach (var rol in new[] { "ADMINISTRADOR", "CAJERO", "COCINA" })
    {
        var controlador = CrearReservasController(
            CrearClienteReservas((_, _) => throw new InvalidOperationException()),
            rol);
        var contexto = CrearFiltroContexto(
            controlador,
            new TestSession(("Token", "jwt"), ("Rol", rol)));
        atributoControlador!.OnActionExecuting(contexto);
        Verificar(contexto.Result is null, $"El rol {rol} no puede consultar reservas.");
    }

    foreach (var accion in new[]
    {
        nameof(ReservasController.Crear),
        nameof(ReservasController.Editar),
        nameof(ReservasController.CambiarEstado),
        nameof(ReservasController.Cancelar),
        nameof(ReservasController.Atender)
    })
    {
        var metodos = typeof(ReservasController).GetMethods()
            .Where(metodo => metodo.Name == accion
                && Attribute.IsDefined(metodo, typeof(RequireRoleAttribute), inherit: false));
        Verificar(metodos.Any(), $"La acción {accion} no tiene autorización propia.");
        foreach (var metodo in metodos)
        {
            var atributo = (RequireRoleAttribute?)Attribute.GetCustomAttribute(
                metodo,
                typeof(RequireRoleAttribute),
                inherit: false);
            foreach (var rol in new[] { "ADMINISTRADOR", "CAJERO", "COCINA" })
            {
                var controlador = CrearReservasController(
                    CrearClienteReservas((_, _) => throw new InvalidOperationException()),
                    rol);
                var contexto = CrearFiltroContexto(
                    controlador,
                    new TestSession(("Token", "jwt"), ("Rol", rol)));
                atributo!.OnActionExecuting(contexto);
                Verificar(
                    (accion == nameof(ReservasController.Atender)
                        ? rol == "ADMINISTRADOR"
                        : rol is "ADMINISTRADOR" or "CAJERO")
                        ? contexto.Result is null
                        : contexto.Result is StatusCodeResult { StatusCode: StatusCodes.Status403Forbidden },
                    $"El rol {rol} tiene permisos incorrectos en {accion}.");
            }
        }
    }

    foreach (var metodo in typeof(ReservasController).GetMethods()
        .Where(metodo => metodo.GetParameters().Any(parametro => parametro.ParameterType == typeof(ReservaFormularioViewModel))))
    {
        Verificar(Attribute.IsDefined(metodo, typeof(ValidateAntiForgeryTokenAttribute), inherit: false),
            $"La acción {metodo.Name} no exige antiforgery.");
    }
    return Task.CompletedTask;
}

static async Task CocinaNoRecibeTelefonoReserva()
{
    var cliente = CrearClienteReservas((request, _) =>
        Task.FromResult(JsonResponse(
            HttpStatusCode.OK,
            request.RequestUri!.AbsolutePath == "/api/Reservas/42"
                ? JsonReserva()
                : $"[{JsonReserva()}]")));

    var controller = CrearReservasController(cliente, "COCINA");
    var resultadoLista = await controller.Lista(null, CancellationToken.None);
    var modeloLista = ((PartialViewResult)resultadoLista).Model as ReservasListaViewModel;
    var reservaLista = modeloLista?.Reservas.Single();
    var resultadoDetalle = await controller.Detalle(42, CancellationToken.None);
    var modeloDetalle = (ReservaDetalleViewModel)((ViewResult)resultadoDetalle).Model!;
    var reservaDetalle = modeloDetalle.Reserva;

    Verificar(!modeloLista!.MostrarDatosCliente
        && reservaLista?.NombreCliente is null
        && reservaLista?.Telefono is null
        && reservaLista?.Observaciones is null
        && !modeloDetalle.MostrarDatosCliente
        && reservaDetalle?.NombreCliente is null
        && reservaDetalle?.Telefono is null
        && reservaDetalle?.Observaciones is null,
        "El modelo entregado a COCINA contiene datos personales del cliente.");

    var salidaSerializada = JsonSerializer.Serialize(new { modeloLista, modeloDetalle });
    Verificar(!salidaSerializada.Contains("Ana Pérez", StringComparison.Ordinal)
        && !salidaSerializada.Contains("5551234", StringComparison.Ordinal)
        && !salidaSerializada.Contains("Silla infantil", StringComparison.Ordinal),
        "Los datos personales de la reserva aparecen en el modelo entregado a Cocina.");
}

static Task CocinaNoPuedeModificarReservas()
{
    var llamadasApi = 0;
    var cliente = CrearClienteReservas((_, _) =>
    {
        llamadasApi++;
        throw new InvalidOperationException("COCINA no debe llegar a la API al modificar reservas.");
    });
    foreach (var accion in new[]
    {
        nameof(ReservasController.Crear),
        nameof(ReservasController.Editar),
        nameof(ReservasController.CambiarEstado),
        nameof(ReservasController.Cancelar),
        nameof(ReservasController.Atender)
    })
    {
        var metodos = typeof(ReservasController).GetMethods()
            .Where(metodo => metodo.Name == accion
                && Attribute.IsDefined(metodo, typeof(RequireRoleAttribute), inherit: false));
        foreach (var metodo in metodos)
        {
            var atributo = (RequireRoleAttribute?)Attribute.GetCustomAttribute(
                metodo,
                typeof(RequireRoleAttribute),
                inherit: false);
            var controlador = CrearReservasController(cliente, "COCINA");
            var contexto = CrearFiltroContexto(
                controlador,
                new TestSession(("Token", "jwt"), ("Rol", "COCINA")));
            atributo!.OnActionExecuting(contexto);
            Verificar(contexto.Result is StatusCodeResult { StatusCode: StatusCodes.Status403Forbidden },
                $"COCINA pudo continuar a la acción {accion}.");
        }
    }

    Verificar(llamadasApi == 0, "COCINA provocó una llamada de modificación a Reservas.");
    return Task.CompletedTask;
}

static async Task ReservasConservaSesionAnteErrores()
{
    foreach (var estado in new[] { HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden })
    {
        const string mensaje = "Reservas rechazó la operación.";
        var cliente = CrearClienteReservas((request, _) => Task.FromResult(
            request.RequestUri!.AbsolutePath == "/api/Mesas"
                ? JsonResponse(HttpStatusCode.OK, JsonMesas())
                : JsonResponse(estado, $$"""{"estado":{{(int)estado}},"mensaje":"{{mensaje}}","fecha":"2026-11-18"}""")));
        var sesion = new TestSession(("Token", "jwt"), ("Rol", "ADMINISTRADOR"));
        var controlador = CrearReservasControllerConSesion(cliente, sesion);
        var resultado = await controlador.Crear(ReservaFormularioValido(), CancellationToken.None);

        Verificar(resultado is ViewResult
            && controlador.ModelState.Values.SelectMany(valor => valor.Errors)
                .Any(error => error.ErrorMessage == mensaje),
            $"No se mostró el error {((int)estado)} de Reservas.");
        Verificar(sesion.TryGetValue("Token", out _) && sesion.TryGetValue("Rol", out _),
            $"El error {((int)estado)} de Reservas borró la sesión Web.");
    }
}

static async Task ReservasClienteRespetaContrato()
{
    const string clave = "clave-prueba-reservas-0123456789-ABC";
    const string mesaJson = """
        {"id":12,"numero":8,"capacidad":4,"activa":true,"fechaCreacion":"2026-01-02T03:04:05"}
        """;
    const string reservaJson = """
        {"id":20,"nombreCliente":"Ana","telefono":null,"fechaReserva":"2026-03-04",
         "horaReserva":"19:30:00","cantidadPersonas":3,"mesaId":12,"numeroMesa":null,
         "estado":"PENDIENTE","observaciones":"Ventana","fechaCreacion":"2026-01-02T03:04:05"}
        """;
    var solicitudes = new List<(HttpMethod Metodo, string Ruta, string? Cuerpo, string? Clave, string? Autorizacion)>();
    var cliente = CrearClienteReservas(async (request, cancellationToken) =>
    {
        var cuerpo = request.Content is null
            ? null
            : await request.Content.ReadAsStringAsync(cancellationToken);
        var claveRecibida = request.Headers.TryGetValues("X-Reservas-Service-Key", out var valoresClave)
            ? valoresClave.Single()
            : null;
        var autorizacion = request.Headers.Authorization?.ToString();
        solicitudes.Add((request.Method, request.RequestUri!.AbsolutePath, cuerpo, claveRecibida, autorizacion));

        var json = request.RequestUri.AbsolutePath switch
        {
            "/api/Mesas" when request.Method == HttpMethod.Get => "[]",
            "/api/Reservas" when request.Method == HttpMethod.Get => "[]",
            "/api/Reservas/fecha/2026-03-04" => $"[{reservaJson}]",
            "/api/Mesas/12" or "/api/Mesas" => mesaJson,
            "/api/Reservas/20/estado" or "/api/Reservas/20" or "/api/Reservas" => reservaJson,
            _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
        };
        return JsonResponse(
            request.Method == HttpMethod.Post ? HttpStatusCode.Created : HttpStatusCode.OK,
            json);
    });

    var fecha = new DateOnly(2026, 3, 4);
    var mesaCreada = await cliente.CrearMesaAsync(new MesaCreate { Numero = 8, Capacidad = 4 });
    var mesaConsultada = await cliente.ObtenerMesaAsync(12);
    var mesas = await cliente.ObtenerMesasAsync();
    var mesaActualizada = await cliente.ActualizarMesaAsync(
        12,
        new MesaUpdate { Numero = 8, Capacidad = 5, Activa = false });
    var reservaCreada = await cliente.CrearReservaAsync(new ReservaCreate
    {
        NombreCliente = "Ana",
        Telefono = "5551234",
        FechaReserva = fecha,
        HoraReserva = new TimeOnly(19, 30),
        CantidadPersonas = 3,
        MesaId = 12,
        Observaciones = "Ventana"
    });
    var reservaConsultada = await cliente.ObtenerReservaAsync(20);
    var reservas = await cliente.ObtenerReservasAsync();
    var reservasFecha = await cliente.ObtenerReservasPorFechaAsync(fecha);
    var reservaActualizada = await cliente.ActualizarReservaAsync(20, new ReservaUpdate
    {
        NombreCliente = "Ana",
        Telefono = "5551234",
        FechaReserva = fecha,
        HoraReserva = new TimeOnly(19, 30),
        CantidadPersonas = 3,
        MesaId = 12,
        Observaciones = "Ventana"
    });
    var estadoActualizado = await cliente.CambiarEstadoReservaAsync(
        20,
        new ReservaEstado { Estado = "CONFIRMADA" });

    Verificar(
        new[]
        {
            mesaCreada.IsSuccess, mesaConsultada.IsSuccess, mesas.IsSuccess, mesaActualizada.IsSuccess,
            reservaCreada.IsSuccess, reservaConsultada.IsSuccess, reservas.IsSuccess,
            reservasFecha.IsSuccess, reservaActualizada.IsSuccess, estadoActualizado.IsSuccess
        }.All(exito => exito),
        "Una operación tipada de Reservas no se deserializó correctamente.");
    Verificar(mesaConsultada.Value?.FechaCreacion
        == new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Unspecified),
        "No se deserializó la fecha de creación de la mesa.");
    Verificar(reservaConsultada.Value?.FechaReserva == fecha
        && reservaConsultada.Value.HoraReserva == new TimeOnly(19, 30)
        && reservaConsultada.Value.Telefono is null
        && reservaConsultada.Value.NumeroMesa is null,
        "No se deserializaron fechas u opcionales de la reserva según el contrato.");
    Verificar(reservasFecha.Value?.Single().FechaReserva == fecha,
        "La búsqueda por fecha no devolvió la reserva esperada.");

    var rutasEsperadas = new[]
    {
        (HttpMethod.Post, "/api/Mesas"),
        (HttpMethod.Get, "/api/Mesas/12"),
        (HttpMethod.Get, "/api/Mesas"),
        (HttpMethod.Put, "/api/Mesas/12"),
        (HttpMethod.Post, "/api/Reservas"),
        (HttpMethod.Get, "/api/Reservas/20"),
        (HttpMethod.Get, "/api/Reservas"),
        (HttpMethod.Get, "/api/Reservas/fecha/2026-03-04"),
        (HttpMethod.Put, "/api/Reservas/20"),
        (HttpMethod.Patch, "/api/Reservas/20/estado")
    };
    Verificar(solicitudes.Count == rutasEsperadas.Length,
        "Se envió una cantidad inesperada de solicitudes a Reservas.");
    for (var indice = 0; indice < rutasEsperadas.Length; indice++)
    {
        Verificar(solicitudes[indice].Metodo == rutasEsperadas[indice].Item1
            && solicitudes[indice].Ruta == rutasEsperadas[indice].Item2,
            $"Método o ruta incorrecta en la solicitud {indice + 1}.");
        Verificar(solicitudes[indice].Clave == clave,
            "Faltó la clave de servicio en una solicitud a Reservas.");
        Verificar(solicitudes[indice].Autorizacion is null,
            "Se envió un encabezado Authorization a Reservas.");
    }

    using var mesaCreateJson = JsonDocument.Parse(solicitudes[0].Cuerpo!);
    Verificar(mesaCreateJson.RootElement.GetProperty("numero").GetInt32() == 8
        && mesaCreateJson.RootElement.GetProperty("capacidad").GetInt32() == 4,
        "MesaCreate no se serializó con los nombres y valores del contrato.");
    using var mesaUpdateJson = JsonDocument.Parse(solicitudes[3].Cuerpo!);
    Verificar(!mesaUpdateJson.RootElement.GetProperty("activa").GetBoolean(),
        "MesaUpdate no serializó el campo activa.");
    using var reservaCreateJson = JsonDocument.Parse(solicitudes[4].Cuerpo!);
    Verificar(reservaCreateJson.RootElement.GetProperty("fechaReserva").GetString() == "2026-03-04"
        && reservaCreateJson.RootElement.GetProperty("mesaId").GetInt32() == 12,
        "ReservaCreate no serializó correctamente la fecha o mesa.");
    Verificar(reservaCreateJson.RootElement.GetProperty("horaReserva").GetString()!
        .StartsWith("19:30:00", StringComparison.Ordinal),
        "ReservaCreate no serializó TimeOnly en formato de hora ISO.");
    using var reservaUpdateJson = JsonDocument.Parse(solicitudes[8].Cuerpo!);
    Verificar(reservaUpdateJson.RootElement.GetProperty("cantidadPersonas").GetInt32() == 3
        && reservaUpdateJson.RootElement.GetProperty("observaciones").GetString() == "Ventana",
        "ReservaUpdate no se serializó con los campos del contrato.");
    using var estadoJson = JsonDocument.Parse(solicitudes[9].Cuerpo!);
    Verificar(estadoJson.RootElement.GetProperty("estado").GetString() == "CONFIRMADA",
        "ReservaEstado no se serializó correctamente.");
    Verificar(!solicitudes.Any(solicitud => solicitud.Metodo == HttpMethod.Delete),
        "Se detectó una ruta DELETE no incluida en el contrato.");
    Verificar(!string.Join(" ", mesaCreada.Mensaje, reservaCreada.Mensaje).Contains(clave, StringComparison.Ordinal),
        "La clave de servicio se expuso en un resultado.");
}

static async Task ReservasClienteManejaErroresHttp()
{
    var estados = new[]
    {
        HttpStatusCode.BadRequest,
        HttpStatusCode.Unauthorized,
        HttpStatusCode.Forbidden,
        HttpStatusCode.NotFound,
        HttpStatusCode.Conflict,
        HttpStatusCode.InternalServerError
    };

    foreach (var estado in estados)
    {
        const string mensaje = "Error controlado de prueba.";
        var cliente = CrearClienteReservas((_, _) => Task.FromResult(JsonResponse(
            estado,
            $$"""{"estado":{{(int)estado}},"mensaje":"{{mensaje}}","fecha":"2026-03-04"}""")));
        var resultado = await cliente.ObtenerMesaAsync(12);

        Verificar(resultado.StatusCode == estado && resultado.Mensaje == mensaje,
            $"No se preservó el estado o mensaje HTTP {((int)estado)}.");
    }

    var validacion = CrearClienteReservas((_, _) => Task.FromResult(JsonResponse(
        HttpStatusCode.BadRequest,
        """{"type":"about:blank","title":"One or more validation errors occurred.","status":400,"errors":{"NombreCliente":["El nombre no puede superar 120 caracteres."]}}""")));
    var errorValidacion = await validacion.CrearReservaAsync(new ReservaCreate
    {
        NombreCliente = new string('A', 121),
        Telefono = null,
        FechaReserva = new DateOnly(2026, 3, 4),
        HoraReserva = new TimeOnly(19, 30),
        CantidadPersonas = 2,
        MesaId = 12
    });
    Verificar(errorValidacion.StatusCode == HttpStatusCode.BadRequest
        && errorValidacion.Mensaje == "NombreCliente: El nombre no puede superar 120 caracteres.",
        "No se extrajo el mensaje de errors en ValidationProblemDetails.");

    var limite = CrearClienteReservas((_, _) => Task.FromResult(JsonResponse(
        HttpStatusCode.TooManyRequests,
        "{}")));
    var errorLimite = await limite.ObtenerMesaAsync(12);
    Verificar(errorLimite.StatusCode == HttpStatusCode.TooManyRequests
        && errorLimite.Mensaje?.Contains("demasiadas solicitudes", StringComparison.OrdinalIgnoreCase) == true,
        "No se presentó un mensaje específico para HTTP 429.");

    var jsonInvalido = CrearClienteReservas((_, _) =>
        Task.FromResult(JsonResponse(HttpStatusCode.OK, """{"id":""")));
    var respuestaInvalida = await jsonInvalido.ObtenerMesaAsync(12);
    Verificar(respuestaInvalida.Failure == ReservasApiFailure.InvalidJson
        && respuestaInvalida.StatusCode == HttpStatusCode.OK,
        "No se manejó el JSON inválido como error controlado.");

    var errorJsonInvalido = CrearClienteReservas((_, _) =>
        Task.FromResult(JsonResponse(HttpStatusCode.Conflict, "no-json")));
    var conflicto = await errorJsonInvalido.ObtenerMesaAsync(12);
    Verificar(conflicto.StatusCode == HttpStatusCode.Conflict
        && conflicto.Failure == ReservasApiFailure.InvalidJson
        && !string.IsNullOrWhiteSpace(conflicto.Mensaje),
        "No se preservó el conflicto cuando el cuerpo de error no era JSON válido.");
}

static async Task ReservasClienteExigeConfiguracion()
{
    var solicitudes = 0;
    var opcionesSinConfigurar = ReservasApiOptions.Load(new ConfigurationBuilder().Build(), true);
    var clienteSinConfigurar = CrearClienteReservas((_, _) =>
    {
        solicitudes++;
        throw new InvalidOperationException("No se debía enviar una solicitud.");
    }, opcionesSinConfigurar);
    var resultado = await clienteSinConfigurar.ObtenerMesasAsync();

    Verificar(!opcionesSinConfigurar.IsConfigured
        && resultado.Failure == ReservasApiFailure.Configuration
        && solicitudes == 0,
        "Se envió una solicitud o no se informó la configuración faltante.");

    const string clave = "clave-prueba-reservas-0123456789-ABC";
    Verificar(CrearOpcionesReservas("http://localhost:5000", clave, true).IsConfigured,
        "Se rechazó HTTP en localhost durante el desarrollo.");
    Verificar(!CrearOpcionesReservas("http://reservas.example.test", clave, true).IsConfigured,
        "Se permitió HTTP hacia un servidor remoto durante el desarrollo.");

    var errorProduccion = false;
    try
    {
        _ = ReservasApiOptions.Load(new ConfigurationBuilder().Build(), false);
    }
    catch (InvalidOperationException)
    {
        errorProduccion = true;
    }

    Verificar(errorProduccion, "La aplicación no rechazó la configuración ausente fuera de desarrollo.");
    var errorHttpProduccion = false;
    try
    {
        _ = CrearOpcionesReservas("http://localhost:5000", clave, false);
    }
    catch (InvalidOperationException)
    {
        errorHttpProduccion = true;
    }

    Verificar(errorHttpProduccion, "Se permitió HTTP en producción.");
    Verificar(!resultado.Mensaje!.Contains(clave, StringComparison.Ordinal),
        "La clave apareció en el error de configuración.");
}

static async Task ReservasClienteManejaErroresDeTransporte()
{
    var errorConexion = CrearClienteReservas((_, _) =>
        Task.FromException<HttpResponseMessage>(new HttpRequestException("detalle interno")));
    var resultadoConexion = await errorConexion.ObtenerMesasAsync();
    Verificar(resultadoConexion.Failure == ReservasApiFailure.Connection
        && !resultadoConexion.Mensaje!.Contains("detalle interno", StringComparison.Ordinal),
        "El error de conexión no se controló o expuso detalles internos.");

    var errorLectura = CrearClienteReservas((_, _) =>
        Task.FromException<HttpResponseMessage>(new IOException("detalle interno")));
    var resultadoLectura = await errorLectura.ObtenerMesasAsync();
    Verificar(resultadoLectura.Failure == ReservasApiFailure.Connection,
        "No se controló el error de lectura de la conexión.");

    var timeout = CrearClienteReservas((_, _) =>
        Task.FromException<HttpResponseMessage>(new TaskCanceledException("detalle interno")));
    var resultadoTimeout = await timeout.ObtenerMesasAsync();
    Verificar(resultadoTimeout.Failure == ReservasApiFailure.Timeout
        && !resultadoTimeout.Mensaje!.Contains("detalle interno", StringComparison.Ordinal),
        "El timeout no se controló o expuso detalles internos.");
}

static async Task CobroConsultaPedidoYUsaPagoDto()
{
    var solicitudes = new List<(HttpMethod Metodo, string Ruta, string? Cuerpo)>();
    var cliente = CrearCliente((request, cancellationToken) =>
    {
        var cuerpo = request.Content is null
            ? null
            : request.Content.ReadAsStringAsync(cancellationToken).GetAwaiter().GetResult();
        solicitudes.Add((request.Method, request.RequestUri!.AbsolutePath, cuerpo));

        return Task.FromResult(request.RequestUri.AbsolutePath switch
        {
            "/api/pedidos/1" => JsonResponse(HttpStatusCode.OK,
                """{"id":1,"codigoCorto":"ABC123","clienteOMesa":"Mesa 4","estado":"PENDIENTE_PAGO","total":45.00,"detalles":[]}"""),
            "/api/pagos/pedido/1" => new HttpResponseMessage(HttpStatusCode.NotFound),
            "/api/pagos/cobrar" => JsonResponse(
                HttpStatusCode.Created,
                """{"id":7,"pedidoId":1,"montoTotal":45.00,"metodoPago":"EFECTIVO","montoRecibido":50.00,"cambio":5.00,"estado":"COMPLETADO"}"""),
            _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
        });
    });
    var controller = CrearCajaController(cliente);

    var resultado = await controller.Cobrar("1", "EFECTIVO", 50m, CancellationToken.None);

    Verificar(resultado is PartialViewResult { ViewName: "_Comprobante" }, "No se devolvió el comprobante.");
    var modelo = (ComprobanteCajaViewModel)((PartialViewResult)resultado).Model!;
    Verificar(modelo.Total == 45m && modelo.Cambio == 5m && modelo.MontoRecibido == 50m,
        "El comprobante no usa los importes de PagoDTO.");
    Verificar(solicitudes.Select(solicitud => solicitud.Ruta).SequenceEqual(
            ["/api/pedidos/1", "/api/pagos/pedido/1", "/api/pagos/cobrar"]),
        "No se consultó pedido/pago antes del cobro.");

    var cuerpoCobro = solicitudes.Last().Cuerpo!;
    using var documento = JsonDocument.Parse(cuerpoCobro);
    var propiedades = documento.RootElement.EnumerateObject().Select(propiedad => propiedad.Name).ToHashSet();
    Verificar(propiedades.SetEquals(["pedidoId", "metodoPago", "montoRecibido"]),
        "El cobro envió campos adicionales o incompletos.");
    Verificar(documento.RootElement.GetProperty("pedidoId").ValueKind == JsonValueKind.Number
        && documento.RootElement.GetProperty("pedidoId").GetInt64() == 1,
        "El ID del pedido no se envió como Long según el contrato de la API.");
    Verificar(!cuerpoCobro.Contains("totalPedido", StringComparison.OrdinalIgnoreCase),
        "El cobro envió un total proporcionado por el navegador.");
}

static async Task CajaBuscaPedidosPorCodigo()
{
    foreach (var codigo in new[] { "ABC123", "ABC1234567" })
    {
        var solicitudes = new List<(string Ruta, string? Autorizacion)>();
        var cliente = CrearCliente((request, _) =>
        {
            solicitudes.Add((
                request.RequestUri!.AbsolutePath,
                request.Headers.Authorization?.ToString()));
            if (request.RequestUri.AbsolutePath == "/api/pedidos")
            {
                return Task.FromResult(JsonResponse(HttpStatusCode.OK, $$"""
                    [{"id":42,"codigoCorto":"{{codigo}}","clienteOMesa":"Mesa 4","estado":"PENDIENTE_PAGO","total":45,"detalles":[]}]
                    """));
            }

            if (request.RequestUri.AbsolutePath == "/api/pagos/pedido/42")
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
            }

            throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}");
        });

        var resultado = await CrearCajaController(cliente).Pedido(codigo, CancellationToken.None);
        var modelo = (PedidoCajaViewModel)((PartialViewResult)resultado).Model!;

        Verificar(modelo.Id == "42" && modelo.CodigoCorto == codigo,
            $"No se localizó el pedido con código {codigo}.");
        Verificar(modelo.PuedeCobrar,
            $"No se habilitó el cobro cuando el listado confirmó que no existe un pago para {codigo}.");
        Verificar(solicitudes.Select(solicitud => solicitud.Ruta).SequenceEqual([
                "/api/pedidos",
                "/api/pagos/pedido/42"
            ])
            && solicitudes.All(solicitud => solicitud.Autorizacion == "Bearer jwt"),
            $"La búsqueda {codigo} no usó el listado y el pago con JWT.");
    }
}

static async Task CajaConsultaPublicaDevuelveIdNulo()
{
    var cliente = CrearCliente((request, _) =>
    {
        Verificar(request.RequestUri!.AbsolutePath == "/api/pedidos/codigo/ABC123",
            "La consulta pública no usó la ruta por código esperada.");
        return Task.FromResult(JsonResponse(HttpStatusCode.OK,
            """{"id":null,"codigoCorto":"ABC123","clienteOMesa":null,"estado":"PENDIENTE_PAGO","total":45,"detalles":[]}"""));
    });

    using var respuesta = await cliente.ObtenerPedidoPorCodigoAsync(
        "ABC123",
        "jwt",
        CancellationToken.None);
    using var documento = JsonDocument.Parse(
        await respuesta.Content.ReadAsStringAsync());

    Verificar(documento.RootElement.GetProperty("id").ValueKind == JsonValueKind.Null,
        "El fixture de la consulta pública debe respetar que el ID se omite.");
}

static async Task CajaCodigoNoEncontrado()
{
    var rutas = new List<string>();
    var cliente = CrearCliente((request, _) =>
    {
        rutas.Add(request.RequestUri!.AbsolutePath);
        return Task.FromResult(JsonResponse(HttpStatusCode.OK,
            """[{"id":42,"codigoCorto":"OTR123","clienteOMesa":"Mesa 4","estado":"PENDIENTE_PAGO","total":45,"detalles":[]}]"""));
    });

    var resultado = await CrearCajaController(cliente).Pedido(
        "ABC123",
        CancellationToken.None);
    var modelo = (PedidoCajaViewModel)((PartialViewResult)resultado).Model!;

    Verificar(modelo.Id == string.Empty
        && modelo.Mensaje?.Contains("No se encontró", StringComparison.Ordinal) == true
        && rutas.SequenceEqual(["/api/pedidos"]),
        "Un pedido inexistente no se informó correctamente o se consultó un pago.");
}

static async Task CajaPedidoSinIdNumerico()
{
    var rutas = new List<string>();
    var cliente = CrearCliente((request, _) =>
    {
        rutas.Add(request.RequestUri!.AbsolutePath);
        return Task.FromResult(JsonResponse(HttpStatusCode.OK,
            """[{"id":null,"codigoCorto":"ABC123","clienteOMesa":null,"estado":"PENDIENTE_PAGO","total":45,"detalles":[]}]"""));
    });

    var resultado = await CrearCajaController(cliente).Pedido(
        "ABC123",
        CancellationToken.None);
    var modelo = (PedidoCajaViewModel)((PartialViewResult)resultado).Model!;

    Verificar(modelo.Id == string.Empty
        && modelo.Mensaje?.Contains("identificador interno", StringComparison.OrdinalIgnoreCase) == true
        && rutas.SequenceEqual(["/api/pedidos"]),
        "Se permitió continuar sin un ID interno válido.");
}

static async Task CajaVistaBloqueaCobroSiConsultaPagoFalla()
{
    var rutas = new List<string>();
    var cliente = CrearCliente((request, _) =>
    {
        var ruta = request.RequestUri!.AbsolutePath;
        rutas.Add(ruta);
        if (ruta == "/api/pedidos")
        {
            return Task.FromResult(JsonResponse(HttpStatusCode.OK,
                """[{"id":42,"codigoCorto":"ABC123","clienteOMesa":"Mesa 4","estado":"PENDIENTE_PAGO","total":45,"detalles":[]}]"""));
        }

        throw new HttpRequestException("conexión perdida");
    });

    var resultado = await CrearCajaController(cliente).Pedido(
        "ABC123",
        CancellationToken.None);
    var modelo = (PedidoCajaViewModel)((PartialViewResult)resultado).Model!;

    Verificar(!modelo.PuedeCobrar
        && !string.IsNullOrWhiteSpace(modelo.MensajePago)
        && rutas.SequenceEqual(["/api/pedidos", "/api/pagos/pedido/42"]),
        "La vista ofreció otro cobro aunque la consulta del pago falló.");
}

static async Task CajaInformaFalloAlConsultarPedidos()
{
    var cliente = CrearCliente((_, _) =>
        Task.FromException<HttpResponseMessage>(
            new HttpRequestException("conexión perdida")));

    var resultado = await CrearCajaController(cliente).Pedido(
        "ABC123",
        CancellationToken.None);
    var modelo = (PedidoCajaViewModel)((PartialViewResult)resultado).Model!;

    Verificar(modelo.Id == string.Empty
        && modelo.Mensaje?.Contains("conectar", StringComparison.OrdinalIgnoreCase) == true,
        "No se informó el fallo de conexión al consultar los pedidos.");
}

static async Task CobroRechazaIdInvalido()
{
    var llamadasApi = 0;
    var cliente = CrearCliente((_, _) =>
    {
        llamadasApi++;
        throw new InvalidOperationException("Un ID inválido no debe llegar a la API.");
    });

    var resultado = await CrearCajaController(cliente).Cobrar(
        "no-es-numerico",
        "TARJETA",
        null,
        CancellationToken.None);

    Verificar(resultado is BadRequestObjectResult && llamadasApi == 0,
        "Se intentó cobrar con un identificador que no es un Long positivo.");
}

static async Task CobroRechazaPagoDuplicado()
{
    var cobros = 0;
    var cliente = CrearCliente((request, _) =>
    {
        if (request.RequestUri!.AbsolutePath == "/api/pedidos/1")
        {
            return Task.FromResult(JsonResponse(HttpStatusCode.OK,
                """{"id":1,"estado":"PENDIENTE_PAGO","total":25,"detalles":[]}"""));
        }

        if (request.RequestUri.AbsolutePath == "/api/pagos/pedido/1")
        {
            return Task.FromResult(JsonResponse(HttpStatusCode.OK,
                """{"id":1,"pedidoId":1,"estado":"COMPLETADO","montoTotal":25,"metodoPago":"TARJETA","cambio":0}"""));
        }

        if (request.RequestUri.AbsolutePath == "/api/pagos/cobrar")
        {
            cobros++;
        }

        throw new InvalidOperationException("No se esperaba otra solicitud a la API.");
    });

    var resultado = await CrearCajaController(cliente).Cobrar("1", "TARJETA", null, CancellationToken.None);

    Verificar(resultado is ConflictObjectResult && cobros == 0,
        "Se permitió volver a cobrar un pedido que ya tiene pago.");
}

static async Task CobroConsultaPagoAntesDeRechazarPedidoPagado()
{
    var rutas = new List<string>();
    var cobros = 0;
    var cliente = CrearCliente((request, _) =>
    {
        var ruta = request.RequestUri!.AbsolutePath;
        rutas.Add(ruta);
        if (ruta == "/api/pagos/cobrar")
        {
            cobros++;
            return Task.FromResult(JsonResponse(HttpStatusCode.OK, "{}"));
        }

        return Task.FromResult(ruta switch
        {
            "/api/pedidos/1" => JsonResponse(HttpStatusCode.OK,
                """{"id":1,"estado":"RECIBIDO","total":25,"detalles":[]}"""),
            "/api/pagos/pedido/1" => JsonResponse(HttpStatusCode.OK,
                """{"id":1,"pedidoId":1,"estado":"COMPLETADO","montoTotal":25,"metodoPago":"TARJETA","cambio":0}"""),
            _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
        });
    });

    var resultado = await CrearCajaController(cliente).Cobrar("1", "TARJETA", null, CancellationToken.None);

    Verificar(resultado is ConflictObjectResult && cobros == 0,
        "Se permitió un segundo cobro después de encontrar el pago existente.");
    Verificar(rutas.SequenceEqual(["/api/pedidos/1", "/api/pagos/pedido/1"]),
        "No se consultó el pago existente antes de rechazar el pedido ya pagado.");
}

static async Task CobroBloqueaSiConsultaPagoFalla()
{
    foreach (var tipoFallo in new[] { "servidor", "desconexion", "json" })
    {
        var rutas = new List<string>();
        var cobros = 0;
        var cliente = CrearCliente((request, _) =>
        {
            var ruta = request.RequestUri!.AbsolutePath;
            rutas.Add(ruta);
            if (ruta == "/api/pedidos/1")
            {
                return Task.FromResult(JsonResponse(HttpStatusCode.OK,
                    """{"id":1,"estado":"PENDIENTE_PAGO","total":25,"detalles":[]}"""));
            }

            if (ruta == "/api/pagos/pedido/1")
            {
                return tipoFallo switch
                {
                    "servidor" => Task.FromResult(JsonResponse(
                        HttpStatusCode.InternalServerError,
                        """{"mensaje":"No se pudo consultar el pago."}""")),
                    "desconexion" => Task.FromException<HttpResponseMessage>(
                        new HttpRequestException("conexión perdida")),
                    _ => Task.FromResult(JsonResponse(HttpStatusCode.OK, """{"id":"""))
                };
            }

            if (ruta == "/api/pagos/cobrar")
            {
                cobros++;
            }

            throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}");
        });

        var resultado = await CrearCajaController(cliente).Cobrar(
            "1",
            "TARJETA",
            null,
            CancellationToken.None);

        Verificar(resultado is ObjectResult { StatusCode: 502 }
            && cobros == 0
            && rutas.SequenceEqual(["/api/pedidos/1", "/api/pagos/pedido/1"]),
            $"Se permitió otro cobro cuando la consulta del pago falló ({tipoFallo}).");
    }
}

static async Task CobroMuestraDuplicadoDeApi()
{
    var cliente = CrearCliente((request, _) =>
        Task.FromResult(request.RequestUri!.AbsolutePath switch
        {
            "/api/pedidos/1" => JsonResponse(HttpStatusCode.OK,
                """{"id":1,"estado":"PENDIENTE_PAGO","total":25,"detalles":[]}"""),
            "/api/pagos/pedido/1" => new HttpResponseMessage(HttpStatusCode.NotFound),
            "/api/pagos/cobrar" => JsonResponse(HttpStatusCode.Conflict,
                """{"estado":409,"mensaje":"El pedido ya tiene un pago registrado.","fecha":"2026-11-18"}"""),
            _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
        }));

    var resultado = await CrearCajaController(cliente).Cobrar("1", "TARJETA", null, CancellationToken.None);

    Verificar(resultado is ObjectResult { StatusCode: 409 },
        "No se conservó el estado de conflicto que devolvió la API.");
    var valor = ((ObjectResult)resultado).Value!;
    Verificar(valor.GetType().GetProperty("mensaje")?.GetValue(valor) is string mensaje
        && mensaje.Contains("pago registrado", StringComparison.OrdinalIgnoreCase),
        "No se mostró el mensaje de duplicado de la API.");
}

static async Task CobroValidaMontoContraTotalReal()
{
    var cliente = CrearCliente((request, _) =>
    {
        Verificar(request.RequestUri!.AbsolutePath == "/api/pedidos/1",
            "La validación de efectivo debe consultar primero el pedido.");
        return Task.FromResult(JsonResponse(HttpStatusCode.OK,
            """{"id":1,"estado":"PENDIENTE_PAGO","total":80,"detalles":[]}"""));
    });

    var resultado = await CrearCajaController(cliente).Cobrar("1", "EFECTIVO", 50m, CancellationToken.None);

    Verificar(resultado is BadRequestObjectResult, "Se aceptó un monto menor al total real.");
}

static async Task ReembolsoRechazaMotivoLargo()
{
    var llamadasApi = 0;
    var cliente = CrearCliente((_, _) =>
    {
        llamadasApi++;
        throw new InvalidOperationException("Un motivo demasiado largo no debe llegar a la API.");
    });

    var resultado = await CrearCajaController(cliente)
        .Reembolsar("pago-1", new string('x', 256), CancellationToken.None);

    Verificar(resultado is BadRequestObjectResult && llamadasApi == 0,
        "Se aceptó un motivo superior a 255 caracteres o se envió a la API.");
}

static Task ReembolsoPorProductoFaltanteProtegeRoles()
{
    var permisosCocina = (RequireRoleAttribute?)Attribute.GetCustomAttribute(
        typeof(CocinaController),
        typeof(RequireRoleAttribute));
    var permisosCaja = (RequireRoleAttribute?)Attribute.GetCustomAttribute(
        typeof(CajaController),
        typeof(RequireRoleAttribute));
    var permisosAdmin = (RequireRoleAttribute?)Attribute.GetCustomAttribute(
        typeof(AdminController),
        typeof(RequireRoleAttribute));
    Verificar(permisosCocina is not null && permisosCaja is not null && permisosAdmin is not null,
        "Falta la protección por rol de uno de los controladores HU-13.");

    foreach (var (atributo, rolesPermitidos, rolesProhibidos) in new[]
             {
                 (permisosCocina!, new[] { "COCINA", "ADMINISTRADOR" }, new[] { "CAJERO" }),
                 (permisosCaja!, new[] { "CAJERO", "ADMINISTRADOR" }, new[] { "COCINA" }),
                 (permisosAdmin!, new[] { "ADMINISTRADOR" }, new[] { "CAJERO", "COCINA" })
             })
    {
        foreach (var rol in rolesPermitidos)
        {
            var contexto = CrearFiltroContexto(
                new CocinaController(CrearCliente((_, _) => throw new InvalidOperationException())),
                new TestSession(("Token", "jwt"), ("Rol", rol)));
            atributo.OnActionExecuting(contexto);
            Verificar(contexto.Result is null, $"El rol {rol} no recibió el permiso esperado.");
        }

        foreach (var rol in rolesProhibidos)
        {
            var contexto = CrearFiltroContexto(
                new CocinaController(CrearCliente((_, _) => throw new InvalidOperationException())),
                new TestSession(("Token", "jwt"), ("Rol", rol)));
            atributo.OnActionExecuting(contexto);
            Verificar(contexto.Result is StatusCodeResult { StatusCode: StatusCodes.Status403Forbidden },
                $"El rol {rol} no fue rechazado.");
        }
    }

    foreach (var (tipo, accion) in new[]
             {
                 (typeof(CocinaController), nameof(CocinaController.SolicitarReembolso)),
                 (typeof(CajaController), nameof(CajaController.Reembolsar))
             })
    {
        var metodo = tipo.GetMethod(accion)!;
        Verificar(Attribute.IsDefined(metodo, typeof(HttpPostAttribute), inherit: false)
            && Attribute.IsDefined(metodo, typeof(ValidateAntiForgeryTokenAttribute), inherit: false),
            $"La acción {tipo.Name}.{accion} no está protegida con POST y antiforgery.");
    }

    Verificar(!typeof(CocinaController).GetMethods().Any(metodo => metodo.Name == "Cobrar"),
        "Cocina recibió una acción de cobro.");
    return Task.CompletedTask;
}

static async Task SolicitudReembolsoUsaDetalleReal()
{
    var solicitudes = new List<(string Ruta, string? Autorizacion, string? Cuerpo)>();
    var cliente = CrearCliente((request, cancellationToken) =>
    {
        var ruta = request.RequestUri!.AbsolutePath;
        var cuerpo = request.Content?.ReadAsStringAsync(cancellationToken).GetAwaiter().GetResult();
        solicitudes.Add((ruta, request.Headers.Authorization?.ToString(), cuerpo));
        return Task.FromResult(ruta switch
        {
            "/api/pedidos/42" => JsonResponse(HttpStatusCode.OK, """
                {"id":42,"codigoCorto":"ABC123","estado":"RECIBIDO","detalles":[
                  {"id":81,"productoId":7,"productoNombre":"Hamburguesa","cantidad":2,"precioUnitario":12.5,"subtotal":25,"notas":null}
                ]}
                """),
            "/api/pedidos/42/solicitar-reembolso" => JsonResponse(HttpStatusCode.OK, """
                {"pedidoId":42,"detallePedidoId":81,"estadoPedido":"PENDIENTE_REEMBOLSO","estadoPago":"COMPLETADO","motivo":"Producto agotado","solicitadoPor":"cocina@easymenu.com","fechaSolicitud":"2026-12-02T18:00:00"}
                """),
            _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
        });
    });

    var resultado = await CrearCocinaController(cliente).SolicitarReembolso(
        "42", "81", "  Producto agotado  ", true, CancellationToken.None);

    Verificar(resultado is OkObjectResult, "No se aceptó una solicitud válida de reembolso.");
    Verificar(solicitudes.Select(solicitud => solicitud.Ruta).SequenceEqual([
            "/api/pedidos/42",
            "/api/pedidos/42/solicitar-reembolso"
        ])
        && solicitudes.All(solicitud => solicitud.Autorizacion == "Bearer jwt"),
        "La solicitud no consultó el pedido antes del POST autenticado.");
    using var documento = JsonDocument.Parse(solicitudes[1].Cuerpo!);
    var propiedades = documento.RootElement.EnumerateObject()
        .Select(propiedad => propiedad.Name).ToHashSet(StringComparer.Ordinal);
    Verificar(propiedades.SetEquals(["detallePedidoId", "motivo"]),
        "El cuerpo no coincide exactamente con SolicitarReembolsoRequestDTO.");
    Verificar(documento.RootElement.GetProperty("detallePedidoId").GetInt64() == 81
        && documento.RootElement.GetProperty("detallePedidoId").GetInt64() != 7
        && documento.RootElement.GetProperty("motivo").GetString() == "Producto agotado",
        "Se envió productoId en vez de detalles[].id o no se normalizó el motivo.");
}

static async Task SolicitudReembolsoValidaEntrada()
{
    foreach (var (pedidoId, detalleId, motivo, confirmacion) in new[]
             {
                 ("42", "81", "   ", true),
                 ("42", "81", new string('x', 256), true),
                 ("0", "81", "Motivo", true),
                 ("42", "0", "Motivo", true),
                 ("42", "81", "Motivo", false)
             })
    {
        var llamadasApi = 0;
        var cliente = CrearCliente((_, _) =>
        {
            llamadasApi++;
            throw new InvalidOperationException("La entrada inválida no debe llegar a la API.");
        });
        var resultado = await CrearCocinaController(cliente).SolicitarReembolso(
            pedidoId, detalleId, motivo, confirmacion, CancellationToken.None);
        Verificar(resultado is BadRequestObjectResult && llamadasApi == 0,
            "Se envió una solicitud con un identificador, motivo o confirmación inválidos.");
    }

    var intentoPost = false;
    var clienteDetalleAjeno = CrearCliente((request, _) =>
    {
        if (request.RequestUri!.AbsolutePath == "/api/pedidos/42")
        {
            return Task.FromResult(JsonResponse(HttpStatusCode.OK, """
            {"id":42,"estado":"RECIBIDO","detalles":[{"id":81,"productoId":7}]}
            """));
        }

        intentoPost = true;
        throw new InvalidOperationException("No se debe enviar productoId como detallePedidoId.");
    });
    var detalleAjeno = await CrearCocinaController(clienteDetalleAjeno).SolicitarReembolso(
        "42", "7", "Motivo", true, CancellationToken.None);
    Verificar(detalleAjeno is BadRequestObjectResult && !intentoPost,
        "Se aceptó productoId como si fuera el ID de un detalle perteneciente al pedido.");
}

static async Task SolicitudReembolsoBloqueaDuplicados()
{
    var posteos = 0;
    var clientePendiente = CrearCliente((request, _) =>
    {
        if (request.RequestUri!.AbsolutePath != "/api/pedidos/42")
        {
            posteos++;
            throw new InvalidOperationException("No se debe reenviar un pedido pendiente.");
        }

        return Task.FromResult(JsonResponse(HttpStatusCode.OK, """
            {"id":42,"estado":"PENDIENTE_REEMBOLSO","detalles":[{"id":81,"productoId":7}]}
            """));
    });
    var pendiente = await CrearCocinaController(clientePendiente).SolicitarReembolso(
        "42", "81", "Motivo", true, CancellationToken.None);
    Verificar(pendiente is ConflictObjectResult && posteos == 0,
        "Se permitió repetir una solicitud para un pedido pendiente.");

    var clienteConflictoApi = CrearCliente((request, _) =>
        Task.FromResult(request.RequestUri!.AbsolutePath switch
        {
            "/api/pedidos/42" => JsonResponse(HttpStatusCode.OK, """
                {"id":42,"estado":"RECIBIDO","detalles":[{"id":81,"productoId":7}]}
                """),
            "/api/pedidos/42/solicitar-reembolso" => JsonResponse(HttpStatusCode.Conflict,
                """{"estado":409,"mensaje":"El pedido ya tiene una solicitud de reembolso.","fecha":"2026-12-02"}"""),
            _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
        }));
    var conflicto = await CrearCocinaController(clienteConflictoApi).SolicitarReembolso(
        "42", "81", "Motivo", true, CancellationToken.None);
    Verificar(conflicto is ObjectResult { StatusCode: 409 },
        "No se conservó el conflicto por solicitud duplicada de la API.");
}

static async Task SolicitudReembolsoConservaErroresApi()
{
    foreach (var estadoHttp in new[] { HttpStatusCode.BadRequest, HttpStatusCode.NotFound, HttpStatusCode.TooManyRequests })
    {
        var cliente = CrearCliente((request, _) =>
            Task.FromResult(request.RequestUri!.AbsolutePath switch
            {
                "/api/pedidos/42" => JsonResponse(HttpStatusCode.OK, """
                    {"id":42,"estado":"RECIBIDO","detalles":[{"id":81,"productoId":7}]}
                    """),
                "/api/pedidos/42/solicitar-reembolso" => JsonResponse(estadoHttp,
                    """{"estado":400,"mensaje":"Error HU-13.","fecha":"2026-12-02"}"""),
                _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
            }));

        var resultado = await CrearCocinaController(cliente).SolicitarReembolso(
            "42", "81", "Motivo", true, CancellationToken.None);
        Verificar(resultado is ObjectResult salida && salida.StatusCode == (int)estadoHttp,
            $"No se preservó el HTTP {(int)estadoHttp} de la API.");
    }

    var llamadaPost = false;
    var clienteSinConsulta = CrearCliente((request, _) =>
    {
        if (request.RequestUri!.AbsolutePath == "/api/pedidos/42")
        {
            throw new HttpRequestException("conexión perdida antes del POST");
        }

        llamadaPost = true;
        throw new InvalidOperationException("No se debe enviar sin verificar el pedido.");
    });
    var noEnviada = await CrearCocinaController(clienteSinConsulta).SolicitarReembolso(
        "42", "81", "Motivo", true, CancellationToken.None);
    Verificar(noEnviada is ObjectResult { StatusCode: 503 } && !llamadaPost,
        "Se intentó enviar la solicitud sin consultar primero el pedido.");
}

static async Task SolicitudReembolsoResuelveResultadoAmbiguo()
{
    foreach (var (estadoVerificado, seEsperaExito) in new[]
             {
                 ("PENDIENTE_REEMBOLSO", true),
                 ("RECIBIDO", false)
             })
    {
        var rutas = new List<string>();
        var cliente = CrearCliente((request, _) =>
        {
            var ruta = request.RequestUri!.AbsolutePath;
            rutas.Add(ruta);
            return Task.FromResult(ruta switch
            {
                "/api/pedidos/42" when rutas.Count == 1 => JsonResponse(HttpStatusCode.OK, """
                    {"id":42,"estado":"RECIBIDO","detalles":[{"id":81,"productoId":7}]}
                    """),
                "/api/pedidos/42/solicitar-reembolso" =>
                    throw new HttpRequestException("respuesta perdida"),
                "/api/pedidos/42" => JsonResponse(HttpStatusCode.OK,
                    $$"""{"id":42,"estado":"{{estadoVerificado}}","detalles":[{"id":81,"productoId":7}]}"""),
                _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
            });
        });

        var resultado = await CrearCocinaController(cliente).SolicitarReembolso(
            "42", "81", "Motivo", true, CancellationToken.None);
        Verificar(seEsperaExito
                ? resultado is OkObjectResult
                : resultado is ObjectResult { StatusCode: 503 },
            "La solicitud ambigua no se reconcilió con el estado del pedido.");
        Verificar(rutas.SequenceEqual([
                "/api/pedidos/42",
                "/api/pedidos/42/solicitar-reembolso",
                "/api/pedidos/42"
            ]),
            "No se consultó el pedido después de perder la respuesta o se reenvió la solicitud.");
    }
}

static async Task SolicitudesReembolsoSeRecuperanDesdeApi()
{
    var rutas = new List<string>();
    var autorizaciones = new List<string?>();
    var cliente = CrearCliente((request, _) =>
    {
        var ruta = request.RequestUri!.AbsolutePath;
        rutas.Add(ruta);
        autorizaciones.Add(request.Headers.Authorization?.ToString());
        return Task.FromResult(ruta switch
        {
            "/api/pagos" => JsonResponse(HttpStatusCode.OK, """
                [
                  {"id":15,"pedidoId":42,"clienteOMesa":"Mesa 4","montoTotal":25.0,"estado":"COMPLETADO","estadoPedido":"PENDIENTE_REEMBOLSO","fechaHora":"2026-12-02T18:00:00","motivoReembolso":null,"detalleFaltanteId":81,"productoFaltanteId":7,"productoFaltanteNombre":"Hamburguesa","motivoSolicitudReembolso":"Producto agotado","solicitadoPor":"cocina@easymenu.com","fechaSolicitudReembolso":"2026-12-02T18:01:00"},
                  {"id":16,"pedidoId":43,"montoTotal":9.0,"estado":"COMPLETADO","estadoPedido":"RECIBIDO","productoFaltanteNombre":null}
                ]
                """),
            "/api/pedidos/42" => JsonResponse(HttpStatusCode.OK,
                """{"id":42,"codigoCorto":"ABC123","estado":"PENDIENTE_REEMBOLSO","detalles":[]}"""),
            _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
        });
    });

    foreach (var rol in new[] { "CAJERO", "ADMINISTRADOR" })
    {
        var resultado = await CrearCajaController(cliente, rol).SolicitudesReembolso(CancellationToken.None);
        var modelo = (SolicitudesReembolsoViewModel)((PartialViewResult)resultado).Model!;
        Verificar(modelo.Solicitudes.Count == 1
            && modelo.Solicitudes[0].PagoId == "15"
            && modelo.Solicitudes[0].CodigoPedido == "ABC123"
            && modelo.Solicitudes[0].ProductoFaltante == "Hamburguesa"
            && modelo.Solicitudes[0].Responsable == "cocina@easymenu.com"
            && modelo.Solicitudes[0].ImporteTotal == 25m
            && modelo.Solicitudes[0].EstadoPago == "COMPLETADO",
            "La bandeja no reconstruyó los datos de solicitud desde GET /pagos.");
    }

    Verificar(rutas.Count(ruta => ruta == "/api/pagos") == 2
        && rutas.Count(ruta => ruta == "/api/pedidos/42") == 2
        && autorizaciones.All(autorizacion => autorizacion == "Bearer jwt"),
        "La bandeja dependió de estado local o no consultó con JWT tras reinicializar el controlador.");
}

static async Task PagoHistoricoAceptaMetadatosNulos()
{
    var cliente = CrearCliente((request, _) =>
        Task.FromResult(request.RequestUri!.AbsolutePath switch
        {
            "/api/pedidos" => JsonResponse(HttpStatusCode.OK, """
                [{"id":42,"codigoCorto":"ABC123","clienteOMesa":"Mesa 4","estado":"RECIBIDO","total":25,"detalles":[]}]
                """),
            "/api/pagos/pedido/42" => JsonResponse(HttpStatusCode.OK, """
                {"id":15,"pedidoId":42,"clienteOMesa":"Mesa 4","montoTotal":25,"estado":"COMPLETADO","estadoPedido":"RECIBIDO","metodoPago":"TARJETA","detalleFaltanteId":null,"productoFaltanteId":null,"productoFaltanteNombre":null,"motivoSolicitudReembolso":null,"solicitadoPor":null,"fechaSolicitudReembolso":null}
                """),
            _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
        }));

    var resultado = await CrearCajaController(cliente).Pedido("ABC123", CancellationToken.None);
    var modelo = (PedidoCajaViewModel)((PartialViewResult)resultado).Model!;
    Verificar(modelo.Pago is { Estado: "COMPLETADO", ProductoFaltanteNombre: null,
            MotivoSolicitudReembolso: null, SolicitadoPor: null, FechaSolicitudReembolso: null },
        "Un PagoDTO histórico con metadatos HU-13 nulos no se procesó de forma compatible.");
}

static async Task ReembolsoConfirmaEstadoFinal()
{
    var rutas = new List<string>();
    var cliente = CrearCliente((request, _) =>
    {
        rutas.Add($"{request.Method} {request.RequestUri!.PathAndQuery}");
        return Task.FromResult(request.RequestUri!.AbsolutePath switch
        {
            "/api/pagos/15" => JsonResponse(HttpStatusCode.OK,
                """{"id":15,"estado":"COMPLETADO","estadoPedido":"PENDIENTE_REEMBOLSO"}"""),
            "/api/pagos/15/reembolsar" => JsonResponse(HttpStatusCode.OK, """
                {"id":15,"pedidoId":42,"montoTotal":25,"estado":"REEMBOLSADO","estadoPedido":"REEMBOLSADO","motivoReembolso":"Producto agotado","detalleFaltanteId":81,"productoFaltanteNombre":"Hamburguesa","motivoSolicitudReembolso":"Producto agotado","solicitadoPor":"cocina@easymenu.com","fechaSolicitudReembolso":"2026-12-02T18:01:00"}
                """),
            _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
        });
    });

    var resultado = await CrearCajaController(cliente).Reembolsar(
        "15", "Producto agotado", CancellationToken.None);

    Verificar(resultado is OkObjectResult
        && rutas[0] == "GET /api/pagos/15"
        && rutas[1].StartsWith("PATCH /api/pagos/15/reembolsar?motivo=", StringComparison.Ordinal),
        "No se consultó el pago ni se usó la ruta de resolución existente.");
    var mensaje = ((OkObjectResult)resultado).Value!.GetType().GetProperty("mensaje")!.GetValue(
        ((OkObjectResult)resultado).Value) as string;
    Verificar(mensaje?.Contains("confirmado por el servidor", StringComparison.OrdinalIgnoreCase) == true,
        "La interfaz declaró éxito sin estado final confirmado por el backend.");
}

static async Task ReembolsoResuelveResultadoAmbiguo()
{
    foreach (var (estadoVerificado, seEsperaExito) in new[]
             {
                 ("REEMBOLSADO", true),
                 ("COMPLETADO", false)
             })
    {
        var rutas = new List<string>();
        var cliente = CrearCliente((request, _) =>
        {
            var ruta = request.RequestUri!.AbsolutePath;
            rutas.Add(ruta);
            return Task.FromResult(ruta switch
            {
                "/api/pagos/15" when rutas.Count == 1 => JsonResponse(HttpStatusCode.OK,
                    """{"id":15,"estado":"COMPLETADO","estadoPedido":"PENDIENTE_REEMBOLSO"}"""),
                "/api/pagos/15/reembolsar" => throw new HttpRequestException("respuesta perdida"),
                "/api/pagos/15" => JsonResponse(HttpStatusCode.OK,
                    $$"""{"id":15,"estado":"{{estadoVerificado}}","estadoPedido":"{{(estadoVerificado == "REEMBOLSADO" ? "REEMBOLSADO" : "PENDIENTE_REEMBOLSO")}}"}"""),
                _ => throw new InvalidOperationException($"Ruta inesperada: {request.RequestUri}")
            });
        });

        var resultado = await CrearCajaController(cliente).Reembolsar(
            "15", "Resolución HU-13", CancellationToken.None);
        Verificar(seEsperaExito
                ? resultado is OkObjectResult
                : resultado is ObjectResult { StatusCode: 503 },
            "La respuesta ambigua se declaró completada sin verificar los estados finales.");
        Verificar(rutas.SequenceEqual([
                "/api/pagos/15",
                "/api/pagos/15/reembolsar",
                "/api/pagos/15"
            ]),
            "El cliente reintentó el PATCH o no consultó el pago tras perder la respuesta.");
    }
}

static async Task CocinaBloqueaPedidosPendientesReembolso()
{
    var cliente = CrearCliente((request, _) =>
    {
        var ruta = request.RequestUri!.AbsolutePath;
        if (ruta.StartsWith("/api/pedidos/estado/", StringComparison.Ordinal))
        {
            return Task.FromResult(JsonResponse(HttpStatusCode.OK,
                ruta.EndsWith("PENDIENTE_REEMBOLSO", StringComparison.Ordinal)
                    ? """[{"id":42,"codigoCorto":"ABC123","estado":"PENDIENTE_REEMBOLSO","detalles":[{"id":81,"productoId":7,"productoNombre":"Hamburguesa","cantidad":1}]}]"""
                    : "[]"));
        }

        if (ruta == "/api/pedidos/42")
        {
            return Task.FromResult(JsonResponse(HttpStatusCode.OK,
                """{"id":42,"estado":"PENDIENTE_REEMBOLSO","detalles":[{"id":81,"productoId":7}]}"""));
        }

        throw new InvalidOperationException($"No se debe avanzar un pedido pendiente: {request.RequestUri}");
    });

    var controller = CrearCocinaController(cliente);
    var tablero = await controller.Tablero(CancellationToken.None);
    var modelo = (TableroCocinaViewModel)((PartialViewResult)tablero).Model!;
    Verificar(modelo.PendientesReembolso.Count == 1 && modelo.PendientesReembolso[0].Id == "42",
        "El tablero de Cocina no muestra los pedidos pendientes de reembolso.");
    var resultado = await controller.CambiarEstado("42", "LISTO", "ENTREGADO", CancellationToken.None);
    Verificar(resultado is ConflictObjectResult,
        "Cocina pudo realizar una acción normal sobre un pedido pendiente de reembolso.");
}

static Task CocinaVistaContieneCincoPestanasPorEstado()
{
    var directorio = new DirectoryInfo(AppContext.BaseDirectory);
    while (directorio is not null
           && !File.Exists(Path.Combine(directorio.FullName, "EasyMenu.Web.csproj")))
    {
        directorio = directorio.Parent;
    }

    Verificar(directorio is not null, "No se encontró la raíz del proyecto para validar la vista de Cocina.");
    var vista = File.ReadAllText(Path.Combine(directorio!.FullName, "Views", "Cocina", "_Tablero.cshtml"));
    var columna = File.ReadAllText(Path.Combine(directorio.FullName, "Views", "Cocina", "_ColumnaPedidos.cshtml"));
    var etapas = new[]
    {
        (Clave: "recibidos", Propiedad: "Recibidos", Accion: "Preparar", Actual: "RECIBIDO", Siguiente: "EN_PREPARACION"),
        (Clave: "en-preparacion", Propiedad: "EnPreparacion", Accion: "Marcar listo", Actual: "EN_PREPARACION", Siguiente: "LISTO"),
        (Clave: "listos", Propiedad: "Listos", Accion: "Entregar", Actual: "LISTO", Siguiente: "ENTREGADO"),
        (Clave: "entregados", Propiedad: "Entregados", Accion: "", Actual: "ENTREGADO", Siguiente: ""),
        (Clave: "reembolsos", Propiedad: "PendientesReembolso", Accion: "", Actual: "PENDIENTE_REEMBOLSO", Siguiente: "")
    };

    var clavesPestanas = Regex.Matches(vista, "data-cocina-tab=\"([^\"]+)\"")
        .Select(coincidencia => coincidencia.Groups[1].Value);
    var clavesPaneles = Regex.Matches(vista, "data-cocina-panel=\"([^\"]+)\"")
        .Select(coincidencia => coincidencia.Groups[1].Value);
    Verificar(clavesPestanas.SequenceEqual(etapas.Select(etapa => etapa.Clave))
        && clavesPaneles.SequenceEqual(etapas.Select(etapa => etapa.Clave)),
        "No existen exactamente las cinco pestañas y paneles de Cocina, en el orden esperado.");
    Verificar(!vista.Contains("activos", StringComparison.Ordinal),
        "La vista conserva referencias obsoletas a la pestaña de pedidos activos.");

    foreach (var etapa in etapas)
    {
        var inicioPanel = vista.IndexOf($"<section id=\"panel-{etapa.Clave}\"", StringComparison.Ordinal);
        var finPanel = inicioPanel < 0 ? -1 : vista.IndexOf("</section>", inicioPanel, StringComparison.Ordinal);
        Verificar(inicioPanel >= 0 && finPanel > inicioPanel,
            $"Falta el panel correctamente cerrado para {etapa.Clave}.");
        var contenidoPanel = vista[inicioPanel..finPanel];
        var propiedades = Regex.Matches(contenidoPanel, @"Pedidos\s*=\s*Model\.(\w+)")
            .Select(coincidencia => coincidencia.Groups[1].Value);
        Verificar(propiedades.SequenceEqual([etapa.Propiedad]),
            $"El panel {etapa.Clave} incluye estados ajenos o no muestra su modelo.");
        Verificar(contenidoPanel.Contains($"EstadoActual = \"{etapa.Actual}\"", StringComparison.Ordinal),
            $"El panel {etapa.Clave} no conserva su estado actual.");
        if (etapa.Siguiente.Length > 0)
        {
            Verificar(contenidoPanel.Contains($"TextoBoton = \"{etapa.Accion}\"", StringComparison.Ordinal)
                && contenidoPanel.Contains($"SiguienteEstado = \"{etapa.Siguiente}\"", StringComparison.Ordinal),
                $"El panel {etapa.Clave} no conserva su acción y estado siguiente.");
        }

        Verificar(vista.Contains($"@Model.{etapa.Propiedad}.Count", StringComparison.Ordinal)
            && vista.Contains($"aria-controls=\"panel-{etapa.Clave}\"", StringComparison.Ordinal)
            && vista.Contains($"aria-labelledby=\"pestana-{etapa.Clave}\"", StringComparison.Ordinal),
            $"La pestaña {etapa.Clave} no tiene contador o referencias ARIA correctas.");
    }

    Verificar(vista.Contains("role=\"tablist\"", StringComparison.Ordinal)
        && vista.Contains("role=\"tab\"", StringComparison.Ordinal)
        && vista.Contains("role=\"tabpanel\"", StringComparison.Ordinal)
        && vista.Contains("d-flex flex-wrap", StringComparison.Ordinal)
        && vista.Contains("tabindex=\"0\"", StringComparison.Ordinal),
        "Faltan semántica accesible de pestañas o navegación adaptable.");
    Verificar(vista.Contains("data-busqueda-entregados", StringComparison.Ordinal)
        && vista.Contains("EsCompacta = true", StringComparison.Ordinal)
        && columna.Contains("data-busqueda=", StringComparison.Ordinal)
        && columna.Contains("Model.EsCompacta", StringComparison.Ordinal),
        "Se perdió la búsqueda o la presentación compacta.");
    Verificar(Regex.Matches(vista, @"<section\b").Count == 5
        && Regex.Matches(vista, @"</section>").Count == 5,
        "El panel de reembolsos no cierra sus elementos Razor correctamente.");

    return Task.CompletedTask;
}

static Task CocinaVistaConservaEdicionYPestana()
{
    var directorio = new DirectoryInfo(AppContext.BaseDirectory);
    while (directorio is not null
           && !File.Exists(Path.Combine(directorio.FullName, "EasyMenu.Web.csproj")))
    {
        directorio = directorio.Parent;
    }

    Verificar(directorio is not null, "No se encontró la raíz del proyecto para validar la vista de Cocina.");
    var vista = File.ReadAllText(Path.Combine(directorio!.FullName, "Views", "Cocina", "Index.cshtml"));
    var inicioPestana = vista.IndexOf("let pestanaSeleccionada = \"recibidos\"", StringComparison.Ordinal);
    var refresco = vista.IndexOf("function refrescarTablero()", StringComparison.Ordinal);
    var ejecutarRefresco = vista.IndexOf("async function ejecutarRefresco()", StringComparison.Ordinal);
    var intentoPendiente = vista.IndexOf("function intentarRefrescoPendiente()", StringComparison.Ordinal);
    var inicioReemplazo = vista.IndexOf("tablero.innerHTML = contenido;", StringComparison.Ordinal);
    var restauracionPestana = vista.IndexOf("aplicarPestanaSeleccionada();", inicioReemplazo, StringComparison.Ordinal);
    var limpiaPendiente = vista.IndexOf("actualizacionPendiente = false;", intentoPendiente, StringComparison.Ordinal);
    var ejecutaPendiente = vista.IndexOf("void ejecutarRefresco();", intentoPendiente, StringComparison.Ordinal);
    var proteccionAntesDeReemplazo = inicioReemplazo < 0
        ? -1
        : vista.LastIndexOf("versionActual !== versionRefresco", inicioReemplazo, StringComparison.Ordinal);

    Verificar(inicioPestana >= 0 && vista.Contains("pestanaSeleccionada = pestana.dataset.cocinaTab", StringComparison.Ordinal)
        && vista.Contains("busquedaEntregados = evento.target.value", StringComparison.Ordinal)
        && restauracionPestana > inicioReemplazo
        && vista.IndexOf("aplicarBusquedaEntregados();", restauracionPestana, StringComparison.Ordinal) >= 0,
        "El refresco no conserva la pestaña seleccionada y el texto de búsqueda.");
    Verificar(refresco >= 0
        && vista.IndexOf("actualizacionPendiente = true;", refresco, StringComparison.Ordinal) >= 0
        && vista.IndexOf("intentarRefrescoPendiente();", refresco, StringComparison.Ordinal) >= 0
        && intentoPendiente >= 0
        && vista.IndexOf("!actualizacionPendiente || actualizando || accionEnCurso || formularioAbierto()", intentoPendiente, StringComparison.Ordinal) >= 0
        && limpiaPendiente > intentoPendiente
        && ejecutaPendiente > limpiaPendiente,
        "Una actualización pendiente se descarta en lugar de esperar hasta poder ejecutarse.");
    Verificar(ejecutarRefresco >= 0
        && vista.Contains("controladorRefresco?.abort()", StringComparison.Ordinal)
        && vista.IndexOf("versionActual !== versionRefresco", ejecutarRefresco, StringComparison.Ordinal) >= 0
        && proteccionAntesDeReemplazo >= ejecutarRefresco
        && Regex.Matches(vista, "versionActual !== versionRefresco").Count >= 2
        && vista.IndexOf("intentarRefrescoPendiente();",
            vista.IndexOf("finally", ejecutarRefresco, StringComparison.Ordinal), StringComparison.Ordinal) >= 0,
        "La cancelación o la versión de refresco no impide aplicar respuestas antiguas.");
    Verificar(vista.Contains("tablero.querySelector(\"details[open]\")", StringComparison.Ordinal)
        && vista.Contains("window.setInterval(refrescarTablero, 10000)", StringComparison.Ordinal)
        && !vista.Contains("mensajeAccion.classList.add(\"d-none\")", StringComparison.Ordinal),
        "El refresco interrumpe formularios, pierde mensajes o no conserva el intervalo de 10 segundos.");

    return Task.CompletedTask;
}

static async Task ProductoRechazaCategoriaInvalida()
{
    var llamadasApi = 0;
    var cliente = CrearCliente((_, _) =>
    {
        llamadasApi++;
        throw new InvalidOperationException("No se debía llamar a la API.");
    });
    var controller = new AdminController(cliente);
    PrepararController(controller, new TestSession(("Token", "token"), ("Rol", "ADMINISTRADOR")));

    var resultado = await controller.GuardarProducto(new ProductoFormularioViewModel
    {
        Nombre = "Producto",
        Precio = 1m,
        Categoria = "CATEGORIA_MANIPULADA"
    }, CancellationToken.None);

    Verificar(resultado is ViewResult && controller.ModelState.ContainsKey(nameof(ProductoFormularioViewModel.Categoria)),
        "No se rechazó una categoría fuera de la lista permitida.");
    Verificar(llamadasApi == 0, "La categoría inválida llegó a la API.");
}

static async Task ResumenVentasConsultaFechaYDeserializaCampos()
{
    HttpRequestMessage? solicitud = null;
    var cliente = CrearCliente((request, _) =>
    {
        solicitud = request;
        return Task.FromResult(JsonResponse(HttpStatusCode.OK, """
            {
              "fecha":"2026-11-18",
              "cantidadCobrosRegistrados":12,
              "totalCobradoEfectivo":125.50,
              "totalCobradoTarjeta":200.25,
              "totalCobradoTransferencia":75.00,
              "totalBrutoVentas":400.75,
              "cantidadReembolsosRegistrados":2,
              "totalReembolsos":20.25,
              "totalNetoVentas":380.50
            }
            """));
    });
    var controller = CrearAdminController(cliente);

    var resultado = await controller.ConsultaResumenVentas("2026-11-18", CancellationToken.None);

    Verificar(resultado is PartialViewResult { ViewName: "_ResumenVentas" },
        "No se devolvió la vista parcial del resumen.");
    var resumen = ((ResumenVentasViewModel)((PartialViewResult)resultado).Model!).Resumen!;
    Verificar(solicitud?.Method == HttpMethod.Get
        && solicitud.RequestUri!.PathAndQuery == "/api/pagos/resumen?fecha=2026-11-18",
        "No se consultó el endpoint de resumen con la fecha seleccionada.");
    Verificar(solicitud!.Headers.Authorization?.Scheme == "Bearer"
        && solicitud.Headers.Authorization.Parameter == "jwt",
        "La consulta no usó el token de sesión.");
    Verificar(resumen.Fecha == new DateOnly(2026, 11, 18)
        && resumen.CantidadCobrosRegistrados == 12
        && resumen.TotalCobradoEfectivo == 125.50m
        && resumen.TotalCobradoTarjeta == 200.25m
        && resumen.TotalCobradoTransferencia == 75m
        && resumen.TotalBrutoVentas == 400.75m
        && resumen.CantidadReembolsosRegistrados == 2
        && resumen.TotalReembolsos == 20.25m
        && resumen.TotalNetoVentas == 380.50m,
        "No se deserializaron todos los campos reales del resumen.");
}

static async Task ResumenVentasMuestraErrorHttp()
{
    var cliente = CrearCliente((_, _) => Task.FromResult(JsonResponse(
        HttpStatusCode.BadRequest,
        """{"estado":400,"mensaje":"La fecha no es válida.","fecha":"2026-11-18"}""")));

    var resultado = await CrearAdminController(cliente)
        .ConsultaResumenVentas("2026-11-18", CancellationToken.None);

    var modelo = (ResumenVentasViewModel)((PartialViewResult)resultado).Model!;
    Verificar(modelo.Mensaje == "La fecha no es válida.",
        "No se mostró el mensaje de error devuelto por la API.");
}

static Task AdminRechazaRolesNoPermitidos()
{
    var session = new TestSession(("Token", "jwt"), ("Rol", "CAJERO"));
    var context = CrearFiltroContexto(CrearAdminController(CrearCliente((_, _) =>
        throw new InvalidOperationException("No se esperaba una llamada a la API."))), session);
    var atributo = (RequireRoleAttribute?)Attribute.GetCustomAttribute(
        typeof(AdminController),
        typeof(RequireRoleAttribute));

    Verificar(atributo is not null, "AdminController no protege sus acciones con RequireRole.");
    atributo!.OnActionExecuting(context);

    Verificar(context.Result is StatusCodeResult { StatusCode: StatusCodes.Status403Forbidden },
        "Un usuario que no es administrador no recibió un 403.");
    Verificar(session.TryGetValue("Token", out _)
        && session.TryGetValue("Rol", out _),
        "Se perdió la sesión del usuario autenticado no autorizado.");
    return Task.CompletedTask;
}

static async Task PersonalListaUsuariosSinClave()
{
    HttpRequestMessage? solicitud = null;
    var cliente = CrearCliente((request, _) =>
    {
        solicitud = request;
        return Task.FromResult(JsonResponse(HttpStatusCode.OK, """
            [
              {"id":7,"nombre":"Ana","correo":"ana@example.com","clave":"no-exponer","rol":"CAJERO","activo":true},
              {"id":8,"nombre":"Luis","correo":"luis@example.com","clave":"no-exponer","rol":"COCINA","activo":false}
            ]
            """));
    });

    var resultado = await CrearAdminController(cliente).ListaPersonal(CancellationToken.None);

    Verificar(resultado is PartialViewResult { ViewName: "_ListaPersonal" },
        "No se devolvió la vista parcial del personal.");
    var usuarios = ((PersonalAdminViewModel)((PartialViewResult)resultado).Model!).Usuarios;
    Verificar(solicitud?.Method == HttpMethod.Get
        && solicitud.RequestUri!.AbsolutePath == "/api/usuarios"
        && solicitud.Headers.Authorization?.Parameter == "jwt",
        "No se consultó correctamente el endpoint de usuarios.");
    Verificar(usuarios.Count == 2
        && usuarios[0].Id == "7"
        && usuarios[0].Nombre == "Ana"
        && usuarios[0].Correo == "ana@example.com"
        && usuarios[0].Rol == "CAJERO"
        && usuarios[0].Activo
        && usuarios[1].Rol == "COCINA"
        && !usuarios[1].Activo,
        "No se mapearon los datos del listado de usuarios.");
    Verificar(typeof(UsuarioPersonalViewModel).GetProperty("Clave") is null,
        "El modelo de personal conserva una contraseña.");
}

static async Task PersonalCreaRolesPermitidos()
{
    foreach (var rol in new[] { "CAJERO", "COCINA" })
    {
        HttpRequestMessage? solicitud = null;
        string? cuerpoSolicitud = null;
        var cliente = CrearCliente((request, cancellationToken) =>
        {
            solicitud = request;
            cuerpoSolicitud = request.Content!.ReadAsStringAsync(cancellationToken).GetAwaiter().GetResult();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Created));
        });
        var controller = CrearAdminController(cliente);

        var resultado = await controller.CrearUsuario(new UsuarioFormularioViewModel
        {
            Nombre = "Personal",
            Correo = $"{rol.ToLowerInvariant()}@example.com",
            Clave = "clave-solo-para-la-solicitud",
            Rol = rol
        }, CancellationToken.None);

        Verificar(resultado is RedirectToActionResult { ActionName: nameof(AdminController.Personal) },
            $"No se creó el rol {rol}.");
        Verificar(solicitud?.Method == HttpMethod.Post
            && solicitud.RequestUri!.AbsolutePath == "/api/usuarios"
            && solicitud.Headers.Authorization?.Parameter == "jwt",
            $"No se envió el POST real para {rol}.");
        using var documento = JsonDocument.Parse(cuerpoSolicitud!);
        var propiedades = documento.RootElement.EnumerateObject()
            .Select(propiedad => propiedad.Name)
            .ToHashSet(StringComparer.Ordinal);
        Verificar(propiedades.SetEquals(["nombre", "correo", "clave", "rol"])
            && documento.RootElement.GetProperty("rol").GetString() == rol,
            "La creación envió campos extra o un rol distinto al permitido.");
    }
}

static async Task PersonalRechazaRolInvalido()
{
    var llamadasApi = 0;
    var controller = CrearAdminController(CrearCliente((_, _) =>
    {
        llamadasApi++;
        throw new InvalidOperationException("No se debía llamar a la API.");
    }));

    var resultado = await controller.CrearUsuario(new UsuarioFormularioViewModel
    {
        Nombre = "Usuario",
        Correo = "usuario@example.com",
        Clave = "clave",
        Rol = "ADMINISTRADOR"
    }, CancellationToken.None);

    Verificar(resultado is ViewResult && llamadasApi == 0,
        "Se intentó crear un rol no permitido.");
    Verificar(controller.ModelState.ContainsKey(nameof(UsuarioFormularioViewModel.Rol)),
        "No se reportó el rol inválido en la validación del servidor.");
}

static async Task PersonalMuestraErrorHttpAlCrear()
{
    var cliente = CrearCliente((_, _) => Task.FromResult(JsonResponse(
        HttpStatusCode.Conflict,
        """{"estado":409,"mensaje":"El correo ya está registrado.","fecha":"2026-11-18"}""")));
    var controller = CrearAdminController(cliente);
    var modelo = new UsuarioFormularioViewModel
    {
        Nombre = "Usuario",
        Correo = "usuario@example.com",
        Clave = "clave-que-no-debe-retenerse",
        Rol = "CAJERO"
    };

    var resultado = await controller.CrearUsuario(modelo, CancellationToken.None);

    Verificar(resultado is ViewResult
        && controller.ModelState.Values.SelectMany(valor => valor.Errors)
            .Any(error => error.ErrorMessage == "El correo ya está registrado."),
        "No se mostró el error HTTP de la API al crear el usuario.");
    Verificar(modelo.Clave.Length == 0,
        "Se conservó la contraseña tras el error de creación.");
}

static async Task PersonalDesactivaUsuario()
{
    HttpRequestMessage? solicitud = null;
    var cliente = CrearCliente((request, _) =>
    {
        solicitud = request;
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));
    });
    var controller = CrearAdminController(cliente);

    var resultado = await controller.DesactivarUsuario("7", CancellationToken.None);

    Verificar(resultado is RedirectToActionResult { ActionName: nameof(AdminController.Personal) },
        "La desactivación no regresó al listado de personal.");
    Verificar(solicitud?.Method == HttpMethod.Patch
        && solicitud.RequestUri!.AbsolutePath == "/api/usuarios/7/desactivar"
        && solicitud.Headers.Authorization?.Parameter == "jwt",
        "No se utilizó el endpoint PATCH para desactivar al usuario.");
    Verificar(controller.TempData["MensajeExito"] as string == "Usuario desactivado correctamente.",
        "No se confirmó la desactivación correctamente.");
}

static async Task LoginDistingueErrorServidor()
{
    var cliente = CrearCliente((_, _) => Task.FromResult(
        JsonResponse(HttpStatusCode.InternalServerError, """{"mensaje":"Error interno"}""")));
    var sesion = new TestSession(("Token", "token-antiguo"), ("Rol", "CAJERO"));
    var controller = new AccountController(cliente);
    PrepararController(controller, sesion);

    await controller.Login(new LoginViewModel { Correo = "caja@example.com", Clave = "clave" }, CancellationToken.None);

    Verificar(controller.ViewBag.ErrorLogin is null, "Un error 500 se mostró como credenciales incorrectas.");
    Verificar(controller.ModelState.Values.SelectMany(valor => valor.Errors)
            .Any(error => error.ErrorMessage.Contains("servidor de autenticación", StringComparison.OrdinalIgnoreCase)),
        "No se informó que ocurrió un error del servidor.");
    Verificar(!sesion.TryGetValue("Token", out _), "No se limpió la sesión al iniciar sesión.");
}

static async Task LoginInformaLimiteDeIntentos()
{
    var cliente = CrearCliente((_, _) => Task.FromResult(
        new HttpResponseMessage(HttpStatusCode.TooManyRequests)));
    var controller = new AccountController(cliente);
    PrepararController(controller, new TestSession());

    await controller.Login(
        new LoginViewModel { Correo = "caja@example.com", Clave = "clave" },
        CancellationToken.None);

    var errores = controller.ModelState.Values.SelectMany(valor => valor.Errors)
        .Select(error => error.ErrorMessage);
    Verificar(controller.ViewBag.ErrorLogin is null
        && errores.Any(error => error.Contains("límite de intentos", StringComparison.OrdinalIgnoreCase)),
        "La respuesta 429 se mostró como credenciales incorrectas o sin explicación.");
}

static async Task LoginValidaDtoYLimpiaSesion()
{
    var cliente = CrearCliente((_, _) => Task.FromResult(JsonResponse(
        HttpStatusCode.OK,
        """{"token":"jwt-valido","rol":"CAJERO"}""")));
    var sesion = new TestSession(("Token", "token-antiguo"), ("Rol", "ADMINISTRADOR"));
    var controller = new AccountController(cliente);
    PrepararController(controller, sesion);

    await controller.Login(new LoginViewModel { Correo = "caja@example.com", Clave = "clave" }, CancellationToken.None);

    Verificar(controller.ModelState.Values.SelectMany(valor => valor.Errors)
            .Any(error => error.ErrorMessage.Contains("datos de sesión", StringComparison.OrdinalIgnoreCase)),
        "Se aceptó un DTO sin tipo de token.");
    Verificar(!sesion.TryGetValue("Token", out _), "Se conservó una sesión anterior tras DTO incompleto.");
}

static Task LogoutLimpiaSesion()
{
    var sesion = new TestSession(("Token", "jwt"), ("Rol", "CAJERO"));
    var controller = new AccountController(CrearCliente((_, _) =>
        throw new InvalidOperationException("Logout no debe llamar a la API.")));
    PrepararController(controller, sesion);

    controller.Logout();

    Verificar(!sesion.TryGetValue("Token", out _) && !sesion.TryGetValue("Rol", out _),
        "El logout no limpió todos los datos de sesión.");
    return Task.CompletedTask;
}

static Task RequireRoleRechazaRolNoPermitido()
{
    var sesion = new TestSession(("Token", "jwt"), ("Rol", "CAJERO"));
    var httpContext = new DefaultHttpContext { Session = sesion };
    var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
    var context = new ActionExecutingContext(
        actionContext,
        [],
        new Dictionary<string, object?>(),
        new CajaController(CrearCliente((_, _) => throw new InvalidOperationException())));

    new RequireRoleAttribute("ADMINISTRADOR").OnActionExecuting(context);

    Verificar(context.Result is StatusCodeResult { StatusCode: StatusCodes.Status403Forbidden },
        "No se respondió 403 para el rol no permitido.");
    Verificar(sesion.TryGetValue("Token", out _) && sesion.TryGetValue("Rol", out _),
        "Se limpió la sesión del usuario autenticado.");
    return Task.CompletedTask;
}

static Task RequireRoleRedirigeSinSesion()
{
    var sesion = new TestSession();
    var controller = new CajaController(CrearCliente((_, _) =>
        throw new InvalidOperationException("No se esperaba una llamada a la API.")));
    var context = CrearFiltroContexto(controller, sesion);

    new RequireRoleAttribute("CAJERO", "ADMINISTRADOR").OnActionExecuting(context);

    Verificar(context.Result is RedirectToActionResult
        {
            ActionName: "Login",
            ControllerName: "Account"
        },
        "Una solicitud sin sesión no se redirigió al login.");

    var sesionInvalida = new TestSession(("Token", "jwt"), ("Rol", "DESCONOCIDO"));
    var contextoSesionInvalida = CrearFiltroContexto(controller, sesionInvalida);
    new RequireRoleAttribute("CAJERO", "ADMINISTRADOR").OnActionExecuting(contextoSesionInvalida);
    Verificar(contextoSesionInvalida.Result is RedirectToActionResult
        && !sesionInvalida.TryGetValue("Token", out _),
        "Una sesión con rol inválido no se limpió ni redirigió al login.");
    return Task.CompletedTask;
}

static Task RequireRoleRedirigeConTokenExpirado()
{
    var payload = Convert.ToBase64String(Encoding.UTF8.GetBytes(
        $$"""{"exp":{{DateTimeOffset.UtcNow.AddMinutes(-1).ToUnixTimeSeconds()}}}"""))
        .TrimEnd('=')
        .Replace('+', '-')
        .Replace('/', '_');
    var token = $"header.{payload}.signature";
    var sesion = new TestSession(("Token", token), ("Rol", "CAJERO"));
    var controller = new CajaController(CrearCliente((_, _) =>
        throw new InvalidOperationException("No se esperaba una llamada a la API.")));
    var contexto = CrearFiltroContexto(controller, sesion);

    new RequireRoleAttribute("CAJERO", "ADMINISTRADOR").OnActionExecuting(contexto);

    Verificar(contexto.Result is RedirectToActionResult
        {
            ActionName: "Login",
            ControllerName: "Account"
        }
        && !sesion.TryGetValue("Token", out _),
        "Un JWT expirado no limpió la sesión ni redirigió al login.");
    return Task.CompletedTask;
}

static ReservasApiClient CrearClienteReservas(
    Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder,
    ReservasApiOptions? options = null)
{
    return new ReservasApiClient(
        new HttpClient(new StubHttpMessageHandler(responder)),
        options ?? CrearOpcionesReservas());
}

static ReservasApiOptions CrearOpcionesReservas(
    string baseUrl = "https://reservas.test",
    string serviceApiKey = "clave-prueba-reservas-0123456789-ABC",
    bool isDevelopment = true)
{
    var configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ReservasApi:BaseUrl"] = baseUrl,
            ["ReservasApi:ServiceApiKey"] = serviceApiKey
        })
        .Build();
    return ReservasApiOptions.Load(configuration, isDevelopment);
}

static EasyMenuApiClient CrearCliente(
    Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
{
    return new EasyMenuApiClient(new HttpClient(new StubHttpMessageHandler(responder))
    {
        BaseAddress = new Uri("https://api.test/api/")
    });
}

static CajaController CrearCajaController(EasyMenuApiClient cliente, string rol = "CAJERO")
{
    var controller = new CajaController(cliente);
    PrepararController(controller, new TestSession(("Token", "jwt"), ("Rol", rol)));
    return controller;
}

static CocinaController CrearCocinaController(EasyMenuApiClient cliente, string rol = "COCINA")
{
    var controller = new CocinaController(cliente);
    PrepararController(controller, new TestSession(("Token", "jwt"), ("Rol", rol)));
    return controller;
}

static AdminController CrearAdminController(EasyMenuApiClient cliente)
{
    var controller = new AdminController(cliente);
    PrepararController(controller, new TestSession(("Token", "jwt"), ("Rol", "ADMINISTRADOR")));
    return controller;
}

static MesasController CrearMesasController(
    ReservasApiClient cliente,
    string rol = "ADMINISTRADOR")
{
    var controller = new MesasController(cliente);
    PrepararController(controller, new TestSession(("Token", "jwt"), ("Rol", rol)));
    return controller;
}

static ReservasController CrearReservasController(
    ReservasApiClient cliente,
    string rol = "ADMINISTRADOR") =>
    CrearReservasControllerConSesion(
        cliente,
        new TestSession(("Token", "jwt"), ("Rol", rol)));

static ReservasController CrearReservasControllerConSesion(
    ReservasApiClient cliente,
    ISession session)
{
    var controller = new ReservasController(cliente);
    PrepararController(controller, session);
    return controller;
}

static ReservaFormularioViewModel ReservaFormularioValido()
{
    return new ReservaFormularioViewModel
    {
        NombreCliente = "Ana Pérez",
        Telefono = "5551234",
        FechaReserva = DateOnly.FromDateTime(DateTime.Today).AddDays(3),
        HoraReserva = new TimeOnly(19, 30),
        CantidadPersonas = 3,
        MesaId = 12,
        Observaciones = "Silla infantil"
    };
}

static string JsonReserva(DateOnly? fecha = null, string estado = "PENDIENTE") =>
    JsonSerializer.Serialize(new
    {
        id = 42,
        nombreCliente = "Ana Pérez",
        telefono = "5551234",
        fechaReserva = fecha ?? DateOnly.FromDateTime(DateTime.Today).AddDays(3),
        horaReserva = new TimeOnly(19, 30),
        cantidadPersonas = 3,
        mesaId = 12,
        numeroMesa = 8,
        estado,
        observaciones = "Silla infantil",
        fechaCreacion = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
    });

static string JsonMesas() => """
    [{"id":12,"numero":8,"capacidad":4,"activa":true,"fechaCreacion":"2026-01-02T03:04:05"}]
    """;

static void AgregarValidaciones(Controller controller, object modelo)
{
    var validaciones = new List<ValidationResult>();
    Validator.TryValidateObject(
        modelo,
        new ValidationContext(modelo),
        validaciones,
        validateAllProperties: true);
    foreach (var validacion in validaciones)
    {
        foreach (var miembro in validacion.MemberNames)
        {
            controller.ModelState.AddModelError(miembro, validacion.ErrorMessage!);
        }
    }
}

static void PrepararController(Controller controller, ISession session)
{
    controller.ControllerContext = new ControllerContext
    {
        HttpContext = new DefaultHttpContext { Session = session }
    };
    controller.ViewData = new ViewDataDictionary(
        new EmptyModelMetadataProvider(),
        controller.ModelState);
    controller.TempData = new TempDataDictionary(controller.HttpContext, new TestTempDataProvider());
}

static ActionExecutingContext CrearFiltroContexto(Controller controller, ISession session)
{
    var httpContext = new DefaultHttpContext { Session = session };
    var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
    return new ActionExecutingContext(
        actionContext,
        [],
        new Dictionary<string, object?>(),
        controller);
}

static HttpResponseMessage JsonResponse(HttpStatusCode status, string json)
{
    return new HttpResponseMessage(status)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json")
    };
}

static void Verificar(bool condicion, string mensaje)
{
    if (!condicion)
    {
        throw new InvalidOperationException(mensaje);
    }
}

sealed class StubHttpMessageHandler(
    Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken) => responder(request, cancellationToken);
}

sealed class TestSession(params (string Clave, string Valor)[] valores) : ISession
{
    private readonly Dictionary<string, byte[]> datos = valores.ToDictionary(
        valor => valor.Clave,
        valor => Encoding.UTF8.GetBytes(valor.Valor));

    public bool IsAvailable => true;
    public string Id => "prueba";
    public IEnumerable<string> Keys => datos.Keys;
    public void Clear() => datos.Clear();
    public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public void Remove(string key) => datos.Remove(key);
    public void Set(string key, byte[] value) => datos[key] = value;

    public bool TryGetValue(string key, [NotNullWhen(true)] out byte[]? value)
    {
        var encontrado = datos.TryGetValue(key, out var valor);
        value = valor;
        return encontrado;
    }
}

sealed class TestTempDataProvider : ITempDataProvider
{
    public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

    public void SaveTempData(HttpContext context, IDictionary<string, object> values)
    {
    }
}
