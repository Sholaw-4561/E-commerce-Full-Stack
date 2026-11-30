using E_Commerce_Full_Stack_main.Data;
using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Full_Stack_main.Repositories;

public class UsuarioRepository(TiendaDbContext context) : IUsuarioRepository
{
    public Task<Usuario?> ObtenerPorIdAsync(int id)
    {
        return context.Usuarios.AsNoTracking().FirstOrDefaultAsync(usuario => usuario.Id == id);
    }

    public Task<Usuario?> ObtenerPorEmailAsync(string email)
    {
        return context.Usuarios.AsNoTracking().FirstOrDefaultAsync(usuario => usuario.Email == email);
    }

    public Task AgregarAsync(Usuario nuevoUsuario)
    {
        context.Usuarios.Add(nuevoUsuario);
        return Task.CompletedTask;
    }

    public Task ActualizarAsync(int id, Usuario usuario)
    {
        usuario.Id = id;
        context.Attach(usuario);
        context.Entry(usuario).State = EntityState.Modified;
        return Task.CompletedTask;
    }
}
