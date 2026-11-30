using E_Commerce_Full_Stack_main.Data;
using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Full_Stack_main.Repositories;

public class PedidoRepository(TiendaDbContext context) : IPedidoRepository
{
    private IQueryable<Pedido> ConsultaConRelaciones()
    {
        return context.Pedidos
            .AsNoTracking()
            .Include(pedido => pedido.Usuario)
            .Include(pedido => pedido.Direccion)
            .Include(pedido => pedido.Detalles)
            .ThenInclude(detalle => detalle.Producto);
    }

    public Task<List<Pedido>> ObtenerTodosAsync(string? estado = null)
    {
        var consulta = ConsultaConRelaciones();
        if (!string.IsNullOrWhiteSpace(estado))
        {
            consulta = consulta.Where(pedido => pedido.Estado == estado);
        }

        return consulta.OrderByDescending(pedido => pedido.Id).ToListAsync();
    }

    public Task<List<Pedido>> ObtenerPorUsuarioIdAsync(int usuarioId)
    {
        return ConsultaConRelaciones()
            .Where(pedido => pedido.UsuarioId == usuarioId)
            .OrderByDescending(pedido => pedido.Id)
            .ToListAsync();
    }

    public Task<Pedido?> ObtenerPorIdAsync(int id)
    {
        return ConsultaConRelaciones().FirstOrDefaultAsync(pedido => pedido.Id == id);
    }

    public Task<bool> ExisteFolioAsync(string folio)
    {
        return context.Pedidos.AnyAsync(pedido => pedido.Folio == folio);
    }

    public Task AgregarAsync(Pedido nuevo)
    {
        context.Pedidos.Add(nuevo);
        return Task.CompletedTask;
    }

    public Task<int> CambiarEstadoSiAsync(int id, string estadoLeido, string nuevoEstado)
    {
        return context.Pedidos
            .Where(pedido => pedido.Id == id && pedido.Estado == estadoLeido)
            .ExecuteUpdateAsync(actualizacion => actualizacion
                .SetProperty(pedido => pedido.Estado, nuevoEstado));
    }
}
