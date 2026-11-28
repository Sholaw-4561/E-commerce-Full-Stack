using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface IPedidoRepository
{
    List<Pedido> ObtenerTodos(string? estado = null);
    List<Pedido> ObtenerPorUsuarioId(int usuarioId);
    Pedido? ObtenerPorId(int id);
    Pedido Agregar(Pedido nuevo);
    bool ActualizarEstado(int id, string nuevoEstado);
}