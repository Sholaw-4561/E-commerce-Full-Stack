using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Constantes;
using Microsoft.AspNetCore.Authorization;

namespace E_Commerce_Full_Stack_main.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _service;
    private readonly IUsuarioActualService _usuarioActual;

    public PedidosController(IPedidoService service, IUsuarioActualService usuarioActual)
    {
        _service = service;
        _usuarioActual = usuarioActual;
    }

    [HttpPost("pedidos")]
    [ProducesResponseType(typeof(PedidoRespuestaDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CrearPedido([FromBody] CrearPedidoDto dto)
    {
        var usuarioId = _usuarioActual.ObtenerId();
        var creado = await _service.CrearDesdeCarritoAsync(usuarioId, dto.DireccionId, dto.MetodoPago);
        return StatusCode(StatusCodes.Status201Created, creado);
    }

    [HttpGet("pedidos")]
    [ProducesResponseType(typeof(List<PedidoRespuestaDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> ObtenerMisPedidos()
    {
        return Ok(await _service.ObtenerPorUsuarioIdAsync(_usuarioActual.ObtenerId()));
    }

    [HttpGet("pedidos/{id:int}")]
    [ProducesResponseType(typeof(PedidoRespuestaDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var pedido = await _service.ObtenerPorIdAsync(id, _usuarioActual.ObtenerId());
        if (pedido == null)
        {
            throw new NoEncontradoException("El pedido no existe");
        }
        return Ok(pedido);
    }

    [HttpPut("pedidos/{id:int}/cancelar")]
    [ProducesResponseType(typeof(PedidoRespuestaDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CancelarPedido(int id)
    {
        var usuarioId = _usuarioActual.ObtenerId();
        if (!await _service.CancelarPedidoAsync(id, usuarioId))
            throw new NoEncontradoException("El pedido no existe");
        var pedido = await _service.ObtenerPorIdAsync(id, usuarioId);
        return Ok(pedido);
    }

    // GET: api/admin/pedidos?estado=
    [HttpGet("admin/pedidos")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(typeof(List<PedidoAdminRespuestaDto>), 200)]
    public async Task<IActionResult> ObtenerTodosAdmin([FromQuery] string? estado = null)
    {
        return Ok(await _service.ObtenerTodosAsync(estado));
    }

    // PUT: api/admin/pedidos/5/estado
    [HttpPut("admin/pedidos/{id:int}/estado")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(typeof(PedidoRespuestaDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CambiarEstadoAdmin(int id, [FromBody] CambiarEstadoPedidoDto dto)
    {
        if (!await _service.ActualizarEstadoAsync(id, dto.Estado))
        {
            throw new NoEncontradoException("El pedido no existe");
        }
        var pedido = await _service.ObtenerPorIdAsync(id);
        return Ok(pedido);
    }

    // GET: api/admin/resumen
    [HttpGet("admin/resumen")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(200)]
    public async Task<IActionResult> ObtenerResumenAdmin()
    {
        return Ok(await _service.ObtenerResumenAdminAsync());
    }
}