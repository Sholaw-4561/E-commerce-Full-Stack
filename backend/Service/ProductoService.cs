using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;

    public ProductoService(IProductoRepository repository)
    {
        _repository = repository;
    }

    private static void Validar(Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Nombre))
            throw new ArgumentException("El nombre del producto no puede estar vacio");
        if (producto.Precio <= 0)
            throw new ArgumentException("El precio debe ser mayor a 0");
        if (producto.Stock < 0)
            throw new ArgumentException("El stock no puede ser negativo");
        if (producto.CategoriaId <= 0)
            throw new ArgumentException("La categoria es obligatoria");
        if (string.IsNullOrWhiteSpace(producto.ImagenUrl))
            throw new ArgumentException("La URL de la imagen es obligatoria");
    }

    public List<Producto> ObtenerTodos(int? categoriaId = null, string? buscar = null, bool soloActivos = false)
    {
        var productos = _repository.ObtenerTodos(categoriaId, buscar);

        if (soloActivos)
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

        if (nuevoProducto.Stock <= 0)
            throw new ArgumentException("El stock inicial debe ser mayor a 0");

        if (nuevoProducto.FechaAlta == default)
        {
            nuevoProducto.FechaAlta = DateTime.Now;
        }

        return _repository.Agregar(nuevoProducto);
    }

    public bool Actualizar(int id, Producto actualizado)
    {
        Validar(actualizado);
        return _repository.Actualizar(id, actualizado);
    }

    public bool Eliminar(int id)
    {
        return _repository.Eliminar(id);
    }
}