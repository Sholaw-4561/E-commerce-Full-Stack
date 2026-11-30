using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface IProductoRepository
{
    Task<List<Producto>> ObtenerTodosAsync(
        int? categoriaId = null,
        string? buscar = null,
        bool incluirInactivos = false);
    Task<List<Producto>> ObtenerStockBajoAsync(int stockMaximo);
    Task<Producto?> ObtenerPorIdAsync(int id, bool incluirInactivos = false);
    Task AgregarAsync(Producto nuevo);
    Task ActualizarAsync(int id, Producto actualizado);
    Task<int> DescontarStockSiHayAsync(int id, int cantidad);
    Task<int> AumentarStockAsync(int id, int cantidad);
    Task<bool> EliminarAsync(int id);
}