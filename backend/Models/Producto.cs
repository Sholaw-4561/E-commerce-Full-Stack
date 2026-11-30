namespace E_Commerce_Full_Stack_main.Models;

public class Producto
{
    public int Id {get; set;}
    public string Nombre {get; set;} = "";
    public string Descripcion {get; set;} = "";
    public decimal Precio {get; set;}
    public int Stock {get; set;}
    public string? ImagenUrl {get; set;}
    public int CategoriaId {get; set;}
    public bool Activo {get; set;}
    public DateTime FechaAlta {get; set;}

    public Categoria Categoria { get; set; } = null!;
    public List<DetalleCarrito> DetallesCarrito { get; set; } = new();
    public List<DetallePedido> DetallesPedido { get; set; } = new();
}