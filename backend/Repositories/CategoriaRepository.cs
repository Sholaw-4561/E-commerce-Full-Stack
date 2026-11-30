using E_Commerce_Full_Stack_main.Data;
using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Full_Stack_main.Repositories;

public class CategoriaRepository(TiendaDbContext context) : ICategoriaRepository
{
    public Task<List<Categoria>> ObtenerTodasAsync(bool incluirInactivas = false)
    {
        var consulta = context.Categorias.AsNoTracking();
        if (!incluirInactivas)
        {
            consulta = consulta.Where(categoria => categoria.Activa);
        }

        return consulta.OrderBy(categoria => categoria.Id).ToListAsync();
    }

    public Task<Categoria?> ObtenerPorIdAsync(int id)
    {
        return context.Categorias.AsNoTracking().FirstOrDefaultAsync(categoria => categoria.Id == id);
    }

    public Task AgregarAsync(Categoria nueva)
    {
        context.Categorias.Add(nueva);
        return Task.CompletedTask;
    }

    public Task ActualizarAsync(int id, Categoria actualizada)
    {
        actualizada.Id = id;
        context.Attach(actualizada);
        context.Entry(actualizada).State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var categoria = await context.Categorias.FirstOrDefaultAsync(item => item.Id == id);
        if (categoria is null)
        {
            return false;
        }

        categoria.Activa = false;
        return true;
    }
}
