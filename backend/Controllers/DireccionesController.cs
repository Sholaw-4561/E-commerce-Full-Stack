using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Models;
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
    public IActionResult ObtenerPorUsuario([FromQuery] int usuarioId)
    {
        if (usuarioId <= 0)
        {
            throw new ValidacionException("El usuarioId es obligatorio");
        }

        return Ok(_service.ObtenerPorUsuarioId(usuarioId));
    }

    // GET: api/direcciones/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DireccionRespuestaDto), 200)]
    [ProducesResponseType(404)]
    public IActionResult ObtenerPorId(int id)
    {
        var direccion = _service.ObtenerPorId(id);
        if (direccion == null)
        {
            throw new NoEncontradoException("La direccion no existe");
        }
        return Ok(direccion);
    }

    // POST: api/direcciones
    [HttpPost]
    [ProducesResponseType(typeof(DireccionRespuestaDto), 201)]
    [ProducesResponseType(400)]
    public IActionResult Agregar([FromQuery] int usuarioId, [FromBody] DireccionDto dto)
    {
        var creada = _service.Agregar(usuarioId, dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
    }

    // PUT: api/direcciones/5?usuarioId=1
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(DireccionRespuestaDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult Actualizar(int id, [FromQuery] int usuarioId, [FromBody] DireccionDto dto)
    {
        if (!_service.Actualizar(id, usuarioId, dto))
        {
            throw new NoEncontradoException("La direccion no existe");
        }
        var direccionActualizada = _service.ObtenerPorId(id);
        return Ok(direccionActualizada);
    }

    // DELETE: api/direcciones/5?usuarioId=1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public IActionResult Eliminar(int id, [FromQuery] int usuarioId)
    {
        if (!_service.Eliminar(id, usuarioId))
        {
            throw new NoEncontradoException("La direccion no existe");
        }
        return NoContent();
    }
}