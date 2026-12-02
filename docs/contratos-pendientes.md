# Contratos pendientes de APIs

Este documento conserva únicamente aspectos de integración aún no verificados o fuera del alcance implementado. HU-13 se verificó contra EasyMenu_API en el commit `a9407e6ae4ac163eea53454d202e076775fe2aab`; no se usa el backend desplegado en Render como fuente de ese contrato.

## HU-13: contrato confirmado e integrado

- **Pedidos:** `GET /api/pedidos` y `GET /api/pedidos/{id}` devuelven `id`, `codigoCorto`, `clienteOMesa`, `estado`, `total`, `fechaHora` y `detalles`. Cada detalle usa `id`, `productoId`, `productoNombre`, `cantidad`, `precioUnitario`, `subtotal` y `notas`. Para la solicitud se envía `detalles[].id` como `detallePedidoId`; no se envía `productoId`.
- **Solicitud:** `POST /api/pedidos/{pedidoId}/solicitar-reembolso`, JWT y roles `COCINA` o `ADMINISTRADOR`. El JSON es `{ "detallePedidoId": 81, "motivo": "Producto agotado" }`. La respuesta contiene `pedidoId`, `detallePedidoId`, `estadoPedido`, `estadoPago`, `motivo`, `solicitadoPor` y `fechaSolicitud`.
- **Elegibilidad/idempotencia:** pedido en `RECIBIDO`, `EN_PREPARACION`, `LISTO` o `ENTREGADO` y pago `COMPLETADO`. La API permite una solicitud por pedido, mantiene el pago completado y pasa el pedido a `PENDIENTE_REEMBOLSO`.
- **Bandeja:** `GET /api/pagos`, JWT y roles `CAJERO` o `ADMINISTRADOR`. Web filtra `estadoPedido=PENDIENTE_REEMBOLSO`; los campos del `PagoDTO` usados son `id`, `pedidoId`, `clienteOMesa`, `montoTotal`, `estado`, `estadoPedido`, `fechaHora`, `motivoReembolso`, `detalleFaltanteId`, `productoFaltanteId`, `productoFaltanteNombre`, `motivoSolicitudReembolso`, `solicitadoPor` y `fechaSolicitudReembolso`. Los metadatos HU-13 pueden ser `null` en pagos históricos.
- **Consulta del pago:** `GET /api/pagos/{pagoId}` se usa para comprobar el estado antes/después de resolver; `GET /api/pagos/pedido/{pedidoId}` se usa para mostrar el pago y su historial al consultar un pedido desde Caja.
- **Código de pedido:** no está en `PagoDTO`; Caja/Administración lo obtiene mediante `GET /api/pedidos/{pedidoId}` autenticado.
- **Resolución:** `PATCH /api/pagos/{pagoId}/reembolsar?motivo=...`, JWT y roles `CAJERO` o `ADMINISTRADOR`. La API devuelve `PagoDTO`; solo se presenta como resuelto cuando `estado` y `estadoPedido` confirman `REEMBOLSADO`. La persona realiza la devolución por el medio de pago correspondiente; Web no inicia una devolución bancaria.
- **Errores y ambigüedad:** solicitudes y reembolsos no se reintentan automáticamente. Ante conexión, timeout, 5xx o respuesta ilegible tras un POST/PATCH, Web consulta el pedido o el pago antes de aceptar otra operación. `400`, `404`, `409` y `429` conservan su tratamiento; `401/403` llevan al login con aviso.
- **Pruebas Web:** los fixtures usan los DTO del commit API indicado y cubren IDs, motivos, roles, duplicados, recuperación desde la API, metadatos históricos nulos, resolución y resultados ambiguos. No se crean datos de prueba contra producción.

No queda pendiente en EasyMenu_Web la integración de las rutas y campos HU-13 anteriores.

Sigue como mejora futura, fuera de HU-13, una búsqueda autenticada de pedidos por código corto para no descargar el listado completo en Caja. Web conserva el flujo existente de `GET /api/pedidos` y filtra el código localmente; no se ha agregado una ruta ficticia.

## Zona horaria del resumen y fechas de pedidos

### Situación actual en Web

- La fecha inicial del resumen se calcula en `America/El_Salvador`.
- Web envía al resumen `yyyy-MM-dd` como fecha de negocio, sin offset. No transforma la fecha a UTC en la consulta.
- Para fechas de pedido, Web interpreta los textos recibidos como UTC y los convierte a `America/El_Salvador`. Esto solo es correcto si la API devuelve instantes UTC (idealmente `Z` o `+00:00`).
- No se puede verificar la zona almacenada por EasyMenu_API desde este repositorio. Si la API persiste hora local sin offset, Web podría desplazar la hora al presentarla y los límites diarios del resumen podrían diferir.

### Propuesta consistente para ambos componentes

- Persistir y transportar instantes como UTC; preferir `datetimeoffset` en SQL Server o `datetime2` documentado como UTC. Serializar timestamps ISO-8601 con `Z`/offset (`DateTimeOffset` en DTO).
- Convertir instantes a `America/El_Salvador` solo al presentar en Web.
- Definir el parámetro `fecha` del resumen como **fecha comercial de El Salvador** (`yyyy-MM-dd`). La API debe convertir el inicio de ese día y el inicio del día siguiente en `America/El_Salvador` a UTC y consultar el rango semiabierto `[inicio, fin)`, sin depender de la zona local del host/SQL Server.
- Documentar el contrato en EasyMenu_API y probar explícitamente registros alrededor de medianoche UTC/local; no cambiar datos persistidos sin un análisis de migración.

## Reservas_API

Se verificó en modo de solo lectura el contrato y los DTO de `integracion/pruebas` en el commit `ecee676` de EasyMenu_Reservas_API.

- Rutas consumidas: mesas `GET /api/Mesas`, `GET /api/Mesas/{id}`, `POST /api/Mesas`, `PUT /api/Mesas/{id}`; reservas `GET /api/Reservas`, `GET /api/Reservas/{id}`, `GET /api/Reservas/fecha/{fecha}`, `POST /api/Reservas`, `PUT /api/Reservas/{id}`, `PATCH /api/Reservas/{id}/estado`. El cambio de estado envía `{ "estado": "..." }`.
- Todas requieren `X-Reservas-Service-Key`; Web lo agrega solo en llamadas servidor a servidor. La clave es global al servicio, no reemplaza la autorización Web por rol.
- Mesa: alta requiere `numero` y `capacidad`; actualización también requiere `activa`. Reserva: nombre hasta 120 caracteres; teléfono opcional hasta 30; `fechaReserva` es fecha `yyyy-MM-dd`; `horaReserva` es hora local; aforo positivo; `mesaId`; observaciones opcionales hasta 300.
- En respuestas, teléfono y `numeroMesa` pueden ser nulos. `fechaCreacion` es `DateTime` sin contrato de offset, por lo que Web lo conserva como `DateTime` y no lo convierte a UTC.
- Errores de validación de modelo usan `ValidationProblemDetails` (`errors`); los errores de negocio y 404/409 incluyen `mensaje`. Los conflictos por desactivación incompatible o reducción de capacidad no permitida son HTTP 409.
- La API rechaza desactivar mesas con reservas futuras incompatibles y reducir capacidad bajo el aforo reservado. Web muestra el mensaje de conflicto y no simula esas decisiones.
- `ATENDIDA` es final e inmutable. `CANCELADA` puede volver a `PENDIENTE` o `CONFIRMADA` si la API confirma disponibilidad; no puede pasar directamente a `ATENDIDA`. La interfaz ofrece esas dos reactivaciones. No se ofrece edición de `ATENDIDA`.
- La disponibilidad contrasta mesa, fecha y hora exactas. No se agrega duración ni una regla completa de solapamiento. Las reglas de disponibilidad y conflictos siguen siendo autoridad de la API.
- La fecha y hora de una reservación son valores de calendario local de `America/El_Salvador`, no instantes UTC. Web compara fechas futuras con esa zona y envía la fecha como `yyyy-MM-dd`, sin offset.

Para ejecutar contra instancias de prueba, configurar `ApiBaseUrl` con la raíz `/api` de EasyMenu_API de prueba y `ReservasApi__BaseUrl` con la raíz HTTPS de Reservas_API de prueba (sin `/api` final), además de `ReservasApi__ServiceApiKey` emitida para ese entorno. No utilizar la URL de producción para pruebas de escritura ni registrar datos de prueba allí. La documentación de ejecución está en [README.md](../README.md).

No queda un campo obligatorio del contrato de las rutas usadas por Web pendiente de verificar. Siguen fuera del contrato la duración de reservas y el solapamiento por intervalos.
