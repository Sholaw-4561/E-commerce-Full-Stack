using Microsoft.AspNetCore.Mvc;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Dtos;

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

    // GET: api/productos?categoriaId=&buscar=&incluirInactivos=
    [HttpGet]
    [ProducesResponseType(typeof(List<ProductoRespuestaDto>), 200)]
    // TODO Fase 6: incluirInactivos solo podrá usarlo un Administrador.
    public IActionResult ObtenerTodos(
        [FromQuery] int? categoriaId = null,
        [FromQuery] string? buscar = null,
        [FromQuery] bool incluirInactivos = false)
    {
        return Ok(_service.ObtenerTodos(categoriaId, buscar, incluirInactivos));
    }

    // GET: api/productos/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductoRespuestaDto), 200)]
    [ProducesResponseType(404)]
    public IActionResult ObtenerPorId(int id, [FromQuery] bool incluirInactivos = false)
    {
        var producto = _service.ObtenerPorId(id);
        if (producto == null || (!incluirInactivos && !producto.Activo))
        {
            throw new NoEncontradoException("El producto no existe");
        }
        return Ok(producto);
    }

    // POST: api/productos
    [HttpPost]
    [ProducesResponseType(typeof(ProductoRespuestaDto), 201)]
    [ProducesResponseType(400)]
    public IActionResult Agregar([FromBody] ProductoDto dto)
    {
        var creado = _service.Agregar(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    // PUT: api/productos/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductoRespuestaDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult Actualizar(int id, [FromBody] ProductoDto dto)
    {
        if (!_service.Actualizar(id, dto))
        {
            throw new NoEncontradoException("El producto no existe");
        }
        return Ok(_service.ObtenerPorId(id));
    }

    // DELETE: api/productos/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public IActionResult Eliminar(int id)
    {
        if (!_service.Eliminar(id))
        {
            throw new NoEncontradoException("El producto no existe");
        }
        return NoContent();
    }
}