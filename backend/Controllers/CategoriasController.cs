using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;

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

    // GET: api/categorias?soloActivas=
    [HttpGet]
    [ProducesResponseType(typeof(List<Categoria>), 200)]
    public IActionResult ObtenerTodas([FromQuery] bool soloActivas = false)
    {
        return Ok(_service.ObtenerTodas(soloActivas));
    }

    // GET: api/categorias/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Categoria), 200)]
    [ProducesResponseType(404)]
    public IActionResult ObtenerPorId(int id)
    {
        var categoria = _service.ObtenerPorId(id);
        if (categoria == null)
        {
            return NotFound();
        }
        return Ok(categoria);
    }

    // POST: api/categorias
    [HttpPost]
    [ProducesResponseType(typeof(Categoria), 201)]
    [ProducesResponseType(400)]
    public IActionResult Agregar([FromBody] Categoria categoria)
    {
        try
        {
            var creada = _service.Agregar(categoria);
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

    // PUT: api/categorias/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult Actualizar(int id, [FromBody] Categoria categoria)
    {
        try
        {
            if (!_service.Actualizar(id, categoria))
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

    // DELETE: api/categorias/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public IActionResult Eliminar(int id)
    {
        if (!_service.Eliminar(id))
        {
            return NotFound();
        }
        return NoContent();
    }
}