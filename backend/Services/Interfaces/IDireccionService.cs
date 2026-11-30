using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface IDireccionService
{
    Task<List<DireccionRespuestaDto>> ObtenerPorUsuarioIdAsync(int usuarioId);
    Task<DireccionRespuestaDto> ObtenerPorIdAsync(int id, int usuarioId);
    Task<DireccionRespuestaDto> AgregarAsync(int usuarioId, DireccionDto nuevaDireccion);
    Task<bool> ActualizarAsync(int id, int usuarioId, DireccionDto actualizada);
    Task<bool> EliminarAsync(int id, int usuarioId);
}