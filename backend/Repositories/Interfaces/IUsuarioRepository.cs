using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorIdAsync(int id);
    Task<Usuario?> ObtenerPorEmailAsync(string email);
    Task AgregarAsync(Usuario nuevoUsuario);
    Task ActualizarAsync(int id, Usuario usuario);
}