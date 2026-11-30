using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface ICarritoRepository
{
    Carrito ObtenerPorUsuarioId(int usuarioId);
    DetalleCarrito AgregarOActualizarItem(int usuarioId, int productoId, int cantidad);
    bool ActualizarCantidad(int usuarioId, int detalleId, int cantidad);
    bool EliminarItem(int usuarioId, int detalleId);
    bool VaciarCarrito(int usuarioId);
}