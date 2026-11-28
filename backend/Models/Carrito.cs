namespace E_Commerce_Full_Stack_main.Models;

public class Carrito
{
    public int Id {get; set;}
    public int UsuarioId {get; set;}
    public DateTime FechaActualizacion {get; set;}
    public List<DetalleCarrito> Detalles {get; set;} = new();
}