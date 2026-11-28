using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Services;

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
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public IActionResult ObtenerCarrito([FromQuery] int usuarioId)
    {
        try
        {
            var carrito = _service.ObtenerPorUsuarioId(usuarioId);
            var totales = _service.CalcularTotales(carrito);

            return Ok(new
            {
                carrito.Id,
                carrito.UsuarioId,
                carrito.FechaActualizacion,
                items = carrito.Detalles,
                subtotal = totales.Subtotal,
                costoEnvio = totales.CostoEnvio,
                total = totales.Total
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // POST: api/carrito/items
    [HttpPost("items")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public IActionResult AgregarItem([FromBody] AgregarItemCarritoDto dto)
    {
        try
        {
            var detalle = _service.AgregarItem(dto.UsuarioId, dto.ProductoId, dto.Cantidad);
            var carritoActualizado = _service.ObtenerPorUsuarioId(dto.UsuarioId);
            var totales = _service.CalcularTotales(carritoActualizado);

            return Ok(new
            {
                itemAgregado = detalle,
                carritoId = carritoActualizado.Id,
                items = carritoActualizado.Detalles,
                subtotal = totales.Subtotal,
                costoEnvio = totales.CostoEnvio,
                total = totales.Total
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // PUT: api/carrito/items/5
    [HttpPut("items/{detalleId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult ActualizarCantidad(int detalleId, [FromBody] ActualizarCantidadCarritoDto dto)
    {
        try
        {
            if (!_service.ActualizarCantidad(dto.UsuarioId, detalleId, dto.Cantidad))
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

    // DELETE: api/carrito/items/5?usuarioId=1
    [HttpDelete("items/{detalleId:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult EliminarItem(int detalleId, [FromQuery] int usuarioId)
    {
        try
        {
            if (!_service.EliminarItem(usuarioId, detalleId))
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
}