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
    [ProducesResponseType(typeof(List<Producto>), 200)]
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
    [ProducesResponseType(typeof(Producto), 200)]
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
    [ProducesResponseType(typeof(Producto), 201)]
    [ProducesResponseType(400)]
    public IActionResult Agregar([FromBody] ProductoDto dto)
    {
        var producto = new Producto
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            Stock = dto.Stock,
            ImagenUrl = dto.ImagenUrl ?? "",
            CategoriaId = dto.CategoriaId,
            Activo = dto.Activo
        };
        var creado = _service.Agregar(producto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    // PUT: api/productos/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public IActionResult Actualizar(int id, [FromBody] ProductoDto dto)
    {
        var producto = new Producto
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            Stock = dto.Stock,
            ImagenUrl = dto.ImagenUrl ?? "",
            CategoriaId = dto.CategoriaId,
            Activo = dto.Activo
        };
        if (!_service.Actualizar(id, producto))
        {
            throw new NoEncontradoException("El producto no existe");
        }
        return NoContent();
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