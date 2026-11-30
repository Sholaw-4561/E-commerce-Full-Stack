using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Exceptions;
using E_Commerce_Full_Stack_main.Dtos;

namespace E_Commerce_Full_Stack_main.Services;

public class DireccionService : IDireccionService
{
    private readonly IDireccionRepository _repository;

    public DireccionService(IDireccionRepository repository)
    {
        _repository = repository;
    }

    private static void Validar(Direccion direccion)
    {
        if (direccion.UsuarioId <= 0)
            throw new ValidacionException("El usuario es obligatorio");
        if (string.IsNullOrWhiteSpace(direccion.Calle))
            throw new ValidacionException("La calle es obligatoria");
        if (string.IsNullOrWhiteSpace(direccion.NumeroExterior))
            throw new ValidacionException("El número exterior es obligatorio");
        if (string.IsNullOrWhiteSpace(direccion.Colonia))
            throw new ValidacionException("La colonia es obligatoria");
        if (string.IsNullOrWhiteSpace(direccion.Ciudad))
            throw new ValidacionException("La ciudad es obligatoria");
        if (string.IsNullOrWhiteSpace(direccion.Estado))
            throw new ValidacionException("El estado es obligatorio");
        if (string.IsNullOrWhiteSpace(direccion.CodigoPostal))
            throw new ValidacionException("El código postal es obligatorio");
    }

    public List<DireccionRespuestaDto> ObtenerPorUsuarioId(int usuarioId)
    {
        return _repository.ObtenerPorUsuarioId(usuarioId).Select(Mapear).ToList();
    }

    public DireccionRespuestaDto ObtenerPorId(int id, int usuarioId)
    {
        var direccion = _repository.ObtenerPorId(id);
        if (direccion == null || direccion.UsuarioId != usuarioId)
            throw new NoEncontradoException("La dirección no existe");
        return Mapear(direccion);
    }

    public DireccionRespuestaDto Agregar(int usuarioId, DireccionDto dto)
    {
        var nuevaDireccion = new Direccion
        {
            UsuarioId = usuarioId,
            Calle = dto.Calle,
            NumeroExterior = dto.NumeroExterior,
            NumeroInterior = dto.NumeroInterior ?? "",
            Colonia = dto.Colonia,
            Ciudad = dto.Ciudad,
            Estado = dto.Estado,
            CodigoPostal = dto.CodigoPostal,
            Referencias = dto.Referencias,
            Predeterminada = dto.Predeterminada
        };
        Validar(nuevaDireccion);
        if (nuevaDireccion.Predeterminada)
        {
            foreach (var direccion in _repository.ObtenerPorUsuarioId(nuevaDireccion.UsuarioId).Where(d => d.Predeterminada))
            {
                direccion.Predeterminada = false;
                _repository.Actualizar(direccion.Id, direccion);
            }
        }
        return Mapear(_repository.Agregar(nuevaDireccion));
    }

    public bool Actualizar(int id, int usuarioId, DireccionDto dto)
    {
        var actualizada = new Direccion
        {
            Calle = dto.Calle,
            NumeroExterior = dto.NumeroExterior,
            NumeroInterior = dto.NumeroInterior ?? "",
            Colonia = dto.Colonia,
            Ciudad = dto.Ciudad,
            Estado = dto.Estado,
            CodigoPostal = dto.CodigoPostal,
            Referencias = dto.Referencias,
            Predeterminada = dto.Predeterminada
        };
        actualizada.UsuarioId = usuarioId;
        Validar(actualizada);

        var existente = _repository.ObtenerPorId(id);
        if (existente == null || existente.UsuarioId != usuarioId)
        {
            return false;
        }

        if (actualizada.Predeterminada)
        {
            foreach (var direccion in _repository.ObtenerPorUsuarioId(usuarioId).Where(d => d.Predeterminada && d.Id != id))
            {
                direccion.Predeterminada = false;
                _repository.Actualizar(direccion.Id, direccion);
            }
        }
        return _repository.Actualizar(id, actualizada);
    }

    public bool Eliminar(int id, int usuarioId)
    {
        var existente = _repository.ObtenerPorId(id);
        if (existente == null || existente.UsuarioId != usuarioId)
        {
            return false;
        }

        return _repository.Eliminar(id);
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