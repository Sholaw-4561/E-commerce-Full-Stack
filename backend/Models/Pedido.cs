using System.Data.Common;
using E_Commerce_Full_Stack_main.Constantes;

namespace E_Commerce_Full_Stack_main.Models;

public class Pedido
{
    public int Id {get; set;}
    public string Folio {get; set;} = "";
    public int UsuarioId {get; set;}
    public int DireccionId {get; set;}
    public DateTime Fecha {get; set;}
    public decimal Subtotal {get; set;}
    public decimal CostoEnvio {get; set;}
    public decimal Total {get; set;}
    public string MetodoPago {get; set;} = "";
    public string Estado {get; set;} = EstadosPedido.Pendiente;
    public List<DetallePedido> Detalles {get; set;} = new();

    public Usuario Usuario { get; set; } = null!;
    public Direccion Direccion { get; set; } = null!;
}