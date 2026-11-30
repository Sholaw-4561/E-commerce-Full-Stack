namespace E_Commerce_Full_Stack_main.Models;

public class DetallePedido
{
    public int Id {get; set;}
    public int PedidoId {get; set;}
    public int ProductoId {get; set;}
    public int Cantidad {get; set;}
    public decimal PrecioUnitario {get; set;}
    public decimal Subtotal {get; set;}

    public Pedido Pedido { get; set; } = null!;
    public Producto Producto { get; set; } = null!;
}