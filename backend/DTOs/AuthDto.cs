namespace E_Commerce_Full_Stack_main.Dtos;
using System.ComponentModel.DataAnnotations;

public class RegistroUsuarioDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 60 caracteres")]
    public string Nombre { get; set; } = "";
    [Required(ErrorMessage = "Los apellidos son obligatorios")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Los apellidos deben tener entre 2 y 80 caracteres")]
    public string Apellidos { get; set; } = "";
    [Required(ErrorMessage = "El correo electrónico es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido")]
    [StringLength(120, ErrorMessage = "El correo electrónico no puede superar 120 caracteres")]
    public string Email { get; set; } = "";
    [Phone(ErrorMessage = "El teléfono no tiene un formato válido")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "El teléfono debe tener 10 dígitos")]
    public string Telefono { get; set; } = "";
    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [StringLength(64, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 64 caracteres")]
    public string Password { get; set; } = "";
}

public class InicioSesionDto
{
    [Required(ErrorMessage = "El correo electrónico es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [StringLength(64, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 64 caracteres")]
    public string Password { get; set; } = "";
}

public class ActualizarPerfilDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 60 caracteres")]
    public string Nombre { get; set; } = "";
    [Required(ErrorMessage = "Los apellidos son obligatorios")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Los apellidos deben tener entre 2 y 80 caracteres")]
    public string Apellidos { get; set; } = "";
    [Phone(ErrorMessage = "El teléfono no tiene un formato válido")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "El teléfono debe tener 10 dígitos")]
    public string Telefono { get; set; } = "";
}

// DTO de salida limpio: nunca exponemos PasswordHash en el JSON hacia React
public class UsuarioRespuestaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Rol { get; set; } = "Cliente";
}

public class AuthRespuestaDto
{
    public string Token { get; set; } = "";
    public UsuarioRespuestaDto Usuario { get; set; } = new();
}