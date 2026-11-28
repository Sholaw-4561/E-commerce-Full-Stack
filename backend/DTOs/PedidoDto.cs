namespace E_Commerce_Full_Stack_main.Dtos;

public class CrearPedidoDto
{
    public int UsuarioId { get; set; }
    public int DireccionId { get; set; }
    public string MetodoPago { get; set; } = "";
}

public class CambiarEstadoPedidoDto
{
    public string NuevoEstado { get; set; } = "";
}