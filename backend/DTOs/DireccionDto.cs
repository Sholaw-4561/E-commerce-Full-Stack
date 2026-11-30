using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Full_Stack_main.Dtos;

public class DireccionDto
{
    [Required(ErrorMessage = "La calle es obligatoria")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "La calle debe tener entre 2 y 100 caracteres")]
    public string Calle { get; set; } = "";

    [Required(ErrorMessage = "El número exterior es obligatorio")]
    [StringLength(20, ErrorMessage = "El número exterior no puede superar 20 caracteres")]
    public string NumeroExterior { get; set; } = "";

    [StringLength(20, ErrorMessage = "El número interior no puede superar 20 caracteres")]
    public string? NumeroInterior { get; set; }

    [Required(ErrorMessage = "La colonia es obligatoria")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "La colonia debe tener entre 2 y 100 caracteres")]
    public string Colonia { get; set; } = "";

    [Required(ErrorMessage = "La ciudad es obligatoria")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "La ciudad debe tener entre 2 y 100 caracteres")]
    public string Ciudad { get; set; } = "";

    [Required(ErrorMessage = "El estado es obligatorio")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El estado debe tener entre 2 y 100 caracteres")]
    public string Estado { get; set; } = "";

    [Required(ErrorMessage = "El código postal es obligatorio")]
    [RegularExpression(@"^\d{5}$", ErrorMessage = "El código postal debe tener 5 dígitos")]
    public string CodigoPostal { get; set; } = "";

    [StringLength(300, ErrorMessage = "Las referencias no pueden superar 300 caracteres")]
    public string? Referencias { get; set; }

    public bool Predeterminada { get; set; }
}
