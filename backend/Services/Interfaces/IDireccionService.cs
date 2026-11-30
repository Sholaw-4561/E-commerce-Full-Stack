using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface IDireccionService
{
    List<DireccionRespuestaDto> ObtenerPorUsuarioId(int usuarioId);
    DireccionRespuestaDto ObtenerPorId(int id, int usuarioId);
    DireccionRespuestaDto Agregar(int usuarioId, DireccionDto nuevaDireccion);
    bool Actualizar(int id, int usuarioId, DireccionDto actualizada);
    bool Eliminar(int id, int usuarioId);
}