using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface ICategoriaService
{
    Task<List<CategoriaRespuestaDto>> ObtenerTodasAsync(bool incluirInactivas = false);
    Task<CategoriaRespuestaDto?> ObtenerPorIdAsync(int id);
    Task<CategoriaRespuestaDto> AgregarAsync(CategoriaDto nuevaCategoria);
    Task<bool> ActualizarAsync(int id, CategoriaDto actualizada);
    Task<bool> EliminarAsync(int id);
}