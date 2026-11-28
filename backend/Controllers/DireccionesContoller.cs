using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;

namespace E_Commerce_Full_Stack_main.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DireccionesController : ControllerBase
{
    private readonly IDireccionService _service;

    public DireccionesController(IDireccionService service)
    {
        _service = service;
    }

    // GET: api/direcciones?usuarioId=1
    [HttpGet]
    [ProducesResponseType(typeof(List<Direccion>), 200)]
    [ProducesResponseType(400)]
    public IActionResult ObtenerPorUsuario([FromQuery] int usuarioId)
    {
        if (usuarioId <= 0)
        {
            return BadRequest(new { mensaje = "El usuarioId es obligatorio" });
        }

        return Ok(_service.ObtenerPorUsuarioId(usuarioId));
    }

    // GET: api/direcciones/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Direccion), 200)]
    [ProducesResponseType(404)]
    public IActionResult ObtenerPorId(int id)
    {
        var direccion = _service.ObtenerPorId(id);
        if (direccion == null)
        {
            return NotFound();
        }
        return Ok(direccion);
    }

    // POST: api/direcciones
    [HttpPost]
    [ProducesResponseType(typeof(Direccion), 201)]
    [ProducesResponseType(400)]
    public IActionResult Agregar([FromBody] Direccion direccion)
    {
        try
        {
            var creada = _service.Agregar(direccion);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = creada.Id },
                creada
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // PUT: api/direcciones/5?usuarioId=1
    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult Actualizar(int id, [FromQuery] int usuarioId, [FromBody] Direccion direccion)
    {
        try
        {
            if (!_service.Actualizar(id, usuarioId, direccion))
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

    // DELETE: api/direcciones/5?usuarioId=1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public IActionResult Eliminar(int id, [FromQuery] int usuarioId)
    {
        if (!_service.Eliminar(id, usuarioId))
        {
            return NotFound();
        }
        return NoContent();
    }
}