using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaService(ICategoriaRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CategoriaRespuestaDto>> ObtenerTodasAsync(bool incluirInactivas = false)
    {
        var categorias = await _repository.ObtenerTodasAsync(incluirInactivas);
        return categorias.Select(Mapear).ToList();
    }

    public async Task<CategoriaRespuestaDto?> ObtenerPorIdAsync(int id)
    {
        var categoria = await _repository.ObtenerPorIdAsync(id);
        return categoria is null ? null : Mapear(categoria);
    }

    public async Task<CategoriaRespuestaDto> AgregarAsync(CategoriaDto dto)
    {
        var categoria = new Categoria
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion ?? string.Empty,
            Activa = dto.Activa
        };

        Validar(categoria);
        await _repository.AgregarAsync(categoria);
        await _unitOfWork.GuardarCambiosAsync();
        return Mapear(categoria);
    }

    public async Task<bool> ActualizarAsync(int id, CategoriaDto dto)
    {
        var categoria = await _repository.ObtenerPorIdAsync(id);
        if (categoria is null)
        {
            return false;
        }

        categoria.Nombre = dto.Nombre;
        categoria.Descripcion = dto.Descripcion ?? string.Empty;
        categoria.Activa = dto.Activa;
        Validar(categoria);

        await _repository.ActualizarAsync(id, categoria);
        await _unitOfWork.GuardarCambiosAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        if (!await _repository.EliminarAsync(id))
        {
            return false;
        }

        await _unitOfWork.GuardarCambiosAsync();
        return true;
    }

    private static void Validar(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nombre))
        {
            throw new ValidacionException("El nombre de la categoría no puede estar vacío");
        }
    }

    private static CategoriaRespuestaDto Mapear(Categoria categoria)
    {
        return new CategoriaRespuestaDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            Descripcion = categoria.Descripcion,
            Activa = categoria.Activa
        };
    }
}
