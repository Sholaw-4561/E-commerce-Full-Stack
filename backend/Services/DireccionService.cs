using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Repositories;
using E_Commerce_Full_Stack_main.Exceptions;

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
            throw new ValidacionException("El numero exterior es obligatorio");
        if (string.IsNullOrWhiteSpace(direccion.Colonia))
            throw new ValidacionException("La colonia es obligatoria");
        if (string.IsNullOrWhiteSpace(direccion.Ciudad))
            throw new ValidacionException("La ciudad es obligatoria");
        if (string.IsNullOrWhiteSpace(direccion.Estado))
            throw new ValidacionException("El estado es obligatorio");
        if (string.IsNullOrWhiteSpace(direccion.CodigoPostal))
            throw new ValidacionException("El codigo postal es obligatorio");
    }

    public List<Direccion> ObtenerPorUsuarioId(int usuarioId)
    {
        return _repository.ObtenerPorUsuarioId(usuarioId);
    }

    public Direccion? ObtenerPorId(int id)
    {
        return _repository.ObtenerPorId(id);
    }

    public Direccion Agregar(Direccion nuevaDireccion)
    {
        Validar(nuevaDireccion);
        return _repository.Agregar(nuevaDireccion);
    }

    public bool Actualizar(int id, int usuarioId, Direccion actualizada)
    {
        actualizada.UsuarioId = usuarioId;
        Validar(actualizada);

        var existente = _repository.ObtenerPorId(id);
        if (existente == null || existente.UsuarioId != usuarioId)
        {
            return false;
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
}