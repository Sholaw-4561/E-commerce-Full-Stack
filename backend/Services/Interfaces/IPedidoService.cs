using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Dtos;

namespace E_Commerce_Full_Stack_main.Services;

public interface IPedidoService
{
    Task<List<PedidoAdminRespuestaDto>> ObtenerTodosAsync(string? estado = null);
    Task<List<PedidoRespuestaDto>> ObtenerPorUsuarioIdAsync(int usuarioId);
    Task<PedidoRespuestaDto?> ObtenerPorIdAsync(int id, int? usuarioId = null);
    Task<PedidoRespuestaDto> CrearDesdeCarritoAsync(int usuarioId, int direccionId, string metodoPago);
    Task<bool> CancelarPedidoAsync(int pedidoId, int usuarioId);
    Task<bool> ActualizarEstadoAsync(int pedidoId, string nuevoEstado);
    Task<ResumenAdminRespuestaDto> ObtenerResumenAdminAsync();
}