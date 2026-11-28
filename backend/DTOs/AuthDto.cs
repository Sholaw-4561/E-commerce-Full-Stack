namespace E_Commerce_Full_Stack_main.Dtos;

public class RegistroUsuarioDto
{
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Password { get; set; } = "";
}

public class ActualizarPerfilDto
{
    public string Nombre { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Email { get; set; } = "";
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
    public bool Activo { get; set; }
    public DateTime FechaRegistro { get; set; }
}