# EasyMenu Web

Panel administrativo para el personal del restaurante. La aplicación es ASP.NET Core MVC y consulta los servicios desde el servidor; el navegador no llama directamente a ninguna API.

## Tecnologías

- .NET 10 / ASP.NET Core MVC, C# con nullable reference types.
- Compilación Razor clásica (`UseRazorSourceGenerator=false`) para evitar fallos reproducibles del source generator con el SDK 10.0.403; no cambia el comportamiento en ejecución.
- Razor, Bootstrap 5.3.3 estático, jQuery 3.7.1 y jQuery Validation.
- Sesión de servidor para el JWT y el rol de EasyMenu_API.
- `HttpClient` tipado para EasyMenu_API y Reservas_API.
- No hay paquetes NuGet directos declarados en `EasyMenu.Web.csproj`.

## Requisitos

- .NET SDK 10.
- EasyMenu_API accesible para autenticación, pedidos, pagos, productos, personal y resumen.
- Para mesas y reservaciones: Reservas_API accesible y una clave de servicio válida.
- En producción: HTTPS con certificado válido. No deshabilitar la validación TLS.

## Configuración

`ApiBaseUrl` se define en `appsettings.json` y puede sobrescribirse mediante configuración de ASP.NET Core. El valor predeterminado actual es `https://easymenu-api-1nce.onrender.com/api`. El cliente de esta API usa un timeout de 90 segundos.

Reservas_API se configura en el servidor mediante variables de entorno:

| Variable | Obligatoria | Descripción |
| --- | --- | --- |
| `ReservasApi__BaseUrl` | Sí en producción | URL HTTPS de la raíz de Reservas_API, sin `/api` al final. |
| `ReservasApi__ServiceApiKey` | Sí en producción | `X-Reservas-Service-Key`; mínimo 32 bytes UTF-8. Solo se envía de Web al servidor de Reservas. |
| `ApiBaseUrl` | No | Sobrescribe `ApiBaseUrl` para EasyMenu_API. |
| `Session__IdleTimeoutMinutes` | No | Tiempo de inactividad de sesión; valor predeterminado: 30 minutos. |
| `ASPNETCORE_ENVIRONMENT` | Recomendado | Usar `Production` en despliegues. |

Ejemplo local con User Secrets (no guardar la clave en Git):

```sh
dotnet user-secrets set "ReservasApi:BaseUrl" "https://reservas.example"
dotnet user-secrets set "ReservasApi:ServiceApiKey" "<clave-de-desarrollo-de-32-bytes-o-mas>"
dotnet user-secrets set "ApiBaseUrl" "https://easymenu-api-test.example/api"
```

Para probar ambas integraciones, sustituir las URL de ejemplo por instancias de prueba independientes: `ApiBaseUrl` termina en `/api`; `ReservasApi:BaseUrl` es el origen de Reservas_API sin `/api`. Usar una clave de servicio emitida para esa instancia y no registrar datos de prueba en producción. En producción, configurar esos valores como secretos/variables del proveedor de despliegue. No introducir el JWT ni la clave de servicio en HTML, JavaScript, almacenamiento del navegador, logs o archivos versionados. En producción, Web exige la configuración válida de Reservas_API y rechaza URLs HTTP; en Desarrollo solo permite HTTP para loopback. La clave no se devuelve al cliente.

## Restaurar, compilar, probar y publicar

```sh
dotnet restore EasyMenu.Web.csproj
dotnet build EasyMenu.Web.csproj
dotnet run --project EasyMenu.Web.csproj
dotnet run --project Tests/RegressionTests/RegressionTests.csproj
dotnet publish EasyMenu.Web.csproj -c Release -o ./publish
```

`Tests/RegressionTests` es actualmente un ejecutable de regresión propio, no tiene un adaptador de pruebas de `dotnet test`. Por eso `dotnet test Tests/RegressionTests/RegressionTests.csproj` puede terminar correctamente sin ejecutar sus casos; ejecutar `dotnet run --project Tests/RegressionTests/RegressionTests.csproj` para correrlos. Las pruebas usan manejadores HTTP simulados, no crean datos en producción ni sustituyen pruebas reales de integración.

Publicar el directorio generado por `dotnet publish` en un host compatible con ASP.NET Core 10, establecer las variables anteriores, habilitar HTTPS y revisar los logs de inicio. No hay un manifiesto de despliegue específico de proveedor en este repositorio.

## Funcionalidades disponibles

- Inicio/cierre de sesión, autorización por rol en el servidor y expiración por inactividad; el JWT permanece en la sesión del servidor.
- Productos: listado, creación, edición, cambio de disponibilidad y eliminación lógica a través de EasyMenu_API.
- Personal: listado, creación de usuarios CAJERO/COCINA y desactivación.
- Pedidos: consulta administrativa, cancelación cuando se presenta el estado permitido por la interfaz, cobro en Caja, avance de estados en Cocina y reporte de producto faltante desde Cocina y Administración.
- HU-13: Cocina o Administración selecciona un detalle real del pedido y solicita un reembolso completo con motivo. Caja y Administración recuperan las solicitudes pendientes desde `GET /api/pagos`; la resolución reutiliza el reembolso completo existente y conserva el historial que devuelve la API.
- Resumen de ventas por fecha; la fecha inicial se calcula en `America/El_Salvador`.
- Mesas: consulta para los tres roles, alta/edición/activación/desactivación administrativa.
- Reservas: consulta por fecha, detalle, alta/edición/cancelación, confirmación y reactivación de CANCELADA a PENDIENTE/CONFIRMADA cuando la API confirme disponibilidad. ATENDIDA es final y no se edita. Cocina no recibe nombre, teléfono ni observaciones libres. La clave de servicio se agrega solo a las solicitudes de servidor a servidor.

No se presenta una edición/reactivación/restablecimiento de contraseña de usuarios porque la API informada no ofrece esas operaciones. La implementación HU-13 se basa en los DTO y rutas de EasyMenu_API verificados en el commit `a9407e6ae4ac163eea53454d202e076775fe2aab`; ver [contratos pendientes](docs/contratos-pendientes.md) para el detalle.

## Roles

| Rol | Acceso actual |
| --- | --- |
| ADMINISTRADOR | Administración, productos, personal, pedidos, resumen, Caja/pagos/reembolsos, Cocina, mesas y gestión de reservas; puede solicitar/resolver reembolsos y marcar reservas atendidas. |
| CAJERO | Caja, cobros y resolución de reembolsos; consulta mesas/reservas y puede crear/editar/confirmar/cancelar reservas. |
| COCINA | Tablero y avance de pedidos; reporta productos faltantes en pedidos elegibles; consulta mesas y una vista de reservas sin nombre ni teléfono del cliente. No tiene acceso a Caja, pagos ni cobros. |

Las acciones administrativas tienen filtros de rol en controladores, no dependen solamente de ocultar botones. Las operaciones POST incluyen antifalsificación. Una respuesta 401/403 de EasyMenu_API invalida la sesión Web y redirige al login. Una respuesta 429 se informa sin reintentar automáticamente.

## Integraciones y límites conocidos

- EasyMenu_API: URL predeterminada en `ApiBaseUrl`; las rutas autenticadas reciben `Authorization: Bearer` desde el servidor.
- Reservas_API: contrato y DTO verificados en `integracion/pruebas` (`ecee676`): `GET/POST/PUT /api/Mesas`, `GET/POST/PUT /api/Reservas`, `GET /api/Reservas/fecha/{fecha}` y `PATCH /api/Reservas/{id}/estado`, con `X-Reservas-Service-Key`. Web procesa `ValidationProblemDetails`, errores de negocio y HTTP 409.
- Los conflictos HTTP 409 de Reservas se conservan y presentan. La API sigue siendo autoridad para capacidad y restricciones de mesas/reservas.
- No existe duración ni validación completa de solapamientos: Reservas_API compara mesa, fecha y hora exactas. ATENDIDA es inmutable; CANCELADA puede reactivarse a PENDIENTE o CONFIRMADA solo si la API confirma disponibilidad. Web no simula disponibilidad.
- El resumen envía `yyyy-MM-dd` como fecha comercial, sin desplazamiento horario. La zona horaria usada por la persistencia y agregación de EasyMenu_API sigue pendiente; ver [contratos pendientes](docs/contratos-pendientes.md).
- No se ejecutan pruebas contra APIs reales desde este README; nunca crear datos de prueba en producción.

## Solución de problemas

- **Reservas no configurada:** definir `ReservasApi__BaseUrl` y `ReservasApi__ServiceApiKey` en el entorno del servidor. No poner la clave en archivos públicos.
- **401/403 al usar una función:** volver a iniciar sesión y confirmar que el rol tenga permiso en la API.
- **429:** esperar antes de repetir la operación; Web no reintenta cobros, reembolsos ni escrituras.
- HU-13: si no se puede confirmar la respuesta de una solicitud o reembolso, Web vuelve a consultar el pedido o pago; no declara éxito basándose solo en un timeout o en un error del servidor.
- **Conflicto 409 en mesas/reservas:** refrescar el listado; la API aplica las restricciones vigentes y el mensaje de negocio se muestra en Web.
- **API gratuita tarda en responder:** EasyMenu_API y Reservas_API tienen timeout de 90 segundos y la interfaz muestra estados de carga.
- **Resumen cambia de fecha cerca de medianoche:** Web elige la fecha en `America/El_Salvador`; validar la misma convención en la zona horaria de datos de EasyMenu_API.

## Inventario de pantallas

El inventario detallado por pantalla, acción, ruta MVC y rol está en [docs/inventario-pantallas.md](docs/inventario-pantallas.md).

### Capturas para el manual de usuario

Tomar las capturas en un entorno de prueba, sin datos personales reales:

1. Tablero de Cocina, en escritorio y teléfono, con el formulario «Reportar producto faltante»: producto y cantidad seleccionables, motivo y confirmación de reembolso completo.
2. Administración > Pedidos, detalle de un pedido elegible con el mismo formulario y estado visible.
3. Bandeja de solicitudes en Caja y Administración, mostrando código de pedido, producto, motivo, responsable, fecha, importe total y ambos estados.
4. Confirmación previa de resolución que advierte la devolución total/manual; después, el pago reembolsado y el historial de la solicitud/resolución consultado por el código del pedido.
5. Bandeja en vista de teléfono o tablet, verificando el desplazamiento horizontal de la tabla y los controles utilizables.

No presentar una devolución bancaria automática: el personal realiza la devolución por el medio correspondiente y Web registra el resultado confirmado por la API.
