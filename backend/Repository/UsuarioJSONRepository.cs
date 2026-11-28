using E_Commerce_Full_Stack_main.Models;
using System.Text.Json;

namespace E_Commerce_Full_Stack_main.Repositories;

public class UsuarioJSONRepository : IUsuarioRepository
{
    private readonly string _ruta;
    private readonly JsonSerializerOptions _opciones = new()
    {
        WriteIndented = true
    };

    public UsuarioJSONRepository(IWebHostEnvironment environment)
    {
        _ruta = Path.Combine(environment.ContentRootPath, "Data", "usuarios.json");

        Directory.CreateDirectory(Path.GetDirectoryName(_ruta)!);

        if (!File.Exists(_ruta))
        {
            File.WriteAllText(_ruta, "[]");
        }
    }

    private List<Usuario> Leer()
    {
        string Json = File.ReadAllText(_ruta);

        return JsonSerializer.Deserialize<List<Usuario>>(Json) ?? new List<Usuario>();
    }

    private void Guardar(List<Usuario> datos)
    {
        string Json = JsonSerializer.Serialize(datos, _opciones);
        
        File.WriteAllText(_ruta, Json);
    }

    public Usuario? ObtenerPorId(int id)
    {
        return Leer().FirstOrDefault(d => d.Id == id);
    }

    public Usuario? ObtenerPorEmail(string email)
    {
        return Leer().FirstOrDefault(d => d.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public Usuario Agregar(Usuario nuevo)
    {
        var datos = Leer();

        nuevo.Id = datos.Count == 0 ? 1 : datos.Max(d => d.Id + 1);
        datos.Add(nuevo);
        Guardar(datos);
        return nuevo;
    }

    public bool Actualizar(int id, Usuario actualizada)
    {
        var datos = Leer();

        var existente = datos.FirstOrDefault(d => d.Id == id);

        if(existente == null)
        {
            return false;
        }
        existente.Nombre = actualizada.Nombre;
        existente.Apellidos = actualizada.Apellidos;
        existente.Email = actualizada.Email;
        existente.Telefono = actualizada.Telefono;
        existente.Rol = actualizada.Rol;
        existente.Activo  = actualizada.Activo;
        
        Guardar(datos);

        return true;
    }
}