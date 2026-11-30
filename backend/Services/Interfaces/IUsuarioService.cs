using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Dtos;

namespace E_Commerce_Full_Stack_main.Services;

public interface IUsuarioService
{
    UsuarioRespuestaDto? ObtenerPorId(int id);
    Usuario? ObtenerPorEmail(string email);
    UsuarioRespuestaDto Registrar(RegistroUsuarioDto nuevoUsuario);
    bool ActualizarPerfil(int id, ActualizarPerfilDto actualizado);
}