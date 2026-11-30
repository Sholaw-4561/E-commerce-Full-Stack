using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Data;

public class UnitOfWork(TiendaDbContext context) : IUnitOfWork
{
    public Task<int> GuardarCambiosAsync()
    {
        return context.SaveChangesAsync();
    }

    public async Task EjecutarEnTransaccionAsync(Func<Task> operacionAsync)
    {
        await using var transaccion = await context.Database.BeginTransactionAsync();
        await operacionAsync();
        await transaccion.CommitAsync();
    }
}
