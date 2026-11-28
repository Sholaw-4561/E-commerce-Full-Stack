using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface IUsuarioService
{
    Usuario? ObtenerPorId(int id);
    Usuario? ObtenerPorEmail(string email);
    Usuario Registrar(Usuario nuevoUsuario);
    bool ActualizarPerfil(int id, Usuario actualizado);
}