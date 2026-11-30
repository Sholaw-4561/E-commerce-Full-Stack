using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Dtos;

namespace E_Commerce_Full_Stack_main.Services;

public interface ICarritoService
{
    CarritoRespuestaDto ObtenerPorUsuarioId(int usuarioId);
    CarritoRespuestaDto AgregarItem(int usuarioId, int productoId, int cantidad);
    CarritoRespuestaDto ActualizarCantidad(int usuarioId, int detalleId, int cantidad);
    bool EliminarItem(int usuarioId, int detalleId);
    bool VaciarCarrito(int usuarioId);
    (decimal Subtotal, decimal CostoEnvio, decimal Total) CalcularTotales(Carrito carrito);
}