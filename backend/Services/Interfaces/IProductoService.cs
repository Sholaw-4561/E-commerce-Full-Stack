using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface IProductoService
{
    List<ProductoRespuestaDto> ObtenerTodos(int? categoriaId = null, string? buscar = null, bool incluirInactivos = false);
    ProductoRespuestaDto? ObtenerPorId(int id);
    ProductoRespuestaDto Agregar(ProductoDto nuevoProducto);
    bool Actualizar(int id, ProductoDto actualizado);
    bool Eliminar(int id);
}