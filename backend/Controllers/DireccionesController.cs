using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace E_Commerce_Full_Stack_main.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DireccionesController : ControllerBase
{
    private readonly IDireccionService _service;
    private readonly IUsuarioActualService _usuarioActual;

    public DireccionesController(IDireccionService service, IUsuarioActualService usuarioActual)
    {
        _service = service;
        _usuarioActual = usuarioActual;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<DireccionRespuestaDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> ObtenerPorUsuario()
    {
        return Ok(await _service.ObtenerPorUsuarioIdAsync(_usuarioActual.ObtenerId()));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DireccionRespuestaDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        return Ok(await _service.ObtenerPorIdAsync(id, _usuarioActual.ObtenerId()));
    }

    [HttpPost]
    [ProducesResponseType(typeof(DireccionRespuestaDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Agregar([FromBody] DireccionDto dto)
    {
        var usuarioId = _usuarioActual.ObtenerId();
        var creada = await _service.AgregarAsync(usuarioId, dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(DireccionRespuestaDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] DireccionDto dto)
    {
        var usuarioId = _usuarioActual.ObtenerId();
        if (!await _service.ActualizarAsync(id, usuarioId, dto))
        {
            throw new NoEncontradoException("La dirección no existe");
        }
        var direccionActualizada = await _service.ObtenerPorIdAsync(id, usuarioId);
        return Ok(direccionActualizada);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Eliminar(int id)
    {
        if (!await _service.EliminarAsync(id, _usuarioActual.ObtenerId()))
        {
            throw new NoEncontradoException("La dirección no existe");
        }
        return NoContent();
    }
}