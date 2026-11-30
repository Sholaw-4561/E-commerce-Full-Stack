using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Constantes;
using E_Commerce_Full_Stack_main.Dtos;

namespace E_Commerce_Full_Stack_main.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly ICarritoRepository _carritoRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IDireccionRepository _direccionRepository;
    private readonly IUsuarioRepository _usuarioRepository;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        ICarritoRepository carritoRepository,
        IProductoRepository productoRepository,
        IDireccionRepository direccionRepository,
        IUsuarioRepository usuarioRepository)
    {
        _pedidoRepository = pedidoRepository;
        _carritoRepository = carritoRepository;
        _productoRepository = productoRepository;
        _direccionRepository = direccionRepository;
        _usuarioRepository = usuarioRepository;
    }

    public List<PedidoAdminRespuestaDto> ObtenerTodos(string? estado = null)
    {
        if (!string.IsNullOrWhiteSpace(estado))
        {
            var estadosValidos = new[] { EstadosPedido.Pendiente, EstadosPedido.Pagado, EstadosPedido.Enviado, EstadosPedido.Entregado, EstadosPedido.Cancelado };
            if (!estadosValidos.Contains(estado, StringComparer.OrdinalIgnoreCase))
                throw new ValidacionException("El estado del pedido no es válido");
        }
        return _pedidoRepository.ObtenerTodos(estado).Select(p => MapearAdmin(p)).ToList();
    }

    public List<PedidoRespuestaDto> ObtenerPorUsuarioId(int usuarioId)
    {
        if (usuarioId <= 0)
            throw new ValidacionException("El usuario es obligatorio");

        return _pedidoRepository.ObtenerPorUsuarioId(usuarioId).Select(Mapear).ToList();
    }

    public PedidoRespuestaDto? ObtenerPorId(int id, int? usuarioId = null)
    {
        var pedido = _pedidoRepository.ObtenerPorId(id);
        if (pedido == null)
            throw new NoEncontradoException("El pedido no existe");
        if (usuarioId.HasValue && pedido.UsuarioId != usuarioId.Value)
            throw new NoEncontradoException("El pedido no existe");
        return Mapear(pedido);
    }

    public PedidoRespuestaDto CrearDesdeCarrito(int usuarioId, int direccionId, string metodoPago)
    {
        if (usuarioId <= 0)
            throw new ValidacionException("El usuario es obligatorio");
        if (direccionId <= 0)
            throw new ValidacionException("La dirección es obligatoria");
        if (metodoPago is not ("Tarjeta" or "Transferencia" or "ContraEntrega"))
            throw new ValidacionException("El método de pago no es válido");

        var direccion = _direccionRepository.ObtenerPorId(direccionId);
        if (direccion == null || direccion.UsuarioId != usuarioId)
            throw new NoEncontradoException("La dirección seleccionada no existe");

        var carrito = _carritoRepository.ObtenerPorUsuarioId(usuarioId);
        if (carrito.Detalles.Count == 0)
            throw new ValidacionException("El carrito está vacío");

        var detallesPedido = new List<DetallePedido>();
        decimal subtotal = 0;

        foreach (var item in carrito.Detalles)
        {
            var producto = _productoRepository.ObtenerPorId(item.ProductoId);
            if (producto == null)
                throw new ValidacionException($"El producto con id {item.ProductoId} no existe");
            if (!producto.Activo || producto.Stock < item.Cantidad)
                throw new ValidacionException($"Stock insuficiente o producto inactivo: {producto.Nombre}");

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
        }

        decimal costoEnvio = subtotal < 999m ? 99m : 0m;
        decimal total = subtotal + costoEnvio;

        string folio;
        do
        {
            string aleatorio = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            folio = $"PED-{DateTime.Now:yyyyMMdd}-{aleatorio}";
        }
        while (_pedidoRepository.ObtenerTodos().Any(p => p.Folio == folio));

        var nuevoPedido = new Pedido
        {
            Folio = folio,
            UsuarioId = usuarioId,
            DireccionId = direccionId,
            Fecha = DateTime.Now,
            Subtotal = subtotal,
            CostoEnvio = costoEnvio,
            Total = total,
            MetodoPago = metodoPago,
            Estado = EstadosPedido.Pendiente,
            Detalles = detallesPedido
        };

        // TODO Fase 7: sustituir estas escrituras por una transacción de base de datos.
        var pedidoCreado = _pedidoRepository.Agregar(nuevoPedido);

        foreach (var item in carrito.Detalles)
        {
            var producto = _productoRepository.ObtenerPorId(item.ProductoId)!;
            producto.Stock -= item.Cantidad;
            _productoRepository.Actualizar(producto.Id, producto);
        }
        _carritoRepository.VaciarCarrito(usuarioId);

        return Mapear(pedidoCreado);
    }

    public bool CancelarPedido(int pedidoId, int usuarioId)
    {
        var pedido = _pedidoRepository.ObtenerPorId(pedidoId);
        if (pedido == null || pedido.UsuarioId != usuarioId)
            throw new NoEncontradoException("El pedido no existe");

        if (!pedido.Estado.Equals(EstadosPedido.Pendiente, StringComparison.OrdinalIgnoreCase))
            throw new ConflictoException("Solo se pueden cancelar pedidos en estado Pendiente");

        DevolverStock(pedido);
        return _pedidoRepository.ActualizarEstado(pedidoId, EstadosPedido.Cancelado);
    }

    public bool ActualizarEstado(int pedidoId, string nuevoEstado)
    {
        var estadosValidos = new[] { EstadosPedido.Pendiente, EstadosPedido.Pagado, EstadosPedido.Enviado, EstadosPedido.Entregado, EstadosPedido.Cancelado };
        if (!estadosValidos.Contains(nuevoEstado, StringComparer.OrdinalIgnoreCase))
            throw new ValidacionException("El estado del pedido no es válido");

        var pedido = _pedidoRepository.ObtenerPorId(pedidoId);
        if (pedido == null)
            throw new NoEncontradoException("El pedido no existe");

        var transiciones = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            [EstadosPedido.Pendiente] = new[] { EstadosPedido.Pagado, EstadosPedido.Cancelado },
            [EstadosPedido.Pagado] = new[] { EstadosPedido.Enviado, EstadosPedido.Cancelado },
            [EstadosPedido.Enviado] = new[] { EstadosPedido.Entregado },
            [EstadosPedido.Entregado] = Array.Empty<string>(),
            [EstadosPedido.Cancelado] = Array.Empty<string>()
        };

        if (!transiciones.TryGetValue(pedido.Estado, out var destinos) ||
            !destinos.Contains(nuevoEstado, StringComparer.OrdinalIgnoreCase))
            throw new ConflictoException($"No se puede pasar de {pedido.Estado} a {nuevoEstado}");

        bool vaACancelarse = nuevoEstado.Equals(EstadosPedido.Cancelado, StringComparison.OrdinalIgnoreCase);
        if (vaACancelarse)
        {
            DevolverStock(pedido);
        }

        return _pedidoRepository.ActualizarEstado(pedidoId, nuevoEstado);
    }

    public ResumenAdminRespuestaDto ObtenerResumenAdmin()
    {
        var pedidos = _pedidoRepository.ObtenerTodos();
        int totalPedidos = pedidos.Count;

        decimal ventasTotales = pedidos
            .Where(p => p.Estado.Equals(EstadosPedido.Pagado, StringComparison.OrdinalIgnoreCase)
                || p.Estado.Equals(EstadosPedido.Enviado, StringComparison.OrdinalIgnoreCase)
                || p.Estado.Equals(EstadosPedido.Entregado, StringComparison.OrdinalIgnoreCase))
            .Sum(p => p.Total);

        var productosStockBajo = _productoRepository
            .ObtenerTodos()
            .Where(p => p.Activo && p.Stock <= 5)
            .ToList();

        return new ResumenAdminRespuestaDto
        {
            TotalPedidos = totalPedidos,
            VentasTotales = ventasTotales,
            ProductosStockBajo = productosStockBajo.Select(p => new ProductoStockBajoRespuestaDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Stock = p.Stock
            }).ToList()
        };
    }

    private PedidoRespuestaDto Mapear(Pedido pedido)
    {
        var direccion = _direccionRepository.ObtenerPorId(pedido.DireccionId);
        var direccionDto = direccion == null
            ? new PedidoDireccionRespuestaDto { Id = pedido.DireccionId }
            : new PedidoDireccionRespuestaDto
            {
                Id = pedido.DireccionId,
                Calle = direccion.Calle,
                NumeroExterior = direccion.NumeroExterior,
                NumeroInterior = direccion.NumeroInterior,
                Colonia = direccion.Colonia,
                Ciudad = direccion.Ciudad,
                Estado = direccion.Estado,
                CodigoPostal = direccion.CodigoPostal,
                Referencias = direccion.Referencias
            };

        var detalles = pedido.Detalles.Select(detalle =>
        {
            var producto = _productoRepository.ObtenerPorId(detalle.ProductoId);
            return new PedidoDetalleRespuestaDto
            {
                ProductoId = detalle.ProductoId,
                Nombre = producto?.Nombre ?? "",
                Cantidad = detalle.Cantidad,
                PrecioUnitario = detalle.PrecioUnitario,
                Subtotal = detalle.Subtotal
            };
        }).ToList();

        return new PedidoRespuestaDto
        {
            Id = pedido.Id,
            Folio = pedido.Folio,
            Fecha = pedido.Fecha,
            Subtotal = pedido.Subtotal,
            CostoEnvio = pedido.CostoEnvio,
            Total = pedido.Total,
            MetodoPago = pedido.MetodoPago,
            Estado = pedido.Estado,
            Direccion = direccionDto,
            Detalles = detalles
        };
    }

    private PedidoAdminRespuestaDto MapearAdmin(Pedido pedido)
    {
        var pedidoDto = Mapear(pedido);
        var usuario = _usuarioRepository.ObtenerPorId(pedido.UsuarioId);
        return new PedidoAdminRespuestaDto
        {
            Id = pedidoDto.Id,
            Folio = pedidoDto.Folio,
            Fecha = pedidoDto.Fecha,
            Subtotal = pedidoDto.Subtotal,
            CostoEnvio = pedidoDto.CostoEnvio,
            Total = pedidoDto.Total,
            MetodoPago = pedidoDto.MetodoPago,
            Estado = pedidoDto.Estado,
            Direccion = pedidoDto.Direccion,
            Detalles = pedidoDto.Detalles,
            Cliente = usuario == null
                ? new PedidoClienteRespuestaDto()
                : new PedidoClienteRespuestaDto
                {
                    Id = usuario.Id,
                    Nombre = usuario.Nombre,
                    Apellidos = usuario.Apellidos,
                    Email = usuario.Email
                }
        };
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