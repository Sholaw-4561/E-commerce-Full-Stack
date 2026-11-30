namespace E_Commerce_Full_Stack_main.Models;

public class DetalleCarrito
{
    public int Id {get; set;}
    public int CarritoId {get; set;}
    public int ProductoId {get; set;}
    public int Cantidad {get; set;}

    public Carrito Carrito { get; set; } = null!;
    public Producto Producto { get; set; } = null!;
}