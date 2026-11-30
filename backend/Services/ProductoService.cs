using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;
    private readonly ICategoriaRepository _categoriaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductoService(
        IProductoRepository repository,
        ICategoriaRepository categoriaRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _categoriaRepository = categoriaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ProductoRespuestaDto>> ObtenerTodosAsync(
        int? categoriaId = null,
        string? buscar = null,
        bool incluirInactivos = false)
    {
        var productos = await _repository.ObtenerTodosAsync(categoriaId, buscar, incluirInactivos);
        return productos.Select(Mapear).ToList();
    }

    public async Task<ProductoRespuestaDto?> ObtenerPorIdAsync(int id, bool incluirInactivos = false)
    {
        var producto = await _repository.ObtenerPorIdAsync(id, incluirInactivos);
        return producto is null ? null : Mapear(producto);
    }

    public async Task<ProductoRespuestaDto> AgregarAsync(ProductoDto dto)
    {
        var categoria = await _categoriaRepository.ObtenerPorIdAsync(dto.CategoriaId);
        if (categoria is null)
        {
            throw new ValidacionException("La categoría no existe");
        }
        if (!categoria.Activa)
        {
            throw new ValidacionException("No se puede agregar un producto a una categoría inactiva");
        }

        var producto = CrearProducto(dto, categoria);
        producto.FechaAlta = DateTime.UtcNow;
        Validar(producto);

        await _repository.AgregarAsync(producto);
        await _unitOfWork.GuardarCambiosAsync();
        return Mapear(producto, categoria.Nombre);
    }

    public async Task<bool> ActualizarAsync(int id, ProductoDto dto)
    {
        var existente = await _repository.ObtenerPorIdAsync(id, incluirInactivos: true);
        if (existente is null)
        {
            return false;
        }

        var categoria = await _categoriaRepository.ObtenerPorIdAsync(dto.CategoriaId);
        if (categoria is null)
        {
            throw new ValidacionException("La categoría no existe");
        }
        if (!categoria.Activa && dto.Activo)
        {
            throw new ValidacionException("No se puede activar un producto en una categoría inactiva");
        }

        var actualizado = CrearProducto(dto, categoria);
        actualizado.FechaAlta = existente.FechaAlta;
        Validar(actualizado);

        await _repository.ActualizarAsync(id, actualizado);
        await _unitOfWork.GuardarCambiosAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        if (!await _repository.EliminarAsync(id))
        {
            return false;
        }

        await _unitOfWork.GuardarCambiosAsync();
        return true;
    }

    private static Producto CrearProducto(ProductoDto dto, Categoria categoria)
    {
        return new Producto
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion ?? string.Empty,
            Precio = dto.Precio,
            Stock = dto.Stock,
            ImagenUrl = dto.ImagenUrl,
            CategoriaId = dto.CategoriaId,
            Activo = dto.Activo
        };
    }

    private static void Validar(Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Nombre))
        {
            throw new ValidacionException("El nombre del producto no puede estar vacío");
        }
        if (producto.Precio <= 0)
        {
            throw new ValidacionException("El precio debe ser mayor que 0");
        }
        if (producto.Stock < 0)
        {
            throw new ValidacionException("El stock no puede ser negativo");
        }
        if (producto.CategoriaId <= 0)
        {
            throw new ValidacionException("La categoría es obligatoria");
        }
    }

    private static ProductoRespuestaDto Mapear(Producto producto)
    {
        return Mapear(producto, producto.Categoria.Nombre);
    }

    private static ProductoRespuestaDto Mapear(Producto producto, string categoriaNombre)
    {
        return new ProductoRespuestaDto
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio,
            Stock = producto.Stock,
            ImagenUrl = producto.ImagenUrl,
            CategoriaId = producto.CategoriaId,
            CategoriaNombre = categoriaNombre,
            Activo = producto.Activo,
            FechaAlta = producto.FechaAlta
        };
    }
}
