using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface IUsuarioRepository
{
    Usuario? ObtenerPorId(int id);
    Usuario? ObtenerPorEmail(string email);
    Usuario Agregar(Usuario nuevoUsuario);
    bool Actualizar(int id, Usuario usuario);
}