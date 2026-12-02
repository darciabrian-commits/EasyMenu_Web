# Inventario de pantallas y acciones por rol

Las rutas usan el enrutamiento MVC convencional `/{Controller}/{Action}/{id?}`. Los formularios de escritura son POST y requieren antifalsificación. Los roles indicados son permisos efectivos de controlador/acción, además de la visibilidad de la interfaz.

| Pantalla | Rutas/acciones principales | ADMINISTRADOR | CAJERO | COCINA |
| --- | --- | --- | --- | --- |
| Inicio de sesión | `GET/POST /Account/Login` | Sí | Sí | Sí |
| Cierre de sesión | `POST /Account/Logout` | Sí | Sí | Sí |
| Inicio administrativo | `GET /Admin/Index` | Sí | — | — |
| Productos | `GET /Admin/Productos`, `ListaProductos`, `NuevoProducto`, `EditarProducto/{id}`, `GuardarProducto`, `CambiarDisponibilidad`, `EliminarProducto` | Consultar y modificar | — | — |
| Personal | `GET /Admin/Personal`, `ListaPersonal`, `DetalleUsuario`, `NuevoUsuario`; `POST CrearUsuario`, `DesactivarUsuario` | Consultar, crear CAJERO/COCINA, desactivar | — | — |
| Pedidos administrativos | `GET /Admin/Pedidos`, `ListaPedidos`, `DetallePedido/{id}`; `POST CancelarPedido`; bandeja `GET /Caja/SolicitudesReembolso`; reporte `POST /Cocina/SolicitarReembolso`; resolución `POST /Caja/Reembolsar` | Consultar/cancelar según estado, reportar faltante y resolver reembolso completo | — | — |
| Resumen de ventas | `GET /Admin/ResumenVentas`, `ConsultaResumenVentas?fecha=yyyy-MM-dd` | Consultar por fecha | — | — |
| Caja | `GET /Caja/Index`, `PedidosPorCobrar`, `Pedido?codigoCorto=...`, `SolicitudesReembolso`; `POST Cobrar`, `Reembolsar` | Consultar, cobrar, consultar solicitudes y resolver reembolso completo | Consultar, cobrar, consultar solicitudes y resolver reembolso completo | — |
| Cocina | `GET /Cocina/Index`, `Tablero`; `POST CambiarEstado`, `SolicitarReembolso` | Consultar, avanzar pedidos y reportar faltantes | — | Consultar, avanzar pedidos y reportar faltantes |
| Mesas | `GET /Mesas/Index`, `ListaMesas`, `Detalle/{id}`; `GET/POST Crear`, `GET/POST Editar/{id}`, `POST CambiarEstado` | Consultar y administrar | Consultar | Consultar |
| Reservas | `GET /Reservas/Index`, `Lista?fecha=...`, `Detalle/{id}` | Consultar y ver datos del cliente | Consultar y ver datos del cliente | Consultar sin nombre ni teléfono |
| Crear/editar reservas | `GET/POST /Reservas/Crear`, `GET/POST /Reservas/Editar/{id}` | Sí | Sí | — |
| Cambiar estado/cancelar/reactivar reserva | `POST /Reservas/CambiarEstado`, `Cancelar` | Confirmar/cancelar/reactivar cancelada | Confirmar/cancelar/reactivar cancelada | — |
| Atender reserva | `POST /Reservas/Atender` | Sí | — | — |

## Flujos visibles

- **Productos:** listado, alta, edición, disponibilidad y eliminación lógica. La API decide errores de negocio y unicidad.
- **Personal:** listado con estado activo, alta de CAJERO/COCINA y desactivación. No hay edición, reactivación ni restablecimiento de contraseña.
- **Pedidos/Caja:** búsqueda por código sin restringir longitud en Web (compatible con códigos históricos de 6 y nuevos de 10 caracteres); se consulta pedido/pago antes de autorizar un cobro. Efectivo requiere monto recibido; tarjeta y transferencia no.
- **Solicitudes HU-13:** Cocina/Administración selecciona `detalles[].id` (no `productoId`), informa motivo obligatorio de hasta 255 caracteres y confirma el reembolso total. Solo se ofrecen pedidos `RECIBIDO`, `EN_PREPARACION`, `LISTO` o `ENTREGADO`; los pedidos `PENDIENTE_REEMBOLSO` aparecen sin acciones normales.
- **Bandeja de reembolsos:** Caja/Administración obtiene `GET /api/pagos`, filtra `estadoPedido=PENDIENTE_REEMBOLSO` y consulta el código mediante `GET /api/pedidos/{id}` con JWT. No depende de sesión persistente del navegador; los casos siguen en la API. Se ven producto, motivo, responsable, fecha, total y estados. La resolución requiere confirmación del importe total y registra el reembolso completo por el endpoint existente.
- **Pagos históricos:** los metadatos HU-13 nulos son válidos; las solicitudes y su resolución se mantienen visibles en el historial consultado desde Caja.
- **Cocina:** los botones solo permiten `RECIBIDO → EN_PREPARACION → LISTO → ENTREGADO`; se consulta el estado actual antes de avanzar y la API valida transiciones. Los pedidos entregados se muestran sin botón de avance y sí permiten reportar el faltante conforme al contrato.
- **Reservas:** el filtro soportado es fecha. El contrato no describe búsqueda por texto/código. CAJERO/ADMINISTRADOR pueden confirmar o cancelar según estado, y reactivar CANCELADA a PENDIENTE o CONFIRMADA; solo ADMINISTRADOR puede marcar ATENDIDA. ATENDIDA es final y no se edita. La reactivación depende de la disponibilidad que confirme Reservas_API (HTTP 409 se muestra, sin reglas locales de solapamiento).
- **Privacidad de Cocina:** puede consultar fecha, hora, mesa, aforo y estado. Nombre, teléfono y observaciones de texto libre se eliminan del modelo del servidor antes de renderizar lista y detalle; no se entregan en la vista ni en atributos HTML.
- **Contrato de Reservas verificado:** rama `integracion/pruebas`, commit `ecee676`. Reservas requiere la clave de servicio en cada endpoint. El contrato considera teléfono y número de mesa opcionales en la respuesta; la creación permite teléfono opcional. `fechaCreacion` es `DateTime` sin offset.

## Capturas para el manual de usuario

- Tablero de Cocina en escritorio/teléfono con selección de producto y cantidad, motivo y confirmación de reembolso total.
- Administración > Pedidos con el detalle y el formulario de reporte.
- Caja y Administración con la bandeja pendiente y todos sus datos, más el código consultado de forma autenticada.
- Confirmación de devolución completa/manual y consulta posterior del historial en Caja.
- Vista de teléfono/tablet para revisar la tabla responsiva y la legibilidad de sus controles.

## Pendiente fuera de HU-13

- Confirmar si el manual necesita búsqueda de reservas por nombre o teléfono, además del filtro actual por fecha.
