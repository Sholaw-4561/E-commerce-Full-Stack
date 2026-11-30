using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public interface IPedidoService
{
    List<Pedido> ObtenerTodos(string? estado = null);
    List<Pedido> ObtenerPorUsuarioId(int usuarioId);
    Pedido? ObtenerPorId(int id, int? usuarioId = null);
    Pedido CrearDesdeCarrito(int usuarioId, int direccionId, string metodoPago);
    bool CancelarPedido(int pedidoId, int usuarioId);
    bool ActualizarEstado(int pedidoId, string nuevoEstado);
    (int TotalPedidos, decimal VentasTotales, List<Producto> ProductosStockBajo) ObtenerResumenAdmin();
}