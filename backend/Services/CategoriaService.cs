using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Exceptions;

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

    public List<Categoria> ObtenerTodas(bool incluirInactivas = false)
    {
        var categorias = _repository.ObtenerTodas();

        if (!incluirInactivas)
        {
            categorias = categorias.Where(c => c.Activa).ToList();
        }

        return categorias;
    }

    public Categoria? ObtenerPorId(int id)
    {
        return _repository.ObtenerPorId(id);
    }

    public Categoria Agregar(Categoria nuevaCategoria)
    {
        Validar(nuevaCategoria);
        return _repository.Agregar(nuevaCategoria);
    }

    public bool Actualizar(int id, Categoria actualizada)
    {
        Validar(actualizada);
        return _repository.Actualizar(id, actualizada);
    }

    public bool Eliminar(int id)
    {
        return _repository.Eliminar(id);
    }
}