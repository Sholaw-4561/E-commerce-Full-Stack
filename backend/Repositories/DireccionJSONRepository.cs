using E_Commerce_Full_Stack_main.Models;
using System.Text.Json;

namespace E_Commerce_Full_Stack_main.Repositories;

public class DireccionJSONRepository : IDireccionRepository
{
    private readonly string _ruta;
    private readonly JsonSerializerOptions _opciones = new()
    {
        WriteIndented = true
    };

    public DireccionJSONRepository(IWebHostEnvironment environment)
    {
        _ruta = Path.Combine(environment.ContentRootPath, "Data", "direcciones.json");

        Directory.CreateDirectory(Path.GetDirectoryName(_ruta)!);

        if (!File.Exists(_ruta))
        {
            File.WriteAllText(_ruta, "[]");
        }
    }

    private List<Direccion> Leer()
    {
        string json = File.ReadAllText(_ruta);
        return JsonSerializer.Deserialize<List<Direccion>>(json) ?? new List<Direccion>();
    }

    private void Guardar(List<Direccion> datos)
    {
        string json = JsonSerializer.Serialize(datos, _opciones);
        File.WriteAllText(_ruta, json);
    }

    public List<Direccion> ObtenerPorUsuarioId(int usuarioId)
    {
        return Leer().Where(d => d.UsuarioId == usuarioId).ToList();
    }

    public Direccion? ObtenerPorId(int id)
    {
        return Leer().FirstOrDefault(d => d.Id == id);
    }

    public Direccion Agregar(Direccion nueva)
    {
        var datos = Leer();
        nueva.Id = datos.Count == 0 ? 1 : datos.Max(d => d.Id) + 1;

        if (nueva.Predeterminada)
        {
            foreach (var dir in datos.Where(d => d.UsuarioId == nueva.UsuarioId))
            {
                dir.Predeterminada = false;
            }
        }

        datos.Add(nueva);
        Guardar(datos);
        return nueva;
    }

    public bool Actualizar(int id, Direccion actualizada)
    {
        var datos = Leer();
        var existente = datos.FirstOrDefault(d => d.Id == id);

        if (existente == null)
        {
            return false;
        }

        if (actualizada.Predeterminada)
        {
            foreach (var dir in datos.Where(d => d.UsuarioId == existente.UsuarioId && d.Id != id))
            {
                dir.Predeterminada = false;
            }
        }

        existente.Calle = actualizada.Calle;
        existente.NumeroExterior = actualizada.NumeroExterior;
        existente.NumeroInterior = actualizada.NumeroInterior;
        existente.Colonia = actualizada.Colonia;
        existente.Ciudad = actualizada.Ciudad;
        existente.Estado = actualizada.Estado;
        existente.CodigoPostal = actualizada.CodigoPostal;
        existente.Referencias = actualizada.Referencias;
        existente.Predeterminada = actualizada.Predeterminada;

        Guardar(datos);
        return true;
    }

    public bool Eliminar(int id)
    {
        var datos = Leer();
        var existente = datos.FirstOrDefault(d => d.Id == id);

        if (existente == null)
        {
            return false;
        }

        datos.Remove(existente);
        Guardar(datos);
        return true;
    }
}