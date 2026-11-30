using E_Commerce_Full_Stack_main.Models;

namespace E_Commerce_Full_Stack_main.Repositories;

public interface IPedidoRepository
{
    Task<List<Pedido>> ObtenerTodosAsync(string? estado = null);
    Task<List<Pedido>> ObtenerPorUsuarioIdAsync(int usuarioId);
    Task<Pedido?> ObtenerPorIdAsync(int id);
    Task<bool> ExisteFolioAsync(string folio);
    Task AgregarAsync(Pedido nuevo);
    Task<int> CambiarEstadoSiAsync(int id, string estadoLeido, string nuevoEstado);
}