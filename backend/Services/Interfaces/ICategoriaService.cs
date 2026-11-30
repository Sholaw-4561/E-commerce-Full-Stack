using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface ICategoriaService
{
    List<CategoriaRespuestaDto> ObtenerTodas(bool incluirInactivas = false);
    CategoriaRespuestaDto? ObtenerPorId(int id);
    CategoriaRespuestaDto Agregar(CategoriaDto nuevaCategoria);
    bool Actualizar(int id, CategoriaDto actualizada);
    bool Eliminar(int id);
}