using E_Commerce_Full_Stack_main.Constantes;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Full_Stack_main.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly ICarritoRepository _carritoRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IDireccionRepository _direccionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        ICarritoRepository carritoRepository,
        IProductoRepository productoRepository,
        IDireccionRepository direccionRepository,
        IUnitOfWork unitOfWork)
    {
        _pedidoRepository = pedidoRepository;
        _carritoRepository = carritoRepository;
        _productoRepository = productoRepository;
        _direccionRepository = direccionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<PedidoAdminRespuestaDto>> ObtenerTodosAsync(string? estado = null)
    {
        string? estadoCanonico = string.IsNullOrWhiteSpace(estado) ? null : ObtenerEstadoCanonico(estado);
        var pedidos = await _pedidoRepository.ObtenerTodosAsync(estadoCanonico);
        return pedidos.Select(MapearAdmin).ToList();
    }

    public async Task<List<PedidoRespuestaDto>> ObtenerPorUsuarioIdAsync(int usuarioId)
    {
        ValidarUsuario(usuarioId);
        var pedidos = await _pedidoRepository.ObtenerPorUsuarioIdAsync(usuarioId);
        return pedidos.Select(Mapear).ToList();
    }

    public async Task<PedidoRespuestaDto?> ObtenerPorIdAsync(int id, int? usuarioId = null)
    {
        var pedido = await _pedidoRepository.ObtenerPorIdAsync(id);
        if (pedido is null || (usuarioId.HasValue && pedido.UsuarioId != usuarioId.Value))
        {
            throw new NoEncontradoException("El pedido no existe");
        }

        return Mapear(pedido);
    }

    public async Task<PedidoRespuestaDto> CrearDesdeCarritoAsync(int usuarioId, int direccionId, string metodoPago)
    {
        for (int intento = 1; ; intento++)
        {
            int pedidoId = 0;
            try
            {
                await _unitOfWork.EjecutarEnTransaccionAsync(async () =>
                {
                    ValidarUsuario(usuarioId);
                    if (direccionId <= 0)
                    {
                        throw new ValidacionException("La dirección es obligatoria");
                    }
                    if (metodoPago is not (MetodosPago.Tarjeta or MetodosPago.Transferencia or MetodosPago.ContraEntrega))
                    {
                        throw new ValidacionException("El método de pago no es válido");
                    }

                    var direccion = await _direccionRepository.ObtenerPorIdAsync(direccionId);
                    if (direccion is null || direccion.UsuarioId != usuarioId)
                    {
                        throw new NoEncontradoException("La dirección seleccionada no existe");
                    }

                    var carrito = await _carritoRepository.ObtenerParaCheckoutAsync(usuarioId);
                    if (carrito.Items.Count == 0)
                    {
                        throw new ValidacionException("El carrito está vacío");
                    }

                    var detallesPedido = new List<DetallePedido>();
                    var productosParaDescontar = new List<(int ProductoId, int Cantidad, string Nombre)>();
                    decimal subtotal = 0;

                    // Tomar los productos en el mismo orden reduce interbloqueos entre pedidos.
                    foreach (var item in carrito.Items.OrderBy(item => item.ProductoId))
                    {
                        if (item.Cantidad <= 0)
                        {
                            throw new ValidacionException("La cantidad del carrito no es válida");
                        }

                        var producto = await _productoRepository.ObtenerPorIdAsync(
                            item.ProductoId,
                            incluirInactivos: true);
                        if (producto is null)
                        {
                            throw new ValidacionException($"El producto con id {item.ProductoId} no existe");
                        }
                        if (!producto.Categoria.Activa)
                        {
                            throw new ValidacionException($"La categoría del producto {producto.Nombre} está inactiva");
                        }

                        decimal subtotalDetalle = producto.Precio * item.Cantidad;
                        subtotal += subtotalDetalle;
                        productosParaDescontar.Add((producto.Id, item.Cantidad, producto.Nombre));
                        detallesPedido.Add(new DetallePedido
                        {
                            ProductoId = producto.Id,
                            Cantidad = item.Cantidad,
                            PrecioUnitario = producto.Precio,
                            Subtotal = subtotalDetalle
                        });
                    }

                    decimal costoEnvio = subtotal < 999m ? 99m : 0m;
                    var ahora = DateTime.UtcNow;
                    var pedido = new Pedido
                    {
                        Folio = await CrearFolioDisponibleAsync(ahora),
                        UsuarioId = usuarioId,
                        DireccionId = direccionId,
                        Fecha = ahora,
                        Subtotal = subtotal,
                        CostoEnvio = costoEnvio,
                        Total = subtotal + costoEnvio,
                        MetodoPago = metodoPago,
                        Estado = EstadosPedido.Pendiente,
                        Detalles = detallesPedido
                    };

                    // Pedido, descuentos y vaciado se confirman juntos o se revierten juntos.
                    await _pedidoRepository.AgregarAsync(pedido);
                    await _unitOfWork.GuardarCambiosAsync();

                    foreach (var producto in productosParaDescontar)
                    {
                        int filasActualizadas = await _productoRepository.DescontarStockSiHayAsync(
                            producto.ProductoId,
                            producto.Cantidad);
                        if (filasActualizadas == 0)
                        {
                            var actual = await _productoRepository.ObtenerPorIdAsync(producto.ProductoId, incluirInactivos: true);
                            if (actual is not null && !actual.Categoria.Activa)
                            {
                                throw new ValidacionException($"La categoría del producto {producto.Nombre} está inactiva");
                            }
                            throw new ValidacionException(
                                $"Stock insuficiente o producto inactivo: {producto.Nombre}");
                        }
                    }

                    if (!await _carritoRepository.VaciarCarritoAsync(usuarioId))
                    {
                        throw new InvalidOperationException("No se pudo vaciar el carrito durante el checkout");
                    }

                    await _unitOfWork.GuardarCambiosAsync();
                    pedidoId = pedido.Id;
                });

                var pedidoGuardado = await _pedidoRepository.ObtenerPorIdAsync(pedidoId)
                    ?? throw new InvalidOperationException("No se encontró el pedido recién creado");
                return Mapear(pedidoGuardado);
            }
            catch (DbUpdateException exception) when (intento < 3 && EsDuplicadoFolio(exception))
            {
                // El UnitOfWork revierte y limpia el seguimiento antes de reintentar el folio.
            }
        }
    }

    public async Task<bool> CancelarPedidoAsync(int pedidoId, int usuarioId)
    {
        ValidarUsuario(usuarioId);
        await _unitOfWork.EjecutarEnTransaccionAsync(async () =>
        {
            var pedido = await _pedidoRepository.ObtenerPorIdAsync(pedidoId);
            if (pedido is null || pedido.UsuarioId != usuarioId)
            {
                throw new NoEncontradoException("El pedido no existe");
            }
            if (!pedido.Estado.Equals(EstadosPedido.Pendiente, StringComparison.OrdinalIgnoreCase))
            {
                throw new ConflictoException("Solo se pueden cancelar pedidos en estado Pendiente");
            }

            await CambiarEstadoYDevolverStockAsync(pedido, EstadosPedido.Cancelado);
        });
        return true;
    }

    public async Task<bool> ActualizarEstadoAsync(int pedidoId, string nuevoEstado)
    {
        string destino = ObtenerEstadoCanonico(nuevoEstado);
        await _unitOfWork.EjecutarEnTransaccionAsync(async () =>
        {
            var pedido = await _pedidoRepository.ObtenerPorIdAsync(pedidoId);
            if (pedido is null)
            {
                throw new NoEncontradoException("El pedido no existe");
            }

            var destinos = pedido.Estado switch
            {
                EstadosPedido.Pendiente => new[] { EstadosPedido.Pagado, EstadosPedido.Cancelado },
                EstadosPedido.Pagado => new[] { EstadosPedido.Enviado, EstadosPedido.Cancelado },
                EstadosPedido.Enviado => new[] { EstadosPedido.Entregado },
                EstadosPedido.Entregado => Array.Empty<string>(),
                EstadosPedido.Cancelado => Array.Empty<string>(),
                _ => Array.Empty<string>()
            };

            if (!destinos.Contains(destino, StringComparer.OrdinalIgnoreCase))
            {
                throw new ConflictoException($"No se puede pasar de {pedido.Estado} a {destino}");
            }

            await CambiarEstadoYDevolverStockAsync(pedido, destino);
        });
        return true;
    }

    public async Task<ResumenAdminRespuestaDto> ObtenerResumenAdminAsync()
    {
        var pedidos = await _pedidoRepository.ObtenerTodosAsync();
        var productosStockBajo = await _productoRepository.ObtenerStockBajoAsync(5);

        decimal ventasTotales = pedidos
            .Where(pedido => pedido.Estado.Equals(EstadosPedido.Pagado, StringComparison.OrdinalIgnoreCase)
                || pedido.Estado.Equals(EstadosPedido.Enviado, StringComparison.OrdinalIgnoreCase)
                || pedido.Estado.Equals(EstadosPedido.Entregado, StringComparison.OrdinalIgnoreCase))
            .Sum(pedido => pedido.Total);

        return new ResumenAdminRespuestaDto
        {
            TotalPedidos = pedidos.Count,
            VentasTotales = ventasTotales,
            ProductosStockBajo = productosStockBajo.Select(producto => new ProductoStockBajoRespuestaDto
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Stock = producto.Stock
            }).ToList()
        };
    }

    private async Task CambiarEstadoYDevolverStockAsync(Pedido pedido, string destino)
    {
        // Solo quien cambia el estado leído puede devolver las unidades.
        int filasActualizadas = await _pedidoRepository.CambiarEstadoSiAsync(
            pedido.Id,
            pedido.Estado,
            destino);
        if (filasActualizadas == 0)
        {
            throw new ConflictoException("El pedido cambió de estado, vuelve a intentarlo");
        }

        if (destino == EstadosPedido.Cancelado)
        {
            foreach (var detalle in pedido.Detalles.OrderBy(detalle => detalle.ProductoId))
            {
                int filasProducto = await _productoRepository.AumentarStockAsync(
                    detalle.ProductoId,
                    detalle.Cantidad);
                if (filasProducto == 0)
                {
                    throw new InvalidOperationException("No se encontró un producto asociado al pedido");
                }
            }
        }
    }

    private async Task<string> CrearFolioDisponibleAsync(DateTime fecha)
    {
        string folio;
        do
        {
            string aleatorio = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            folio = $"PED-{fecha:yyyyMMdd}-{aleatorio}";
        }
        while (await _pedidoRepository.ExisteFolioAsync(folio));

        return folio;
    }

    private static bool EsDuplicadoFolio(DbUpdateException exception)
    {
        for (Exception? actual = exception; actual is not null; actual = actual.InnerException)
        {
            if (actual is SqlException sqlException &&
                sqlException.Number is 2601 or 2627 &&
                sqlException.Message.Contains("IX_Pedidos_Folio", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static string ObtenerEstadoCanonico(string estado)
    {
        var estados = new[]
        {
            EstadosPedido.Pendiente,
            EstadosPedido.Pagado,
            EstadosPedido.Enviado,
            EstadosPedido.Entregado,
            EstadosPedido.Cancelado
        };

        return estados.FirstOrDefault(valor => valor.Equals(estado, StringComparison.OrdinalIgnoreCase))
            ?? throw new ValidacionException("El estado del pedido no es válido");
    }

    private static void ValidarUsuario(int usuarioId)
    {
        if (usuarioId <= 0)
        {
            throw new ValidacionException("El usuario es obligatorio");
        }
    }

    private static PedidoRespuestaDto Mapear(Pedido pedido)
    {
        var direccion = pedido.Direccion;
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
            Direccion = new PedidoDireccionRespuestaDto
            {
                Id = direccion.Id,
                Calle = direccion.Calle,
                NumeroExterior = direccion.NumeroExterior,
                NumeroInterior = direccion.NumeroInterior,
                Colonia = direccion.Colonia,
                Ciudad = direccion.Ciudad,
                Estado = direccion.Estado,
                CodigoPostal = direccion.CodigoPostal,
                Referencias = direccion.Referencias
            },
            Detalles = pedido.Detalles.Select(detalle => new PedidoDetalleRespuestaDto
            {
                ProductoId = detalle.ProductoId,
                Nombre = detalle.Producto.Nombre,
                ImagenUrl = detalle.Producto.ImagenUrl,
                Cantidad = detalle.Cantidad,
                PrecioUnitario = detalle.PrecioUnitario,
                Subtotal = detalle.Subtotal
            }).ToList()
        };
    }

    private static PedidoAdminRespuestaDto MapearAdmin(Pedido pedido)
    {
        var pedidoDto = Mapear(pedido);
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
            Cliente = new PedidoClienteRespuestaDto
            {
                Id = pedido.Usuario.Id,
                Nombre = pedido.Usuario.Nombre,
                Apellidos = pedido.Usuario.Apellidos,
                Email = pedido.Usuario.Email
            }
        };
    }
}
