namespace E_Commerce_Full_Stack_main.Repositories;

public interface IUnitOfWork
{
    Task<int> GuardarCambiosAsync();
    Task EjecutarEnTransaccionAsync(Func<Task> operacionAsync);
}
