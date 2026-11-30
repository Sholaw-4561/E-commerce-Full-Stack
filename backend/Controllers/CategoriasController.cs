using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Constantes;
using Microsoft.AspNetCore.Authorization;

namespace E_Commerce_Full_Stack_main.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
    {
        _service = service;
    }

    // GET: api/categorias?incluirInactivas=
    [HttpGet]
    [ProducesResponseType(typeof(List<CategoriaRespuestaDto>), 200)]
    // TODO Fase 6: incluirInactivas solo podrá usarlo un Administrador.
    public async Task<IActionResult> ObtenerTodas([FromQuery] bool incluirInactivas = false)
    {
        if (incluirInactivas && !User.IsInRole(Roles.Administrador))
        {
            return User.Identity?.IsAuthenticated == true ? Forbid() : Challenge();
        }

        return Ok(await _service.ObtenerTodasAsync(incluirInactivas));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoriaRespuestaDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObtenerPorId(int id, [FromQuery] bool incluirInactivas = false)
    {
        if (incluirInactivas && !User.IsInRole(Roles.Administrador))
        {
            return User.Identity?.IsAuthenticated == true ? Forbid() : Challenge();
        }

        var categoria = await _service.ObtenerPorIdAsync(id);
        if (categoria is null || (!incluirInactivas && !categoria.Activa))
        {
            throw new NoEncontradoException("La categoría no existe");
        }
        return Ok(categoria);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(typeof(CategoriaRespuestaDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Agregar([FromBody] CategoriaDto dto)
    {
        var creada = await _service.AgregarAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(typeof(CategoriaRespuestaDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] CategoriaDto dto)
    {
        if (!await _service.ActualizarAsync(id, dto))
        {
            throw new NoEncontradoException("La categoría no existe");
        }
        return Ok(await _service.ObtenerPorIdAsync(id));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Eliminar(int id)
    {
        if (!await _service.EliminarAsync(id))
        {
            throw new NoEncontradoException("La categoría no existe");
        }
        return NoContent();
    }
}