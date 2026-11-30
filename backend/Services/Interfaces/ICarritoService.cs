using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Dtos;

namespace E_Commerce_Full_Stack_main.Services;

public interface ICarritoService
{
    Task<CarritoRespuestaDto> ObtenerPorUsuarioIdAsync(int usuarioId);
    Task<CarritoRespuestaDto> AgregarItemAsync(int usuarioId, int productoId, int cantidad);
    Task<CarritoRespuestaDto> ActualizarCantidadAsync(int usuarioId, int detalleId, int cantidad);
    Task<bool> EliminarItemAsync(int usuarioId, int detalleId);
    Task<bool> VaciarCarritoAsync(int usuarioId);
    (decimal Subtotal, decimal CostoEnvio, decimal Total) CalcularTotales(Carrito carrito);
}