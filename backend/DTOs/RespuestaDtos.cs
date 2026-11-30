namespace E_Commerce_Full_Stack_main.Dtos;

public class CategoriaRespuestaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public bool Activa { get; set; }
}

public class ProductoRespuestaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string? ImagenUrl { get; set; }
    public int CategoriaId { get; set; }
    public string CategoriaNombre { get; set; } = "";
    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }
}

public class DireccionRespuestaDto
{
    public int Id { get; set; }
    public string Calle { get; set; } = "";
    public string NumeroExterior { get; set; } = "";
    public string? NumeroInterior { get; set; }
    public string Colonia { get; set; } = "";
    public string Ciudad { get; set; } = "";
    public string Estado { get; set; } = "";
    public string CodigoPostal { get; set; } = "";
    public string? Referencias { get; set; }
    public bool Predeterminada { get; set; }
}

public class CarritoItemRespuestaDto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string Nombre { get; set; } = "";
    public string? ImagenUrl { get; set; }
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
    public int StockDisponible { get; set; }
}

public class CarritoRespuestaDto
{
    public List<CarritoItemRespuestaDto> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }
}

public class PedidoDetalleRespuestaDto
{
    public int ProductoId { get; set; }
    public string Nombre { get; set; } = "";
    public string? ImagenUrl { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class PedidoDireccionRespuestaDto
{
    public int Id { get; set; }
    public string Calle { get; set; } = "";
    public string NumeroExterior { get; set; } = "";
    public string? NumeroInterior { get; set; }
    public string Colonia { get; set; } = "";
    public string Ciudad { get; set; } = "";
    public string Estado { get; set; } = "";
    public string CodigoPostal { get; set; } = "";
    public string? Referencias { get; set; }
}

public class PedidoRespuestaDto
{
    public int Id { get; set; }
    public string Folio { get; set; } = "";
    public DateTime Fecha { get; set; }
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }
    public string MetodoPago { get; set; } = "";
    public string Estado { get; set; } = "";
    public PedidoDireccionRespuestaDto Direccion { get; set; } = new();
    public List<PedidoDetalleRespuestaDto> Detalles { get; set; } = new();
}

public class PedidoClienteRespuestaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Email { get; set; } = "";
}

public class PedidoAdminRespuestaDto : PedidoRespuestaDto
{
    public PedidoClienteRespuestaDto Cliente { get; set; } = new();
}

public class ProductoStockBajoRespuestaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public int Stock { get; set; }
}

public class ResumenAdminRespuestaDto
{
    public int TotalPedidos { get; set; }
    public decimal VentasTotales { get; set; }
    public List<ProductoStockBajoRespuestaDto> ProductosStockBajo { get; set; } = new();
}
