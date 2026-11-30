using E_Commerce_Full_Stack_main.Dtos;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;

namespace E_Commerce_Full_Stack_main.Services;

public class DireccionService : IDireccionService
{
    private readonly IDireccionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DireccionService(IDireccionRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<DireccionRespuestaDto>> ObtenerPorUsuarioIdAsync(int usuarioId)
    {
        var direcciones = await _repository.ObtenerPorUsuarioIdAsync(usuarioId);
        return direcciones.Select(Mapear).ToList();
    }

    public async Task<DireccionRespuestaDto> ObtenerPorIdAsync(int id, int usuarioId)
    {
        var direccion = await _repository.ObtenerPorIdAsync(id);
        if (direccion is null || direccion.UsuarioId != usuarioId)
        {
            throw new NoEncontradoException("La dirección no existe");
        }

        return Mapear(direccion);
    }

    public async Task<DireccionRespuestaDto> AgregarAsync(int usuarioId, DireccionDto dto)
    {
        var direccion = CrearDireccion(usuarioId, dto);
        Validar(direccion);

        if (direccion.Predeterminada)
        {
            await ReemplazarPredeterminadaAsync(usuarioId, idExcluir: null, async () =>
            {
                await _repository.AgregarAsync(direccion);
            });
        }
        else
        {
            await _repository.AgregarAsync(direccion);
            await _unitOfWork.GuardarCambiosAsync();
        }
        return Mapear(direccion);
    }

    public async Task<bool> ActualizarAsync(int id, int usuarioId, DireccionDto dto)
    {
        var existente = await _repository.ObtenerPorIdAsync(id);
        if (existente is null || existente.UsuarioId != usuarioId)
        {
            return false;
        }

        var actualizada = CrearDireccion(usuarioId, dto);
        actualizada.Id = id;
        Validar(actualizada);

        if (actualizada.Predeterminada)
        {
            await ReemplazarPredeterminadaAsync(usuarioId, id, async () =>
            {
                await _repository.ActualizarAsync(id, actualizada);
            });
        }
        else
        {
            await _repository.ActualizarAsync(id, actualizada);
            await _unitOfWork.GuardarCambiosAsync();
        }
        return true;
    }

    public async Task<bool> EliminarAsync(int id, int usuarioId)
    {
        var direccion = await _repository.ObtenerPorIdAsync(id);
        if (direccion is null || direccion.UsuarioId != usuarioId)
        {
            return false;
        }
        if (await _repository.TienePedidosAsync(id))
        {
            throw new ConflictoException("La dirección está asociada a pedidos y no puede eliminarse");
        }
        if (!await _repository.EliminarAsync(id))
        {
            return false;
        }

        await _unitOfWork.GuardarCambiosAsync();
        return true;
    }

    private async Task DesmarcarPredeterminadasAsync(int usuarioId, int? idExcluir)
    {
        var direcciones = await _repository.ObtenerPorUsuarioIdAsync(usuarioId);
        foreach (var direccion in direcciones.Where(direccion =>
                     direccion.Predeterminada && direccion.Id != idExcluir))
        {
            direccion.Predeterminada = false;
            await _repository.ActualizarAsync(direccion.Id, direccion);
        }
    }

    private async Task ReemplazarPredeterminadaAsync(
        int usuarioId,
        int? idExcluir,
        Func<Task> guardarNuevaPredeterminadaAsync)
    {
        await _unitOfWork.EjecutarEnTransaccionAsync(async () =>
        {
            await DesmarcarPredeterminadasAsync(usuarioId, idExcluir);
            await _unitOfWork.GuardarCambiosAsync();
            await guardarNuevaPredeterminadaAsync();
            await _unitOfWork.GuardarCambiosAsync();
        });
    }

    private static Direccion CrearDireccion(int usuarioId, DireccionDto dto)
    {
        return new Direccion
        {
            UsuarioId = usuarioId,
            Calle = dto.Calle,
            NumeroExterior = dto.NumeroExterior,
            NumeroInterior = dto.NumeroInterior,
            Colonia = dto.Colonia,
            Ciudad = dto.Ciudad,
            Estado = dto.Estado,
            CodigoPostal = dto.CodigoPostal,
            Referencias = dto.Referencias,
            Predeterminada = dto.Predeterminada
        };
    }

    private static void Validar(Direccion direccion)
    {
        if (direccion.UsuarioId <= 0)
        {
            throw new ValidacionException("El usuario es obligatorio");
        }
        if (string.IsNullOrWhiteSpace(direccion.Calle))
        {
            throw new ValidacionException("La calle es obligatoria");
        }
        if (string.IsNullOrWhiteSpace(direccion.NumeroExterior))
        {
            throw new ValidacionException("El número exterior es obligatorio");
        }
        if (string.IsNullOrWhiteSpace(direccion.Colonia))
        {
            throw new ValidacionException("La colonia es obligatoria");
        }
        if (string.IsNullOrWhiteSpace(direccion.Ciudad))
        {
            throw new ValidacionException("La ciudad es obligatoria");
        }
        if (string.IsNullOrWhiteSpace(direccion.Estado))
        {
            throw new ValidacionException("El estado es obligatorio");
        }
        if (string.IsNullOrWhiteSpace(direccion.CodigoPostal))
        {
            throw new ValidacionException("El código postal es obligatorio");
        }
    }

    private static DireccionRespuestaDto Mapear(Direccion direccion)
    {
        return new DireccionRespuestaDto
        {
            Id = direccion.Id,
            Calle = direccion.Calle,
            NumeroExterior = direccion.NumeroExterior,
            NumeroInterior = direccion.NumeroInterior,
            Colonia = direccion.Colonia,
            Ciudad = direccion.Ciudad,
            Estado = direccion.Estado,
            CodigoPostal = direccion.CodigoPostal,
            Referencias = direccion.Referencias,
            Predeterminada = direccion.Predeterminada
        };
    }
}
