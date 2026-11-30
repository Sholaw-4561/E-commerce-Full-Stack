using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface ICarritoRepository
{
    Task<Carrito> ObtenerPorUsuarioIdAsync(int usuarioId);
    Task<Carrito> ObtenerParaCheckoutAsync(int usuarioId);
    Task AgregarAsync(Carrito carrito);
    Task AgregarOActualizarItemAsync(int usuarioId, int productoId, int cantidad);
    Task<bool> ActualizarCantidadAsync(int usuarioId, int detalleId, int cantidad);
    Task<bool> EliminarItemAsync(int usuarioId, int detalleId);
    Task<bool> VaciarCarritoAsync(int usuarioId);
}