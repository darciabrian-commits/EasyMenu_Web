namespace EasyMenu.Web.Models;

public sealed class PedidosPorCobrarViewModel
{
    public List<PedidoCajaViewModel> Pedidos { get; init; } = [];
    public string? Mensaje { get; init; }
}

public sealed class PedidoCajaViewModel
{
    public string Id { get; init; } = string.Empty;
    public string CodigoCorto { get; init; } = string.Empty;
    public string ClienteOMesa { get; init; } = string.Empty;
    public string Estado { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public List<ProductoCajaViewModel> Productos { get; init; } = [];
    public string? Mensaje { get; init; }
    public string? MensajePago { get; init; }
    public PagoCajaViewModel? Pago { get; init; }
    public bool PuedeCobrar { get; init; }
}

public sealed class PagoCajaViewModel
{
    public string Id { get; init; } = string.Empty;
    public string Estado { get; init; } = string.Empty;
    public string EstadoPedido { get; init; } = string.Empty;
    public string MetodoPago { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public decimal? MontoRecibido { get; init; }
    public decimal? Cambio { get; init; }
    public string? MotivoReembolso { get; init; }
    public string? ProductoFaltanteNombre { get; init; }
    public string? MotivoSolicitudReembolso { get; init; }
    public string? SolicitadoPor { get; init; }
    public DateTime? FechaSolicitudReembolso { get; init; }
}

public sealed class SolicitudesReembolsoViewModel
{
    public List<SolicitudReembolsoCajaViewModel> Solicitudes { get; init; } = [];
    public string? Mensaje { get; init; }
}

public sealed class SolicitudReembolsoCajaViewModel
{
    public string PagoId { get; init; } = string.Empty;
    public string PedidoId { get; init; } = string.Empty;
    public string CodigoPedido { get; init; } = string.Empty;
    public string ClienteOMesa { get; init; } = string.Empty;
    public string ProductoFaltante { get; init; } = string.Empty;
    public string MotivoSolicitud { get; init; } = string.Empty;
    public string Responsable { get; init; } = string.Empty;
    public DateTime? FechaSolicitud { get; init; }
    public decimal ImporteTotal { get; init; }
    public string EstadoPedido { get; init; } = string.Empty;
    public string EstadoPago { get; init; } = string.Empty;
    public bool PuedeResolver { get; init; }
}

public sealed class ProductoCajaViewModel
{
    public string Nombre { get; init; } = string.Empty;
    public string Cantidad { get; init; } = string.Empty;
    public decimal Subtotal { get; init; }
}

public sealed class ComprobanteCajaViewModel
{
    public decimal Total { get; init; }
    public string MetodoPago { get; init; } = string.Empty;
    public decimal? MontoRecibido { get; init; }
    public decimal Cambio { get; init; }
}
