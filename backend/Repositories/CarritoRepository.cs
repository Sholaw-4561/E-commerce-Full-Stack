using E_Commerce_Full_Stack_main.Data;
using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Full_Stack_main.Repositories;

public class CarritoRepository(TiendaDbContext context) : ICarritoRepository
{
    public async Task<Carrito> ObtenerPorUsuarioIdAsync(int usuarioId)
    {
        var carrito = await context.Carritos
            .AsNoTracking()
            .Include(item => item.Items)
            .ThenInclude(item => item.Producto)
            .ThenInclude(producto => producto.Categoria)
            .FirstOrDefaultAsync(item => item.UsuarioId == usuarioId);

        return carrito ?? new Carrito
        {
            UsuarioId = usuarioId,
            FechaActualizacion = DateTime.UtcNow
        };
    }

    public async Task<Carrito> ObtenerParaCheckoutAsync(int usuarioId)
    {
        // El bloqueo dura hasta el commit y serializa dos checkouts del mismo carrito.
        var carrito = await context.Carritos
            .FromSqlInterpolated($"SELECT * FROM [Carritos] WITH (UPDLOCK, HOLDLOCK) WHERE [UsuarioId] = {usuarioId}")
            .AsNoTracking()
            .Include(item => item.Items)
            .ThenInclude(item => item.Producto)
            .ThenInclude(producto => producto.Categoria)
            .FirstOrDefaultAsync();

        return carrito ?? new Carrito
        {
            UsuarioId = usuarioId,
            FechaActualizacion = DateTime.UtcNow
        };
    }

    public Task AgregarAsync(Carrito carrito)
    {
        context.Carritos.Add(carrito);
        return Task.CompletedTask;
    }

    public async Task AgregarOActualizarItemAsync(int usuarioId, int productoId, int cantidad)
    {
        var carrito = await context.Carritos
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.UsuarioId == usuarioId);

        if (carrito is null)
        {
            carrito = new Carrito
            {
                UsuarioId = usuarioId,
                FechaActualizacion = DateTime.UtcNow
            };
            context.Carritos.Add(carrito);
        }

        var itemExistente = carrito.Items.FirstOrDefault(item => item.ProductoId == productoId);
        if (itemExistente is null)
        {
            carrito.Items.Add(new DetalleCarrito
            {
                ProductoId = productoId,
                Cantidad = cantidad
            });
        }
        else
        {
            itemExistente.Cantidad += cantidad;
        }

        carrito.FechaActualizacion = DateTime.UtcNow;
    }

    public async Task<bool> ActualizarCantidadAsync(int usuarioId, int detalleId, int cantidad)
    {
        var carrito = await context.Carritos
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.UsuarioId == usuarioId);
        var detalle = carrito?.Items.FirstOrDefault(item => item.Id == detalleId);
        if (carrito is null || detalle is null)
        {
            return false;
        }

        if (cantidad <= 0)
        {
            carrito.Items.Remove(detalle);
        }
        else
        {
            detalle.Cantidad = cantidad;
        }

        carrito.FechaActualizacion = DateTime.UtcNow;
        return true;
    }

    public async Task<bool> EliminarItemAsync(int usuarioId, int detalleId)
    {
        var carrito = await context.Carritos
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.UsuarioId == usuarioId);
        var detalle = carrito?.Items.FirstOrDefault(item => item.Id == detalleId);
        if (carrito is null || detalle is null)
        {
            return false;
        }

        carrito.Items.Remove(detalle);
        carrito.FechaActualizacion = DateTime.UtcNow;
        return true;
    }

    public async Task<bool> VaciarCarritoAsync(int usuarioId)
    {
        var carrito = await context.Carritos
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.UsuarioId == usuarioId);
        if (carrito is null)
        {
            return false;
        }

        carrito.Items.Clear();
        carrito.FechaActualizacion = DateTime.UtcNow;
        return true;
    }
}
