using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface IProductoRepository
{
    List<Producto> ObtenerTodos(int? categoriaId = null, string? buscar = null);
    Producto? ObtenerPorId(int id);
    Producto Agregar(Producto nuevo);
    bool Actualizar(int id, Producto actualizado);
    bool Eliminar(int id);
}