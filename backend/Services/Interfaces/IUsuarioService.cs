using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Dtos;

namespace E_Commerce_Full_Stack_main.Services;

public interface IUsuarioService
{
    Task<UsuarioRespuestaDto?> ObtenerPorIdAsync(int id);
    Task<Usuario?> ObtenerPorEmailAsync(string email);
    Task<UsuarioRespuestaDto?> AutenticarAsync(string email, string password);
    Task<UsuarioRespuestaDto> RegistrarAsync(RegistroUsuarioDto nuevoUsuario);
    Task<bool> ActualizarPerfilAsync(int id, ActualizarPerfilDto actualizado);
}