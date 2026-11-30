using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Dtos;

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

    public List<ProductoRespuestaDto> ObtenerTodos(int? categoriaId = null, string? buscar = null, bool incluirInactivos = false)
    {
        var productos = _repository.ObtenerTodos(categoriaId, buscar);

        if (!incluirInactivos)
        {
            productos = productos.Where(p => p.Activo).ToList();
        }

        return productos.Select(Mapear).ToList();
    }

    public ProductoRespuestaDto? ObtenerPorId(int id)
    {
        var producto = _repository.ObtenerPorId(id);
        return producto == null ? null : Mapear(producto);
    }

    public ProductoRespuestaDto Agregar(ProductoDto dto)
    {
        var nuevoProducto = new Producto
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            Stock = dto.Stock,
            ImagenUrl = dto.ImagenUrl ?? "",
            CategoriaId = dto.CategoriaId,
            Activo = dto.Activo
        };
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

        return Mapear(_repository.Agregar(nuevoProducto));
    }

    public bool Actualizar(int id, ProductoDto dto)
    {
        var actualizado = new Producto
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            Stock = dto.Stock,
            ImagenUrl = dto.ImagenUrl ?? "",
            CategoriaId = dto.CategoriaId,
            Activo = dto.Activo
        };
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

    private ProductoRespuestaDto Mapear(Producto producto)
    {
        var categoria = _categoriaRepository.ObtenerPorId(producto.CategoriaId);
        return new ProductoRespuestaDto
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio,
            Stock = producto.Stock,
            ImagenUrl = producto.ImagenUrl,
            CategoriaId = producto.CategoriaId,
            CategoriaNombre = categoria?.Nombre ?? "",
            Activo = producto.Activo,
            FechaAlta = producto.FechaAlta
        };
    }
}