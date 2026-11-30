using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Full_Stack_main.Dtos;

public class CategoriaDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 60 caracteres")]
    public string Nombre { get; set; } = "";

    [StringLength(300, ErrorMessage = "La descripción no puede superar 300 caracteres")]
    public string Descripcion { get; set; } = "";

    public bool Activa { get; set; }
}
