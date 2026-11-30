using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Constantes;
using E_Commerce_Full_Stack_main.Dtos;
using System.Security.Cryptography;

namespace E_Commerce_Full_Stack_main.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;

    public UsuarioService(IUsuarioRepository repository)
    {
        _repository = repository;
    }

    private static void ValidarDatosBasicos(Usuario usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario.Nombre))
            throw new ValidacionException("El nombre es obligatorio");
        if (string.IsNullOrWhiteSpace(usuario.Apellidos))
            throw new ValidacionException("Los apellidos son obligatorios");
        if (string.IsNullOrWhiteSpace(usuario.Email) || !usuario.Email.Contains('@'))
            throw new ValidacionException("El correo electrónico no es válido");
        if (string.IsNullOrWhiteSpace(usuario.Telefono))
            throw new ValidacionException("El teléfono es obligatorio");
    }

    public UsuarioRespuestaDto? ObtenerPorId(int id)
    {
        var usuario = _repository.ObtenerPorId(id);
        return usuario == null ? null : Mapear(usuario);
    }

    public Usuario? ObtenerPorEmail(string email)
    {
        return _repository.ObtenerPorEmail(email);
    }

    public UsuarioRespuestaDto Registrar(RegistroUsuarioDto dto)
    {
        var nuevoUsuario = new Usuario
        {
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            Email = dto.Email.Trim().ToLowerInvariant(),
            Telefono = dto.Telefono,
            PasswordHash = CrearHashPassword(dto.Password),
            Rol = Roles.Cliente
        };
        nuevoUsuario.Email = nuevoUsuario.Email.Trim().ToLowerInvariant();
        ValidarDatosBasicos(nuevoUsuario);

        if (string.IsNullOrWhiteSpace(nuevoUsuario.PasswordHash))
            throw new ValidacionException("La contraseña es obligatoria");

        var existente = _repository.ObtenerPorEmail(nuevoUsuario.Email);
        if (existente != null)
            throw new ConflictoException("Ya existe un usuario con ese correo");

        if (string.IsNullOrWhiteSpace(nuevoUsuario.Rol))
            nuevoUsuario.Rol = Roles.Cliente;

        nuevoUsuario.Activo = true;
        nuevoUsuario.FechaRegistro = DateTime.Now;

        return Mapear(_repository.Agregar(nuevoUsuario));
    }

    public bool ActualizarPerfil(int id, ActualizarPerfilDto dto)
    {
        var actualizado = new Usuario
        {
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            Telefono = dto.Telefono
        };
        if (string.IsNullOrWhiteSpace(actualizado.Nombre))
            throw new ValidacionException("El nombre es obligatorio");
        if (string.IsNullOrWhiteSpace(actualizado.Apellidos))
            throw new ValidacionException("Los apellidos son obligatorios");

        var existente = _repository.ObtenerPorId(id);
        if (existente == null)
            return false;

        var otroConMismoEmail = _repository.ObtenerPorEmail(actualizado.Email);
        if (otroConMismoEmail != null && otroConMismoEmail.Id != id)
            throw new ConflictoException("Ese correo ya está en uso por otro usuario");

        actualizado.Rol = existente.Rol;
        actualizado.Activo = existente.Activo;
        actualizado.Email = existente.Email;
        actualizado.FechaRegistro = existente.FechaRegistro;
        actualizado.PasswordHash = existente.PasswordHash;

        return _repository.Actualizar(id, actualizado);
    }

    private static UsuarioRespuestaDto Mapear(Usuario usuario)
    {
        return new UsuarioRespuestaDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Apellidos = usuario.Apellidos,
            Email = usuario.Email,
            Telefono = usuario.Telefono,
            Rol = usuario.Rol
        };
    }

    private static string CrearHashPassword(string password)
    {
        const int iterations = 210_000;
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256${iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }
}