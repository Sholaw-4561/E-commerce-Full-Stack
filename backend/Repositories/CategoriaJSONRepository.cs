using E_Commerce_Full_Stack_main.Models;
using System.Text.Json;

namespace E_Commerce_Full_Stack_main.Repositories;

public class CategoriaJSONRepository : ICategoriaRepository
{
    private readonly string _ruta;
    private readonly JsonSerializerOptions _opciones = new()
    {
        WriteIndented = true
    };

    public CategoriaJSONRepository(IWebHostEnvironment environment)
    {
        _ruta = Path.Combine(environment.ContentRootPath, "Data", "categorias.json");

        Directory.CreateDirectory(Path.GetDirectoryName(_ruta)!);

        if (!File.Exists(_ruta))
        {
            File.WriteAllText(_ruta, "[]");
        }
    }

    private List<Categoria> Leer()
    {
        string json = File.ReadAllText(_ruta);
        return JsonSerializer.Deserialize<List<Categoria>>(json) ?? new List<Categoria>();
    }

    private void Guardar(List<Categoria> datos)
    {
        string json = JsonSerializer.Serialize(datos, _opciones);
        File.WriteAllText(_ruta, json);
    }

    public List<Categoria> ObtenerTodas()
    {
        return Leer();
    }

    public Categoria? ObtenerPorId(int id)
    {
        return Leer().FirstOrDefault(c => c.Id == id);
    }

    public Categoria Agregar(Categoria nueva)
    {
        var datos = Leer();
        nueva.Id = datos.Count == 0 ? 1 : datos.Max(c => c.Id) + 1;
        datos.Add(nueva);
        Guardar(datos);
        return nueva;
    }

    public bool Actualizar(int id, Categoria actualizada)
    {
        var datos = Leer();
        var existente = datos.FirstOrDefault(c => c.Id == id);

        if (existente == null)
        {
            return false;
        }

        existente.Nombre = actualizada.Nombre;
        existente.Descripcion = actualizada.Descripcion;
        existente.Activa = actualizada.Activa;

        Guardar(datos);
        return true;
    }

    public bool Eliminar(int id)
    {
        var datos = Leer();
        var existente = datos.FirstOrDefault(c => c.Id == id);

        if (existente == null)
        {
            return false;
        }

        existente.Activa = false;
        Guardar(datos);
        return true;
    }
}