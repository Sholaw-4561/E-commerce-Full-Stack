using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface IDireccionRepository
{
    List<Direccion> ObtenerPorUsuarioId(int usuarioId);
    Direccion? ObtenerPorId(int id);
    Direccion Agregar(Direccion nueva);
    bool Actualizar(int id, Direccion actualizada);
    bool Eliminar(int id);
}