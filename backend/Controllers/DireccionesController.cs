using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Dtos;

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
    [ProducesResponseType(typeof(List<DireccionRespuestaDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> ObtenerPorUsuario([FromQuery] int usuarioId)
    {
        if (usuarioId <= 0)
        {
            throw new ValidacionException("El usuarioId es obligatorio");
        }

        return Ok(await _service.ObtenerPorUsuarioIdAsync(usuarioId));
    }

    // GET: api/direcciones/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DireccionRespuestaDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObtenerPorId(int id, [FromQuery] int usuarioId)
    {
        return Ok(await _service.ObtenerPorIdAsync(id, usuarioId));
    }

    // POST: api/direcciones
    [HttpPost]
    [ProducesResponseType(typeof(DireccionRespuestaDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Agregar([FromQuery] int usuarioId, [FromBody] DireccionDto dto)
    {
        var creada = await _service.AgregarAsync(usuarioId, dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id, usuarioId }, creada);
    }

    // PUT: api/direcciones/5?usuarioId=1
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(DireccionRespuestaDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Actualizar(int id, [FromQuery] int usuarioId, [FromBody] DireccionDto dto)
    {
        if (!await _service.ActualizarAsync(id, usuarioId, dto))
        {
            throw new NoEncontradoException("La dirección no existe");
        }
        var direccionActualizada = await _service.ObtenerPorIdAsync(id, usuarioId);
        return Ok(direccionActualizada);
    }

    // DELETE: api/direcciones/5?usuarioId=1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Eliminar(int id, [FromQuery] int usuarioId)
    {
        if (!await _service.EliminarAsync(id, usuarioId))
        {
            throw new NoEncontradoException("La dirección no existe");
        }
        return NoContent();
    }
}