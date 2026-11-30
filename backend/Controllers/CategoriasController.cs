using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Dtos;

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
    [ProducesResponseType(typeof(List<Categoria>), 200)]
    // TODO Fase 6: incluirInactivas solo podrá usarlo un Administrador.
    public IActionResult ObtenerTodas([FromQuery] bool incluirInactivas = false)
    {
        return Ok(_service.ObtenerTodas(incluirInactivas));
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
            throw new NoEncontradoException("La categoria no existe");
        }
        return Ok(categoria);
    }

    // POST: api/categorias
    [HttpPost]
    [ProducesResponseType(typeof(Categoria), 201)]
    [ProducesResponseType(400)]
    public IActionResult Agregar([FromBody] CategoriaDto dto)
    {
        var categoria = new Categoria
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Activa = dto.Activa
        };
        var creada = _service.Agregar(categoria);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
    }

    // PUT: api/categorias/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult Actualizar(int id, [FromBody] CategoriaDto dto)
    {
        var categoria = new Categoria
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Activa = dto.Activa
        };
        if (!_service.Actualizar(id, categoria))
        {
            throw new NoEncontradoException("La categoria no existe");
        }
        return NoContent();
    }

    // DELETE: api/categorias/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public IActionResult Eliminar(int id)
    {
        if (!_service.Eliminar(id))
        {
            throw new NoEncontradoException("La categoria no existe");
        }
        return NoContent();
    }
}