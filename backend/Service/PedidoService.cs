using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly ICarritoRepository _carritoRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IDireccionRepository _direccionRepository;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        ICarritoRepository carritoRepository,
        IProductoRepository productoRepository,
        IDireccionRepository direccionRepository)
    {
        _pedidoRepository = pedidoRepository;
        _carritoRepository = carritoRepository;
        _productoRepository = productoRepository;
        _direccionRepository = direccionRepository;
    }

    public List<Pedido> ObtenerTodos(string? estado = null)
    {
        return _pedidoRepository.ObtenerTodos(estado);
    }

    public List<Pedido> ObtenerPorUsuarioId(int usuarioId)
    {
        if (usuarioId <= 0)
            throw new ArgumentException("El usuario es obligatorio");

        return _pedidoRepository.ObtenerPorUsuarioId(usuarioId);
    }

    public Pedido? ObtenerPorId(int id)
    {
        return _pedidoRepository.ObtenerPorId(id);
    }

    public Pedido CrearDesdeCarrito(int usuarioId, int direccionId, string metodoPago)
    {
        if (usuarioId <= 0)
            throw new ArgumentException("El usuario es obligatorio");
        if (direccionId <= 0)
            throw new ArgumentException("La direccion es obligatoria");
        if (string.IsNullOrWhiteSpace(metodoPago))
            throw new ArgumentException("El metodo de pago es obligatorio");

        var direccion = _direccionRepository.ObtenerPorId(direccionId);
        if (direccion == null || direccion.UsuarioId != usuarioId)
            throw new ArgumentException("La direccion seleccionada no es valida para este usuario");

        var carrito = _carritoRepository.ObtenerPorUsuarioId(usuarioId);
        if (carrito.Detalles.Count == 0)
            throw new ArgumentException("El carrito esta vacio");

        var detallesPedido = new List<DetallePedido>();
        decimal subtotal = 0;

        foreach (var item in carrito.Detalles)
        {
            var producto = _productoRepository.ObtenerPorId(item.ProductoId);
            if (producto == null)
                throw new ArgumentException($"El producto con id {item.ProductoId} no existe");
            if (!producto.Activo || producto.Stock < item.Cantidad)
                throw new ArgumentException($"Stock insuficiente o producto inactivo: {producto.Nombre}");

            decimal precioUnitario = (decimal)producto.Precio;
            decimal subtotalDetalle = precioUnitario * item.Cantidad;
            subtotal += subtotalDetalle;

            detallesPedido.Add(new DetallePedido
            {
                ProductoId = producto.Id,
                Cantidad = item.Cantidad,
                PrecioUnitario = precioUnitario,
                Subtotal = subtotalDetalle
            });

            producto.Stock -= item.Cantidad;
            _productoRepository.Actualizar(producto.Id, producto);
        }

        decimal costoEnvio = subtotal < 999m ? 99m : 0m;
        decimal total = subtotal + costoEnvio;

        var nuevoPedido = new Pedido
        {
            UsuarioId = usuarioId,
            DireccionId = direccionId,
            Fecha = DateTime.Now,
            Subtotal = subtotal,
            CostoEnvio = costoEnvio,
            Total = total,
            MetodoPago = metodoPago,
            Estado = "Pendiente",
            Detalles = detallesPedido
        };

        var pedidoCreado = _pedidoRepository.Agregar(nuevoPedido);
        _carritoRepository.VaciarCarrito(usuarioId);

        return pedidoCreado;
    }

    public bool CancelarPedido(int pedidoId, int usuarioId)
    {
        var pedido = _pedidoRepository.ObtenerPorId(pedidoId);
        if (pedido == null || pedido.UsuarioId != usuarioId)
            return false;

        if (!pedido.Estado.Equals("Pendiente", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Solo se pueden cancelar pedidos en estado Pendiente");

        DevolverStock(pedido);
        return _pedidoRepository.ActualizarEstado(pedidoId, "Cancelado");
    }

    public bool ActualizarEstado(int pedidoId, string nuevoEstado)
    {
        var estadosValidos = new[] { "Pendiente", "Pagado", "Enviado", "Entregado", "Cancelado" };
        if (!estadosValidos.Contains(nuevoEstado, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Estado de pedido no valido");

        var pedido = _pedidoRepository.ObtenerPorId(pedidoId);
        if (pedido == null)
            return false;

        bool yaEstabaCancelado = pedido.Estado.Equals("Cancelado", StringComparison.OrdinalIgnoreCase);
        bool vaACancelarse = nuevoEstado.Equals("Cancelado", StringComparison.OrdinalIgnoreCase);

        if (vaACancelarse && !yaEstabaCancelado)
        {
            DevolverStock(pedido);
        }

        return _pedidoRepository.ActualizarEstado(pedidoId, nuevoEstado);
    }

    public (int TotalPedidos, decimal VentasTotales, List<Producto> ProductosStockBajo) ObtenerResumenAdmin()
    {
        var pedidos = _pedidoRepository.ObtenerTodos();
        int totalPedidos = pedidos.Count;

        decimal ventasTotales = pedidos
            .Where(p => !p.Estado.Equals("Cancelado", StringComparison.OrdinalIgnoreCase))
            .Sum(p => p.Total);

        var productosStockBajo = _productoRepository
            .ObtenerTodos()
            .Where(p => p.Stock <= 5)
            .ToList();

        return (totalPedidos, ventasTotales, productosStockBajo);
    }

    private void DevolverStock(Pedido pedido)
    {
        foreach (var detalle in pedido.Detalles)
        {
            var producto = _productoRepository.ObtenerPorId(detalle.ProductoId);
            if (producto != null)
            {
                producto.Stock += detalle.Cantidad;
                _productoRepository.Actualizar(producto.Id, producto);
            }
        }
    }
}