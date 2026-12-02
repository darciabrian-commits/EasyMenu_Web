# Inventario de pantallas y acciones por rol

Las rutas usan el enrutamiento MVC convencional `/{Controller}/{Action}/{id?}`. Los formularios de escritura son POST y requieren antifalsificación. Los roles indicados son permisos efectivos de controlador/acción, además de la visibilidad de la interfaz.

| Pantalla | Rutas/acciones principales | ADMINISTRADOR | CAJERO | COCINA |
| --- | --- | --- | --- | --- |
| Inicio de sesión | `GET/POST /Account/Login` | Sí | Sí | Sí |
| Cierre de sesión | `POST /Account/Logout` | Sí | Sí | Sí |
| Inicio administrativo | `GET /Admin/Index` | Sí | — | — |
| Productos | `GET /Admin/Productos`, `ListaProductos`, `NuevoProducto`, `EditarProducto/{id}`, `GuardarProducto`, `CambiarDisponibilidad`, `EliminarProducto` | Consultar y modificar | — | — |
| Personal | `GET /Admin/Personal`, `ListaPersonal`, `DetalleUsuario`, `NuevoUsuario`; `POST CrearUsuario`, `DesactivarUsuario` | Consultar, crear CAJERO/COCINA, desactivar | — | — |
| Pedidos administrativos | `GET /Admin/Pedidos`, `ListaPedidos`, `DetallePedido/{id}`; `POST CancelarPedido` | Consultar y cancelar según estado disponible | — | — |
| Resumen de ventas | `GET /Admin/ResumenVentas`, `ConsultaResumenVentas?fecha=yyyy-MM-dd` | Consultar por fecha | — | — |
| Caja | `GET /Caja/Index`, `PedidosPorCobrar`, `Pedido?codigoCorto=...`; `POST Cobrar`, `Reembolsar` | Consultar, cobrar, reembolsar | Consultar, cobrar, reembolsar | — |
| Cocina | `GET /Cocina/Index`, `Tablero`; `POST CambiarEstado` | Consultar y avanzar pedidos | — | Consultar y avanzar pedidos |
| Mesas | `GET /Mesas/Index`, `ListaMesas`, `Detalle/{id}`; `GET/POST Crear`, `GET/POST Editar/{id}`, `POST CambiarEstado` | Consultar y administrar | Consultar | Consultar |
| Reservas | `GET /Reservas/Index`, `Lista?fecha=...`, `Detalle/{id}` | Consultar y ver datos del cliente | Consultar y ver datos del cliente | Consultar sin nombre ni teléfono |
| Crear/editar reservas | `GET/POST /Reservas/Crear`, `GET/POST /Reservas/Editar/{id}` | Sí | Sí | — |
| Cambiar estado/cancelar/reactivar reserva | `POST /Reservas/CambiarEstado`, `Cancelar` | Confirmar/cancelar/reactivar cancelada | Confirmar/cancelar/reactivar cancelada | — |
| Atender reserva | `POST /Reservas/Atender` | Sí | — | — |

## Flujos visibles

- **Productos:** listado, alta, edición, disponibilidad y eliminación lógica. La API decide errores de negocio y unicidad.
- **Personal:** listado con estado activo, alta de CAJERO/COCINA y desactivación. No hay edición, reactivación ni restablecimiento de contraseña.
- **Pedidos/Caja:** búsqueda por código sin restringir longitud en Web (compatible con códigos históricos de 6 y nuevos de 10 caracteres); se consulta pedido/pago antes de autorizar un cobro. Efectivo requiere monto recibido; tarjeta y transferencia no.
- **Pagos:** Caja permite reembolso completo de un pago completado con motivo de hasta 255 caracteres. No hay reembolso parcial ni devolución bancaria automática.
- **Cocina:** los botones solo permiten `RECIBIDO → EN_PREPARACION → LISTO → ENTREGADO`; la API valida el estado actual y rechaza saltos.
- **Reservas:** el filtro soportado es fecha. El contrato no describe búsqueda por texto/código. CAJERO/ADMINISTRADOR pueden confirmar o cancelar según estado, y reactivar CANCELADA a PENDIENTE o CONFIRMADA; solo ADMINISTRADOR puede marcar ATENDIDA. ATENDIDA es final y no se edita. La reactivación depende de la disponibilidad que confirme Reservas_API (HTTP 409 se muestra, sin reglas locales de solapamiento).
- **Privacidad de Cocina:** puede consultar fecha, hora, mesa, aforo y estado. Nombre, teléfono y observaciones de texto libre se eliminan del modelo del servidor antes de renderizar lista y detalle; no se entregan en la vista ni en atributos HTML.
- **Contrato de Reservas verificado:** rama `integracion/pruebas`, commit `ecee676`. Reservas requiere la clave de servicio en cada endpoint. El contrato considera teléfono y número de mesa opcionales en la respuesta; la creación permite teléfono opcional. `fechaCreacion` es `DateTime` sin offset.

## Revisión pendiente del equipo

- Confirmar qué acciones/roles corresponden formalmente a HU-13; no se halló documento histórico de esa historia en el repositorio ni en su historial local.
- Confirmar el flujo autorizado para solicitud y decisión de reembolso HU-13.
- Confirmar si el manual necesita búsqueda de reservas por nombre/teléfono además del filtro por fecha.
