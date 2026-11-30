using E_Commerce_Full_Stack_main.Constantes;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UsuarioService(IUsuarioRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UsuarioRespuestaDto?> ObtenerPorIdAsync(int id)
    {
        var usuario = await _repository.ObtenerPorIdAsync(id);
        return usuario is null ? null : Mapear(usuario);
    }

    public Task<Usuario?> ObtenerPorEmailAsync(string email)
    {
        return _repository.ObtenerPorEmailAsync(email.Trim().ToLowerInvariant());
    }

    public async Task<UsuarioRespuestaDto?> AutenticarAsync(string email, string password)
    {
        var usuario = await ObtenerPorEmailAsync(email);
        if (usuario is null ||
            !usuario.Activo ||
            !PasswordHashService.Verificar(password, usuario.PasswordHash))
        {
            return null;
        }

        return Mapear(usuario);
    }

    public async Task<UsuarioRespuestaDto> RegistrarAsync(RegistroUsuarioDto dto)
    {
        var usuario = new Usuario
        {
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            Email = dto.Email.Trim().ToLowerInvariant(),
            Telefono = dto.Telefono,
            PasswordHash = PasswordHashService.CrearHash(dto.Password),
            Rol = Roles.Cliente,
            FechaRegistro = DateTime.UtcNow,
            Activo = true
        };

        var existente = await _repository.ObtenerPorEmailAsync(usuario.Email);
        if (existente is not null)
        {
            throw new ConflictoException("Ya existe un usuario con ese correo");
        }

        await _repository.AgregarAsync(usuario);
        await _unitOfWork.GuardarCambiosAsync();
        return Mapear(usuario);
    }

    public async Task<bool> ActualizarPerfilAsync(int id, ActualizarPerfilDto dto)
    {
        var existente = await _repository.ObtenerPorIdAsync(id);
        if (existente is null)
        {
            return false;
        }

        existente.Nombre = dto.Nombre;
        existente.Apellidos = dto.Apellidos;
        existente.Telefono = dto.Telefono;

        await _repository.ActualizarAsync(id, existente);
        await _unitOfWork.GuardarCambiosAsync();
        return true;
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

}
