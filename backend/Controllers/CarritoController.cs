using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Constantes;
using Microsoft.AspNetCore.Authorization;

namespace E_Commerce_Full_Stack_main.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Cliente)]
public class CarritoController : ControllerBase
{
    private readonly ICarritoService _service;
    private readonly IUsuarioActualService _usuarioActual;

    public CarritoController(ICarritoService service, IUsuarioActualService usuarioActual)
    {
        _service = service;
        _usuarioActual = usuarioActual;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CarritoRespuestaDto), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> ObtenerCarrito()
    {
        return Ok(await _service.ObtenerPorUsuarioIdAsync(_usuarioActual.ObtenerId()));
    }

    [HttpPost("items")]
    [ProducesResponseType(typeof(CarritoRespuestaDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> AgregarItem([FromBody] AgregarItemCarritoDto dto)
    {
        var carrito = await _service.AgregarItemAsync(
            _usuarioActual.ObtenerId(),
            dto.ProductoId,
            dto.Cantidad);
        return StatusCode(StatusCodes.Status201Created, carrito);
    }

    [HttpPut("items/{detalleId:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> ActualizarCantidad(int detalleId, [FromBody] ActualizarCantidadCarritoDto dto)
    {
        return Ok(await _service.ActualizarCantidadAsync(
            _usuarioActual.ObtenerId(),
            detalleId,
            dto.Cantidad));
    }

    [HttpDelete("items/{detalleId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> EliminarItem(int detalleId)
    {
        if (!await _service.EliminarItemAsync(_usuarioActual.ObtenerId(), detalleId))
        {
            throw new NoEncontradoException("El artículo del carrito no existe");
        }
        return NoContent();
    }
}