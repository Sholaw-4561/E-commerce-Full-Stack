using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public class CarritoService : ICarritoService
{
    private readonly ICarritoRepository _carritoRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CarritoService(
        ICarritoRepository carritoRepository,
        IProductoRepository productoRepository,
        IUnitOfWork unitOfWork)
    {
        _carritoRepository = carritoRepository;
        _productoRepository = productoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CarritoRespuestaDto> ObtenerPorUsuarioIdAsync(int usuarioId)
    {
        ValidarUsuario(usuarioId);
        var carrito = await _carritoRepository.ObtenerPorUsuarioIdAsync(usuarioId);
        if (carrito.Id == 0)
        {
            await _carritoRepository.AgregarAsync(carrito);
            await _unitOfWork.GuardarCambiosAsync();
        }

        return Mapear(carrito);
    }

    public async Task<CarritoRespuestaDto> AgregarItemAsync(int usuarioId, int productoId, int cantidad)
    {
        ValidarUsuario(usuarioId);
        if (cantidad <= 0)
        {
            throw new ValidacionException("La cantidad debe ser mayor que 0");
        }

        var producto = await _productoRepository.ObtenerPorIdAsync(productoId, incluirInactivos: true);
        if (producto is null)
        {
            throw new NoEncontradoException("El producto no existe");
        }
        if (!producto.Categoria.Activa)
        {
            throw new ValidacionException("La categoría del producto está inactiva");
        }
        if (!producto.Activo || producto.Stock <= 0)
        {
            throw new ValidacionException("El producto no está disponible para compra");
        }

        var carrito = await _carritoRepository.ObtenerPorUsuarioIdAsync(usuarioId);
        var detalleExistente = carrito.Items.FirstOrDefault(detalle => detalle.ProductoId == productoId);
        int cantidadFinal = (detalleExistente?.Cantidad ?? 0) + cantidad;
        if (cantidadFinal > producto.Stock)
        {
            throw new ValidacionException($"No hay stock suficiente. Disponible: {producto.Stock}");
        }

        await _carritoRepository.AgregarOActualizarItemAsync(usuarioId, productoId, cantidad);
        await _unitOfWork.GuardarCambiosAsync();
        return Mapear(await _carritoRepository.ObtenerPorUsuarioIdAsync(usuarioId));
    }

    public async Task<CarritoRespuestaDto> ActualizarCantidadAsync(int usuarioId, int detalleId, int cantidad)
    {
        ValidarUsuario(usuarioId);
        if (cantidad < 1)
        {
            throw new ValidacionException("La cantidad debe ser mayor que 0");
        }

        var carrito = await _carritoRepository.ObtenerPorUsuarioIdAsync(usuarioId);
        var detalle = carrito.Items.FirstOrDefault(item => item.Id == detalleId);
        if (detalle is null)
        {
            throw new NoEncontradoException("El artículo del carrito no existe");
        }

        var producto = detalle.Producto;
        if (!producto.Categoria.Activa)
        {
            throw new ValidacionException("La categoría del producto está inactiva");
        }
        if (!producto.Activo || producto.Stock <= 0)
        {
            throw new ValidacionException("El producto no está disponible");
        }
        if (cantidad > producto.Stock)
        {
            throw new ValidacionException($"No hay stock suficiente. Disponible: {producto.Stock}");
        }

        if (!await _carritoRepository.ActualizarCantidadAsync(usuarioId, detalleId, cantidad))
        {
            throw new NoEncontradoException("El artículo del carrito no existe");
        }

        await _unitOfWork.GuardarCambiosAsync();
        return Mapear(await _carritoRepository.ObtenerPorUsuarioIdAsync(usuarioId));
    }

    public async Task<bool> EliminarItemAsync(int usuarioId, int detalleId)
    {
        ValidarUsuario(usuarioId);
        if (!await _carritoRepository.EliminarItemAsync(usuarioId, detalleId))
        {
            return false;
        }

        await _unitOfWork.GuardarCambiosAsync();
        return true;
    }

    public async Task<bool> VaciarCarritoAsync(int usuarioId)
    {
        ValidarUsuario(usuarioId);
        if (!await _carritoRepository.VaciarCarritoAsync(usuarioId))
        {
            return false;
        }

        await _unitOfWork.GuardarCambiosAsync();
        return true;
    }

    public (decimal Subtotal, decimal CostoEnvio, decimal Total) CalcularTotales(Carrito carrito)
    {
        decimal subtotal = carrito.Items.Sum(item => item.Producto.Precio * item.Cantidad);
        if (subtotal == 0)
        {
            return (0, 0, 0);
        }

        decimal costoEnvio = subtotal < 999m ? 99m : 0m;
        return (subtotal, costoEnvio, subtotal + costoEnvio);
    }

    private static void ValidarUsuario(int usuarioId)
    {
        if (usuarioId <= 0)
        {
            throw new ValidacionException("El usuario es obligatorio");
        }
    }

    private static CarritoRespuestaDto Mapear(Carrito carrito)
    {
        var items = carrito.Items.Select(detalle =>
        {
            var producto = detalle.Producto;
            decimal subtotalItem = producto.Precio * detalle.Cantidad;
            return new CarritoItemRespuestaDto
            {
                Id = detalle.Id,
                ProductoId = producto.Id,
                Nombre = producto.Nombre,
                ImagenUrl = producto.ImagenUrl,
                PrecioUnitario = producto.Precio,
                Cantidad = detalle.Cantidad,
                Subtotal = subtotalItem,
                StockDisponible = producto.Stock
            };
        }).ToList();

        if (items.Count == 0)
        {
            return new CarritoRespuestaDto();
        }

        decimal subtotal = items.Sum(item => item.Subtotal);
        decimal costoEnvio = subtotal < 999m ? 99m : 0m;
        return new CarritoRespuestaDto
        {
            Items = items,
            Subtotal = subtotal,
            CostoEnvio = costoEnvio,
            Total = subtotal + costoEnvio
        };
    }
}
