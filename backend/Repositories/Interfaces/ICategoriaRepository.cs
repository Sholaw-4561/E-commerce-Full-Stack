using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface ICategoriaRepository
{
    Task<List<Categoria>> ObtenerTodasAsync(bool incluirInactivas = false);
    Task<Categoria?> ObtenerPorIdAsync(int id);
    Task AgregarAsync(Categoria nueva);
    Task ActualizarAsync(int id, Categoria actualizada);
    Task<bool> EliminarAsync(int id);
}