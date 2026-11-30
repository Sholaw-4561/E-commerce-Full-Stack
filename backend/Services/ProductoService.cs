using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Exceptions;

namespace E_Commerce_Full_Stack_main.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;
    private readonly ICategoriaRepository _categoriaRepository;

    public ProductoService(IProductoRepository repository, ICategoriaRepository categoriaRepository)
    {
        _repository = repository;
        _categoriaRepository = categoriaRepository;
    }

    private static void Validar(Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Nombre))
            throw new ValidacionException("El nombre del producto no puede estar vacio");
        if (producto.Precio <= 0)
            throw new ValidacionException("El precio debe ser mayor a 0");
        if (producto.Stock < 0)
            throw new ValidacionException("El stock no puede ser negativo");
        if (producto.CategoriaId <= 0)
            throw new ValidacionException("La categoria es obligatoria");
    }

    public List<Producto> ObtenerTodos(int? categoriaId = null, string? buscar = null, bool incluirInactivos = false)
    {
        var productos = _repository.ObtenerTodos(categoriaId, buscar);

        if (!incluirInactivos)
        {
            productos = productos.Where(p => p.Activo).ToList();
        }

        return productos;
    }

    public Producto? ObtenerPorId(int id)
    {
        return _repository.ObtenerPorId(id);
    }

    public Producto Agregar(Producto nuevoProducto)
    {
        Validar(nuevoProducto);
        var categoria = _categoriaRepository.ObtenerPorId(nuevoProducto.CategoriaId);
        if (categoria == null)
            throw new ValidacionException("La categoría no existe");
        if (!categoria.Activa)
            throw new ValidacionException("No se puede agregar un producto a una categoría inactiva");
        if (nuevoProducto.Activo && !categoria.Activa)
            throw new ValidacionException("No se puede activar un producto en una categoría inactiva");

        if (nuevoProducto.FechaAlta == default)
        {
            nuevoProducto.FechaAlta = DateTime.Now;
        }

        return _repository.Agregar(nuevoProducto);
    }

    public bool Actualizar(int id, Producto actualizado)
    {
        Validar(actualizado);
        var categoria = _categoriaRepository.ObtenerPorId(actualizado.CategoriaId);
        if (categoria == null)
            throw new ValidacionException("La categoría no existe");
        if (!categoria.Activa && actualizado.Activo)
            throw new ValidacionException("No se puede activar un producto en una categoría inactiva");
        return _repository.Actualizar(id, actualizado);
    }

    public bool Eliminar(int id)
    {
        return _repository.Eliminar(id);
    }
}