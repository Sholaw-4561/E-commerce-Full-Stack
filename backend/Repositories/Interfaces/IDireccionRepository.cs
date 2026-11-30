using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface IDireccionRepository
{
    Task<List<Direccion>> ObtenerPorUsuarioIdAsync(int usuarioId);
    Task<Direccion?> ObtenerPorIdAsync(int id);
    Task<bool> TienePedidosAsync(int id);
    Task AgregarAsync(Direccion nueva);
    Task ActualizarAsync(int id, Direccion actualizada);
    Task<bool> EliminarAsync(int id);
}