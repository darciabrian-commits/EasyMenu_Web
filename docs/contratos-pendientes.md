# Contratos pendientes de APIs

Este documento separa el contrato actualmente confirmado de una propuesta para revisión del equipo. Las rutas marcadas como **propuesta** no existen ni se llaman desde EasyMenu_Web. No se implementan como endpoints ficticios.

## HU-13: producto faltante y reembolso

### Confirmado en EasyMenu_Web

- Caja consulta cobros por pedido, muestra métodos/total/estado y permite un reembolso completo de un pago completado.
- La interfaz envía un motivo de hasta 255 caracteres al endpoint existente `PATCH /api/pagos/{id}/reembolsar?motivo=...`.
- Para buscar un pedido por código, Caja usa `GET /api/pedidos` con JWT y filtra el listado administrativo por código corto. No usa `GET /api/pedidos/codigo/{codigoCorto}` para cobrar: esa consulta es pública y puede devolver `id` y `clienteOMesa` como `null`. El cobro requiere un ID interno numérico y una consulta de pago concluyente; si la consulta falla, la vista no ofrece un nuevo cobro.
- Mejora futura para EasyMenu_API: agregar una búsqueda administrativa por código corto, autenticada y limitada a `ADMINISTRADOR`, `CAJERO` y `COCINA`, para no tener que descargar el listado completo. No existe ni se invoca ese endpoint actualmente.
- Solo CAJERO y ADMINISTRADOR tienen acceso al módulo Caja.
- Cocina puede avanzar pedidos por sus estados regulares; no hay una acción de “producto faltante”, formulario HU-13, lista de solicitudes pendientes ni flujo de decisión.
- El Web disponible no contiene una especificación histórica HU-13. Por tanto, Web no puede determinar formalmente quién reporta la falta, qué detalle espera el cajero ni quién autoriza la decisión.
- Según el contexto entregado, `SolicitarReembolsoRequestDTO` está vacío y `PENDIENTE_REEMBOLSO` no está conectado a un flujo. El endpoint de reembolso existente solo describe reembolso completo y no acredita que cierre/cancele un pedido o procese una devolución bancaria.

### Propuesta de contrato para aprobación (no implementada)

Antes de construir HU-13, el equipo de producto/API debe aprobar los roles. Flujo candidato, no confirmado: COCINA registra el faltante y CAJERO o ADMINISTRADOR revisa y decide; al aprobar, se registra el reembolso completo con el endpoint ya existente. Si la historia requiere otros roles, sustituir esta propuesta antes de implementar.

1. **Registrar el faltante** — propuesta: `POST /api/pedidos/{pedidoId}/solicitudes-reembolso`.

   ```json
   {
     "productosFaltantes": [
       { "productoId": 123, "cantidad": 1 }
     ],
     "observaciones": "Detalle opcional"
   }
   ```

   Validación API necesaria: pedido existente y pagado; producto asociado al pedido; cantidad positiva y no superior a la pedida; identidad del usuario obtenida de JWT, no aceptada como identidad libre del navegador. La respuesta debe incluir identificador de solicitud, código de pedido, productos/cantidades, reportante, fecha y estado `PENDIENTE_REEMBOLSO`. No incluir importes parciales ni simular cálculo de devolución.

2. **Consultar solicitudes para caja** — propuesta: `GET /api/solicitudes-reembolso?estado=PENDIENTE_REEMBOLSO`. Restringir a los roles aprobados y devolver la información necesaria para reconocer el pedido y el producto faltante.

3. **Resolver una solicitud** — propuesta: `PATCH /api/solicitudes-reembolso/{id}/resolver`, con decisión y motivo de decisión. La API debe autorizar al rol aprobado, impedir doble resolución y hacer atómica la transición. Al aprobar, relacionar la solicitud con el pago y registrar el reembolso completo usando las reglas del endpoint existente; rechazar no debe reembolsar.

   ```json
   {
     "decision": "APROBAR",
     "motivo": "Producto reportado como faltante"
   }
   ```

   La respuesta debe identificar solicitud y pago, informar los estados finales reales y el motivo. Los estados/códigos exactos, cardinalidad de productos y límites de observaciones requieren definición API. El endpoint existente `PATCH /api/pagos/{id}/reembolsar?motivo=...` no debe alterarse para aparentar esta asociación hasta acordar el contrato.

### Cambios requeridos antes de implementar HU-13

- EasyMenu_API: definir DTO no vacío, persistencia/auditoría, endpoints de registro/listado/resolución, autorización por rol, relación pedido-producto-pago, transiciones de estado y respuesta idempotente para solicitudes duplicadas. Definir explícitamente si resolver una solicitud cancela pedido o solo reembolsa; Web no debe asumirlo.
- EasyMenu_Web: agregar pantalla de registro para el rol autorizado; una bandeja/detalle para CAJERO/ADMINISTRADOR; confirmación de decisión; mensajes de conflicto y refresco del estado solo tras respuesta confirmada.
- La Web debe tratar timeout/5xx de una resolución como resultado ambiguo, consultar el estado de la solicitud antes de permitir reenvío y no duplicar el reembolso.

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
