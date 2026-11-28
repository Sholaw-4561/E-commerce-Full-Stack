using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface ICarritoService
{
    Carrito ObtenerPorUsuarioId(int usuarioId);
    DetalleCarrito AgregarItem(int usuarioId, int productoId, int cantidad);
    bool ActualizarCantidad(int usuarioId, int detalleId, int cantidad);
    bool EliminarItem(int usuarioId, int detalleId);
    bool VaciarCarrito(int usuarioId);
    (decimal Subtotal, decimal CostoEnvio, decimal Total) CalcularTotales(Carrito carrito);
}