using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface ICategoriaService
{
    List<Categoria> ObtenerTodas(bool incluirInactivas = false);
    Categoria? ObtenerPorId(int id);
    Categoria Agregar(Categoria nuevaCategoria);
    bool Actualizar(int id, Categoria actualizada);
    bool Eliminar(int id);
}