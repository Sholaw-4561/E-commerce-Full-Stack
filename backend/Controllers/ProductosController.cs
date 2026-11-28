using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;

namespace E_Commerce_Full_Stack_main.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;

    public ProductosController(IProductoService service)
    {
        _service = service;
    }

    // GET: api/productos?categoriaId=&buscar=&soloActivos=
    [HttpGet]
    [ProducesResponseType(typeof(List<Producto>), 200)]
    public IActionResult ObtenerTodos(
        [FromQuery] int? categoriaId = null,
        [FromQuery] string? buscar = null,
        [FromQuery] bool soloActivos = false)
    {
        return Ok(_service.ObtenerTodos(categoriaId, buscar, soloActivos));
    }

    // GET: api/productos/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Producto), 200)]
    [ProducesResponseType(404)]
    public IActionResult ObtenerPorId(int id)
    {
        var producto = _service.ObtenerPorId(id);
        if (producto == null)
        {
            return NotFound();
        }
        return Ok(producto);
    }

    // POST: api/productos
    [HttpPost]
    [ProducesResponseType(typeof(Producto), 201)]
    [ProducesResponseType(400)]
    public IActionResult Agregar([FromBody] Producto producto)
    {
        try
        {
            var creado = _service.Agregar(producto);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = creado.Id },
                creado
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // PUT: api/productos/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult Actualizar(int id, [FromBody] Producto producto)
    {
        try
        {
            if (!_service.Actualizar(id, producto))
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

    // DELETE: api/productos/5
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