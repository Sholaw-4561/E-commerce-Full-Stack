using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface IProductoService
{
    Task<List<ProductoRespuestaDto>> ObtenerTodosAsync(
        int? categoriaId = null,
        string? buscar = null,
        bool incluirInactivos = false);
    Task<ProductoRespuestaDto?> ObtenerPorIdAsync(int id, bool incluirInactivos = false);
    Task<ProductoRespuestaDto> AgregarAsync(ProductoDto nuevoProducto);
    Task<bool> ActualizarAsync(int id, ProductoDto actualizado);
    Task<bool> EliminarAsync(int id);
}