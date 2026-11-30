using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface ICategoriaRepository
{
    List<Categoria> ObtenerTodas();
    Categoria? ObtenerPorId(int id);
    Categoria Agregar(Categoria nueva);
    bool Actualizar(int id, Categoria actualizada);
    bool Eliminar(int id);
}