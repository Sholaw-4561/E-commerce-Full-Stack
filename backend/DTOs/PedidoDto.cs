namespace E_Commerce_Full_Stack_main.Dtos;
using System.ComponentModel.DataAnnotations;
using E_Commerce_Full_Stack_main.Constantes;

public class CrearPedidoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "La dirección es obligatoria")]
    public int DireccionId { get; set; }
    [Required(ErrorMessage = "El método de pago es obligatorio")]
    [AllowedValues(MetodosPago.Tarjeta, MetodosPago.Transferencia, MetodosPago.ContraEntrega,
        ErrorMessage = "El método de pago no es válido")]
    public string MetodoPago { get; set; } = "";
}

public class CambiarEstadoPedidoDto
{
    [Required(ErrorMessage = "El estado es obligatorio")]
    public string Estado { get; set; } = "";
}