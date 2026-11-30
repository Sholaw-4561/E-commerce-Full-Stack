namespace E_Commerce_Full_Stack_main.Dtos;
using System.ComponentModel.DataAnnotations;

public class AgregarItemCarritoDto
{
    public int UsuarioId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "El producto es obligatorio")]
    public int ProductoId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1")]
    public int Cantidad { get; set; }
}

public class ActualizarCantidadCarritoDto
{
    public int UsuarioId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1")]
    public int Cantidad { get; set; }
}