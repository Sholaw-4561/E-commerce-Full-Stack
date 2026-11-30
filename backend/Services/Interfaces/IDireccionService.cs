using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface IDireccionService
{
    List<Direccion> ObtenerPorUsuarioId(int usuarioId);
    Direccion? ObtenerPorId(int id);
    Direccion Agregar(Direccion nuevaDireccion);
    bool Actualizar(int id, int usuarioId, Direccion actualizada);
    bool Eliminar(int id, int usuarioId);
}