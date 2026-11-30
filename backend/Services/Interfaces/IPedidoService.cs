using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Dtos;

namespace E_Commerce_Full_Stack_main.Services;

public interface IPedidoService
{
    List<PedidoAdminRespuestaDto> ObtenerTodos(string? estado = null);
    List<PedidoRespuestaDto> ObtenerPorUsuarioId(int usuarioId);
    PedidoRespuestaDto? ObtenerPorId(int id, int? usuarioId = null);
    PedidoRespuestaDto CrearDesdeCarrito(int usuarioId, int direccionId, string metodoPago);
    bool CancelarPedido(int pedidoId, int usuarioId);
    bool ActualizarEstado(int pedidoId, string nuevoEstado);
    ResumenAdminRespuestaDto ObtenerResumenAdmin();
}