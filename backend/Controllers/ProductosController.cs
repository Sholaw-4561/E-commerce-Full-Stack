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
    public async Task<IActionResult> ObtenerTodos(
        [FromQuery] int? categoriaId = null,
        [FromQuery] string? buscar = null,
        [FromQuery] bool incluirInactivos = false)
    {
        if (incluirInactivos && !User.IsInRole(Roles.Administrador))
        {
            return User.Identity?.IsAuthenticated == true ? Forbid() : Challenge();
        }

        return Ok(await _service.ObtenerTodosAsync(categoriaId, buscar, incluirInactivos));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductoRespuestaDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ObtenerPorId(int id, [FromQuery] bool incluirInactivos = false)
    {
        if (incluirInactivos && !User.IsInRole(Roles.Administrador))
        {
            return User.Identity?.IsAuthenticated == true ? Forbid() : Challenge();
        }

        var producto = await _service.ObtenerPorIdAsync(id, incluirInactivos);
        if (producto == null)
        {
            throw new NoEncontradoException("El producto no existe");
        }
        return Ok(producto);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(typeof(ProductoRespuestaDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Agregar([FromBody] ProductoDto dto)
    {
        var creado = await _service.AgregarAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(typeof(ProductoRespuestaDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ProductoDto dto)
    {
        if (!await _service.ActualizarAsync(id, dto))
        {
            throw new NoEncontradoException("El producto no existe");
        }
        return Ok(await _service.ObtenerPorIdAsync(id, incluirInactivos: true));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Eliminar(int id)
    {
        if (!await _service.EliminarAsync(id))
        {
            throw new NoEncontradoException("El producto no existe");
        }
        return NoContent();
    }
}