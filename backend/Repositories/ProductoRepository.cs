using E_Commerce_Full_Stack_main.Data;
using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Full_Stack_main.Repositories;

public class ProductoRepository(TiendaDbContext context) : IProductoRepository
{
    public Task<List<Producto>> ObtenerTodosAsync(
        int? categoriaId = null,
        string? buscar = null,
        bool incluirInactivos = false)
    {
        var consulta = context.Productos.AsNoTracking().Include(producto => producto.Categoria).AsQueryable();

        if (!incluirInactivos)
        {
            consulta = consulta.Where(producto => producto.Activo && producto.Categoria.Activa);
        }

        if (categoriaId.HasValue)
        {
            consulta = consulta.Where(producto => producto.CategoriaId == categoriaId.Value);
        }

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var termino = buscar.Trim().ToLower();
            consulta = consulta.Where(producto =>
                producto.Nombre.ToLower().Contains(termino) ||
                producto.Descripcion.ToLower().Contains(termino));
        }

        return consulta.OrderBy(producto => producto.Id).ToListAsync();
    }

    public Task<List<Producto>> ObtenerStockBajoAsync(int stockMaximo)
    {
        return context.Productos
            .AsNoTracking()
            .Where(producto => producto.Activo && producto.Stock <= stockMaximo)
            .OrderBy(producto => producto.Id)
            .ToListAsync();
    }

    public Task<Producto?> ObtenerPorIdAsync(int id, bool incluirInactivos = false)
    {
        var consulta = context.Productos
            .AsNoTracking()
            .Include(producto => producto.Categoria)
            .Where(producto => producto.Id == id);
        if (!incluirInactivos)
        {
            consulta = consulta.Where(producto => producto.Activo && producto.Categoria.Activa);
        }

        return consulta.FirstOrDefaultAsync();
    }

    public Task AgregarAsync(Producto nuevo)
    {
        context.Productos.Add(nuevo);
        return Task.CompletedTask;
    }

    public Task ActualizarAsync(int id, Producto actualizado)
    {
        var producto = new Producto
        {
            Id = id,
            Nombre = actualizado.Nombre,
            Descripcion = actualizado.Descripcion,
            Precio = actualizado.Precio,
            Stock = actualizado.Stock,
            ImagenUrl = actualizado.ImagenUrl,
            CategoriaId = actualizado.CategoriaId,
            Activo = actualizado.Activo,
            FechaAlta = actualizado.FechaAlta
        };
        context.Attach(producto);
        context.Entry(producto).State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public Task<int> DescontarStockSiHayAsync(int id, int cantidad)
    {
        return context.Productos
            .Where(producto =>
                producto.Id == id &&
                producto.Activo &&
                producto.Categoria.Activa &&
                producto.Stock >= cantidad)
            .ExecuteUpdateAsync(actualizacion => actualizacion
                .SetProperty(producto => producto.Stock, producto => producto.Stock - cantidad));
    }

    public Task<int> AumentarStockAsync(int id, int cantidad)
    {
        return context.Productos
            .Where(producto => producto.Id == id)
            .ExecuteUpdateAsync(actualizacion => actualizacion
                .SetProperty(producto => producto.Stock, producto => producto.Stock + cantidad));
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var producto = await context.Productos.FirstOrDefaultAsync(item => item.Id == id);
        if (producto is null)
        {
            return false;
        }

        producto.Activo = false;
        return true;
    }
}
