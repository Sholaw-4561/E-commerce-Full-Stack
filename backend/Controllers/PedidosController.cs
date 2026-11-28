using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;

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

    // POST: api/pedidos
    [HttpPost("pedidos")]
    [ProducesResponseType(typeof(Pedido), 201)]
    [ProducesResponseType(400)]
    public IActionResult CrearPedido([FromBody] CrearPedidoDto dto)
    {
        try
        {
            var creado = _service.CrearDesdeCarrito(dto.UsuarioId, dto.DireccionId, dto.MetodoPago);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = creado.Id },
                creado
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // GET: api/pedidos?usuarioId=1
    [HttpGet("pedidos")]
    [ProducesResponseType(typeof(List<Pedido>), 200)]
    [ProducesResponseType(400)]
    public IActionResult ObtenerMisPedidos([FromQuery] int usuarioId)
    {
        try
        {
            return Ok(_service.ObtenerPorUsuarioId(usuarioId));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // GET: api/pedidos/5
    [HttpGet("pedidos/{id:int}")]
    [ProducesResponseType(typeof(Pedido), 200)]
    [ProducesResponseType(404)]
    public IActionResult ObtenerPorId(int id)
    {
        var pedido = _service.ObtenerPorId(id);
        if (pedido == null)
        {
            return NotFound();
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
        try
        {
            if (!_service.CancelarPedido(id, usuarioId))
            {
                return NotFound();
            }
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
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
        try
        {
            if (!_service.ActualizarEstado(id, dto.NuevoEstado))
            {
                return NotFound();
            }
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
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