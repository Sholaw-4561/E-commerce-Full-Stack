using E_Commerce_Full_Stack_main.Models;
using System.Text.Json;

namespace E_Commerce_Full_Stack_main.Repositories;

public class ProductoJSONRepository : IProductoRepository
{
    private readonly string _ruta;
    private readonly JsonSerializerOptions _opciones = new()
    {
        WriteIndented = true
    };

    public ProductoJSONRepository(IWebHostEnvironment environment)
    {
        _ruta = Path.Combine(environment.ContentRootPath, "Data", "productos.json");

        Directory.CreateDirectory(Path.GetDirectoryName(_ruta)!);

        if (!File.Exists(_ruta))
        {
            File.WriteAllText(_ruta, "[]");
        }
    }

    private List<Producto> Leer()
    {
        string json = File.ReadAllText(_ruta);
        return JsonSerializer.Deserialize<List<Producto>>(json) ?? new List<Producto>();
    }

    private void Guardar(List<Producto> datos)
    {
        string json = JsonSerializer.Serialize(datos, _opciones);
        File.WriteAllText(_ruta, json);
    }

    public List<Producto> ObtenerTodos(int? categoriaId = null, string? buscar = null)
    {
        var consulta = Leer().AsEnumerable();

        if (categoriaId.HasValue && categoriaId.Value > 0)
        {
            consulta = consulta.Where(p => p.CategoriaId == categoriaId.Value);
        }

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            consulta = consulta.Where(p =>
                p.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                p.Descripcion.Contains(buscar, StringComparison.OrdinalIgnoreCase));
        }

        return consulta.ToList();
    }

    public Producto? ObtenerPorId(int id)
    {
        return Leer().FirstOrDefault(p => p.Id == id);
    }

    public Producto Agregar(Producto nuevo)
    {
        var datos = Leer();
        nuevo.Id = datos.Count == 0 ? 1 : datos.Max(p => p.Id) + 1;
        if (nuevo.FechaAlta == default)
        {
            nuevo.FechaAlta = DateTime.Now;
        }
        datos.Add(nuevo);
        Guardar(datos);
        return nuevo;
    }

    public bool Actualizar(int id, Producto actualizado)
    {
        var datos = Leer();
        var existente = datos.FirstOrDefault(p => p.Id == id);

        if (existente == null)
        {
            return false;
        }

        existente.Nombre = actualizado.Nombre;
        existente.Descripcion = actualizado.Descripcion;
        existente.Precio = actualizado.Precio;
        existente.Stock = actualizado.Stock;
        existente.ImagenUrl = actualizado.ImagenUrl;
        existente.CategoriaId = actualizado.CategoriaId;
        existente.Activo = actualizado.Activo;

        Guardar(datos);
        return true;
    }

    public bool Eliminar(int id)
    {
        var datos = Leer();
        var existente = datos.FirstOrDefault(p => p.Id == id);

        if (existente == null)
        {
            return false;
        }

        existente.Activo = false;
        Guardar(datos);
        return true;
    }
}