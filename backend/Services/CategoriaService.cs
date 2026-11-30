using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Dtos;

namespace E_Commerce_Full_Stack_main.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    private static void Validar(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nombre))
            throw new ValidacionException("El nombre de la categoria no puede estar vacio");
    }

    public List<CategoriaRespuestaDto> ObtenerTodas(bool incluirInactivas = false)
    {
        var categorias = _repository.ObtenerTodas();

        if (!incluirInactivas)
        {
            categorias = categorias.Where(c => c.Activa).ToList();
        }

        return categorias.Select(Mapear).ToList();
    }

    public CategoriaRespuestaDto? ObtenerPorId(int id)
    {
        var categoria = _repository.ObtenerPorId(id);
        return categoria == null ? null : Mapear(categoria);
    }

    public CategoriaRespuestaDto Agregar(CategoriaDto dto)
    {
        var nuevaCategoria = new Categoria
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Activa = dto.Activa
        };
        Validar(nuevaCategoria);
        return Mapear(_repository.Agregar(nuevaCategoria));
    }

    public bool Actualizar(int id, CategoriaDto dto)
    {
        var actualizada = new Categoria
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Activa = dto.Activa
        };
        Validar(actualizada);
        return _repository.Actualizar(id, actualizada);
    }

    public bool Eliminar(int id)
    {
        return _repository.Eliminar(id);
    }

    private static CategoriaRespuestaDto Mapear(Categoria categoria)
    {
        return new CategoriaRespuestaDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            Descripcion = categoria.Descripcion,
            Activa = categoria.Activa
        };
    }
}