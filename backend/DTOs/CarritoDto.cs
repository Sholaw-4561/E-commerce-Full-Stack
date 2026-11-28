namespace E_Commerce_Full_Stack_main.Dtos;

public class AgregarItemCarritoDto
{
    public int UsuarioId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
}

public class ActualizarCantidadCarritoDto
{
    public int UsuarioId { get; set; }
    public int Cantidad { get; set; }
}