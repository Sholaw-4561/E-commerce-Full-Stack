using E_Commerce_Full_Stack_main.Data;
using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Full_Stack_main.Repositories;

public class DireccionRepository(TiendaDbContext context) : IDireccionRepository
{
    public Task<List<Direccion>> ObtenerPorUsuarioIdAsync(int usuarioId)
    {
        return context.Direcciones
            .AsNoTracking()
            .Where(direccion => direccion.UsuarioId == usuarioId)
            .OrderBy(direccion => direccion.Id)
            .ToListAsync();
    }

    public Task<Direccion?> ObtenerPorIdAsync(int id)
    {
        return context.Direcciones.AsNoTracking().FirstOrDefaultAsync(direccion => direccion.Id == id);
    }

    public Task<bool> TienePedidosAsync(int id)
    {
        return context.Pedidos.AnyAsync(pedido => pedido.DireccionId == id);
    }

    public Task AgregarAsync(Direccion nueva)
    {
        context.Direcciones.Add(nueva);
        return Task.CompletedTask;
    }

    public Task ActualizarAsync(int id, Direccion actualizada)
    {
        actualizada.Id = id;
        context.Attach(actualizada);
        context.Entry(actualizada).State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var direccion = await context.Direcciones.FirstOrDefaultAsync(item => item.Id == id);
        if (direccion is null)
        {
            return false;
        }

        context.Direcciones.Remove(direccion);
        return true;
    }
}
