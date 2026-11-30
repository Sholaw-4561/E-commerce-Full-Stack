using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface IProductoService
{
    List<Producto> ObtenerTodos(int? categoriaId = null, string? buscar = null, bool incluirInactivos = false);
    Producto? ObtenerPorId(int id);
    Producto Agregar(Producto nuevoProducto);
    bool Actualizar(int id, Producto actualizado);
    bool Eliminar(int id);
}