using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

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
            throw new ArgumentException("El nombre es obligatorio");
        if (string.IsNullOrWhiteSpace(usuario.Apellidos))
            throw new ArgumentException("Los apellidos son obligatorios");
        if (string.IsNullOrWhiteSpace(usuario.Email) || !usuario.Email.Contains('@'))
            throw new ArgumentException("El correo electronico no es valido");
        if (string.IsNullOrWhiteSpace(usuario.Telefono))
            throw new ArgumentException("El telefono es obligatorio");
    }

    public Usuario? ObtenerPorId(int id)
    {
        return _repository.ObtenerPorId(id);
    }

    public Usuario? ObtenerPorEmail(string email)
    {
        return _repository.ObtenerPorEmail(email);
    }

    public Usuario Registrar(Usuario nuevoUsuario)
    {
        ValidarDatosBasicos(nuevoUsuario);

        if (string.IsNullOrWhiteSpace(nuevoUsuario.PasswordHash))
            throw new ArgumentException("La contrasena es obligatoria");

        var existente = _repository.ObtenerPorEmail(nuevoUsuario.Email);
        if (existente != null)
            throw new ArgumentException("Ya existe un usuario con ese correo");

        if (string.IsNullOrWhiteSpace(nuevoUsuario.Rol))
            nuevoUsuario.Rol = "Cliente";

        nuevoUsuario.Activo = true;
        nuevoUsuario.FechaRegistro = DateTime.Now;

        return _repository.Agregar(nuevoUsuario);
    }

    public bool ActualizarPerfil(int id, Usuario actualizado)
    {
        ValidarDatosBasicos(actualizado);

        var existente = _repository.ObtenerPorId(id);
        if (existente == null)
            return false;

        var otroConMismoEmail = _repository.ObtenerPorEmail(actualizado.Email);
        if (otroConMismoEmail != null && otroConMismoEmail.Id != id)
            throw new ArgumentException("Ese correo ya esta en uso por otro usuario");

        actualizado.Rol = existente.Rol;
        actualizado.Activo = existente.Activo;
        actualizado.PasswordHash = existente.PasswordHash;

        return _repository.Actualizar(id, actualizado);
    }
}