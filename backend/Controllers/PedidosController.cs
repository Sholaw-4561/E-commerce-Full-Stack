using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Exceptions;

namespace E_Commerce_Full_Stack_main.Controllers;

[ApiController]
[Route("api")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _service;

    public PedidosController(IPedidoService service)
    {
        _service = service;
    }

    // TODO Fase 6: obtener usuarioId del claim del token en un único punto.
    private int ObtenerUsuarioIdActual(int usuarioId)
    {
        if (usuarioId <= 0)
            throw new ValidacionException("El usuario es obligatorio");
        return usuarioId;
    }

    // POST: api/pedidos
    [HttpPost("pedidos")]
    [ProducesResponseType(typeof(Pedido), 201)]
    [ProducesResponseType(400)]
    public IActionResult CrearPedido([FromBody] CrearPedidoDto dto)
    {
        var usuarioId = ObtenerUsuarioIdActual(dto.UsuarioId);
        var creado = _service.CrearDesdeCarrito(usuarioId, dto.DireccionId, dto.MetodoPago);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    // GET: api/pedidos?usuarioId=1
    [HttpGet("pedidos")]
    [ProducesResponseType(typeof(List<Pedido>), 200)]
    [ProducesResponseType(400)]
    public IActionResult ObtenerMisPedidos([FromQuery] int usuarioId)
    {
        usuarioId = ObtenerUsuarioIdActual(usuarioId);
        return Ok(_service.ObtenerPorUsuarioId(usuarioId));
    }

    // GET: api/pedidos/5
    [HttpGet("pedidos/{id:int}")]
    [ProducesResponseType(typeof(Pedido), 200)]
    [ProducesResponseType(404)]
    public IActionResult ObtenerPorId(int id, [FromQuery] int usuarioId)
    {
        usuarioId = ObtenerUsuarioIdActual(usuarioId);
        var pedido = _service.ObtenerPorId(id, usuarioId);
        if (pedido == null)
        {
            throw new NoEncontradoException("El pedido no existe");
        }
        return Ok(pedido);
    }

    // PUT: api/pedidos/5/cancelar?usuarioId=1
    [HttpPut("pedidos/{id:int}/cancelar")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult CancelarPedido(int id, [FromQuery] int usuarioId)
    {
        usuarioId = ObtenerUsuarioIdActual(usuarioId);
        if (!_service.CancelarPedido(id, usuarioId))
        {
            throw new NoEncontradoException("El pedido no existe");
        }
        return NoContent();
    }

    // GET: api/admin/pedidos?estado=
    [HttpGet("admin/pedidos")]
    [ProducesResponseType(typeof(List<Pedido>), 200)]
    public IActionResult ObtenerTodosAdmin([FromQuery] string? estado = null)
    {
        return Ok(_service.ObtenerTodos(estado));
    }

    // PUT: api/admin/pedidos/5/estado
    [HttpPut("admin/pedidos/{id:int}/estado")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult CambiarEstadoAdmin(int id, [FromBody] CambiarEstadoPedidoDto dto)
    {
        if (!_service.ActualizarEstado(id, dto.NuevoEstado))
        {
            throw new NoEncontradoException("El pedido no existe");
        }
        return NoContent();
    }

    // GET: api/admin/resumen
    [HttpGet("admin/resumen")]
    [ProducesResponseType(200)]
    public IActionResult ObtenerResumenAdmin()
    {
        var resumen = _service.ObtenerResumenAdmin();

        return Ok(new
        {
            totalPedidos = resumen.TotalPedidos,
            ventasTotales = resumen.VentasTotales,
            productosStockBajo = resumen.ProductosStockBajo
        });
    }
}