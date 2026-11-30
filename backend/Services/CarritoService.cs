using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Dtos;

namespace E_Commerce_Full_Stack_main.Services;

public class CarritoService : ICarritoService
{
    private readonly ICarritoRepository _carritoRepository;
    private readonly IProductoRepository _productoRepository;

    public CarritoService(ICarritoRepository carritoRepository, IProductoRepository productoRepository)
    {
        _carritoRepository = carritoRepository;
        _productoRepository = productoRepository;
    }

    public CarritoRespuestaDto ObtenerPorUsuarioId(int usuarioId)
    {
        if (usuarioId <= 0)
            throw new ValidacionException("El usuario es obligatorio");

        return Mapear(_carritoRepository.ObtenerPorUsuarioId(usuarioId));
    }

    public CarritoRespuestaDto AgregarItem(int usuarioId, int productoId, int cantidad)
    {
        if (usuarioId <= 0)
            throw new ValidacionException("El usuario es obligatorio");
        if (cantidad <= 0)
            throw new ValidacionException("La cantidad debe ser mayor que 0");

        var producto = _productoRepository.ObtenerPorId(productoId);
        if (producto == null)
            throw new NoEncontradoException("El producto no existe");
        if (!producto.Activo || producto.Stock <= 0)
            throw new ValidacionException("El producto no está disponible para compra");

        var carritoActual = _carritoRepository.ObtenerPorUsuarioId(usuarioId);
        var detalleExistente = carritoActual.Detalles.FirstOrDefault(d => d.ProductoId == productoId);
        int cantidadFinal = (detalleExistente?.Cantidad ?? 0) + cantidad;

        if (cantidadFinal > producto.Stock)
            throw new ValidacionException($"No hay stock suficiente. Disponible: {producto.Stock}");

        _carritoRepository.AgregarOActualizarItem(usuarioId, productoId, cantidad);
        return Mapear(_carritoRepository.ObtenerPorUsuarioId(usuarioId));
    }

    public CarritoRespuestaDto ActualizarCantidad(int usuarioId, int detalleId, int cantidad)
    {
        if (usuarioId <= 0)
            throw new ValidacionException("El usuario es obligatorio");
        if (cantidad < 1)
            throw new ValidacionException("La cantidad debe ser mayor que 0");

        var carrito = _carritoRepository.ObtenerPorUsuarioId(usuarioId);
        var detalle = carrito.Detalles.FirstOrDefault(d => d.Id == detalleId);
        if (detalle == null)
            throw new NoEncontradoException("El artículo del carrito no existe");

        if (cantidad > 0)
        {
            var producto = _productoRepository.ObtenerPorId(detalle.ProductoId);
            if (producto == null)
                throw new NoEncontradoException("El producto no existe");
            if (!producto.Activo || producto.Stock <= 0)
                throw new ValidacionException("El producto no está disponible");
            if (cantidad > producto.Stock)
                throw new ValidacionException($"No hay stock suficiente. Disponible: {producto.Stock}");
        }

        if (!_carritoRepository.ActualizarCantidad(usuarioId, detalleId, cantidad))
            throw new NoEncontradoException("El artículo del carrito no existe");
        return Mapear(_carritoRepository.ObtenerPorUsuarioId(usuarioId));
    }

    public bool EliminarItem(int usuarioId, int detalleId)
    {
        if (usuarioId <= 0)
            throw new ValidacionException("El usuario es obligatorio");

        return _carritoRepository.EliminarItem(usuarioId, detalleId);
    }

    public bool VaciarCarrito(int usuarioId)
    {
        if (usuarioId <= 0)
            throw new ValidacionException("El usuario es obligatorio");

        return _carritoRepository.VaciarCarrito(usuarioId);
    }

    public (decimal Subtotal, decimal CostoEnvio, decimal Total) CalcularTotales(Carrito carrito)
    {
        decimal subtotal = 0;

        foreach (var detalle in carrito.Detalles)
        {
            var producto = _productoRepository.ObtenerPorId(detalle.ProductoId);
            if (producto != null)
            {
                subtotal += producto.Precio * detalle.Cantidad;
            }
        }

        if (subtotal == 0)
            return (0, 0, 0);

        decimal costoEnvio = subtotal < 999 ? 99 : 0;
        decimal total = subtotal + costoEnvio;

        return (subtotal, costoEnvio, total);
    }

    private CarritoRespuestaDto Mapear(Carrito carrito)
    {
        var items = new List<CarritoItemRespuestaDto>();
        decimal subtotal = 0;

        foreach (var detalle in carrito.Detalles)
        {
            var producto = _productoRepository.ObtenerPorId(detalle.ProductoId);
            if (producto == null)
                continue;

            var subtotalItem = producto.Precio * detalle.Cantidad;
            subtotal += subtotalItem;
            items.Add(new CarritoItemRespuestaDto
            {
                Id = detalle.Id,
                ProductoId = producto.Id,
                Nombre = producto.Nombre,
                ImagenUrl = producto.ImagenUrl,
                PrecioUnitario = producto.Precio,
                Cantidad = detalle.Cantidad,
                Subtotal = subtotalItem,
                StockDisponible = producto.Stock
            });
        }

        if (subtotal == 0)
            return new CarritoRespuestaDto();

        var costoEnvio = subtotal < 999m ? 99m : 0m;
        return new CarritoRespuestaDto
        {
            Items = items,
            Subtotal = subtotal,
            CostoEnvio = costoEnvio,
            Total = subtotal + costoEnvio
        };
    }
}