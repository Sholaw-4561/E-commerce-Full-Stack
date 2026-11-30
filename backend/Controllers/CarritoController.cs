using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Exceptions;

namespace E_Commerce_Full_Stack_main.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarritoController : ControllerBase
{
    private readonly ICarritoService _service;

    public CarritoController(ICarritoService service)
    {
        _service = service;
    }

    // GET: api/carrito?usuarioId=1
    [HttpGet]
    [ProducesResponseType(typeof(CarritoRespuestaDto), 200)]
    [ProducesResponseType(400)]
    public IActionResult ObtenerCarrito([FromQuery] int usuarioId)
    {
        return Ok(_service.ObtenerPorUsuarioId(usuarioId));
    }

    // POST: api/carrito/items
    [HttpPost("items")]
    [ProducesResponseType(typeof(CarritoRespuestaDto), 201)]
    [ProducesResponseType(400)]
    public IActionResult AgregarItem([FromBody] AgregarItemCarritoDto dto)
    {
        var carrito = _service.AgregarItem(dto.UsuarioId, dto.ProductoId, dto.Cantidad);
        return StatusCode(StatusCodes.Status201Created, carrito);
    }

    // PUT: api/carrito/items/5
    [HttpPut("items/{detalleId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult ActualizarCantidad(int detalleId, [FromBody] ActualizarCantidadCarritoDto dto)
    {
        return Ok(_service.ActualizarCantidad(dto.UsuarioId, detalleId, dto.Cantidad));
    }

    // DELETE: api/carrito/items/5?usuarioId=1
    [HttpDelete("items/{detalleId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult EliminarItem(int detalleId, [FromQuery] int usuarioId)
    {
        if (!_service.EliminarItem(usuarioId, detalleId))
        {
            throw new NoEncontradoException("El artículo del carrito no existe");
        }
        return NoContent();
    }
}