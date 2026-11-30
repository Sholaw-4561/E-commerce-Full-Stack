using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Full_Stack_main.Dtos;

public class ProductoDto
{
    private string? _imagenUrl;

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
    public string Nombre { get; set; } = "";

    [StringLength(500, ErrorMessage = "La descripción no puede superar 500 caracteres")]
    public string Descripcion { get; set; } = "";

    [Range(typeof(decimal), "0.0001", "79228162514264337593543950335", ErrorMessage = "El precio debe ser mayor a 0")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock { get; set; }

    [Url(ErrorMessage = "La URL de la imagen no es válida")]
    [StringLength(300, ErrorMessage = "La URL de la imagen no puede superar 300 caracteres")]
    public string? ImagenUrl
    {
        get => _imagenUrl;
        set => _imagenUrl = string.IsNullOrWhiteSpace(value) ? null : value;
    }

    [Range(1, int.MaxValue, ErrorMessage = "La categoría es obligatoria")]
    public int CategoriaId { get; set; }

    public bool Activo { get; set; }
}
