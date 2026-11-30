using E_Commerce_Full_Stack_main.Models;
using System.Text.Json;
using E_Commerce_Full_Stack_main.Constantes;

namespace E_Commerce_Full_Stack_main.Repositories;

public class PedidoJSONRepository : IPedidoRepository
{
    private readonly string _ruta;
    private readonly JsonSerializerOptions _opciones = new()
    {
        WriteIndented = true
    };

    public PedidoJSONRepository(IWebHostEnvironment environment)
    {
        _ruta = Path.Combine(environment.ContentRootPath, "Data", "pedidos.json");

        Directory.CreateDirectory(Path.GetDirectoryName(_ruta)!);

        if (!File.Exists(_ruta))
        {
            File.WriteAllText(_ruta, "[]");
        }
    }

    private List<Pedido> Leer()
    {
        string json = File.ReadAllText(_ruta);
        return JsonSerializer.Deserialize<List<Pedido>>(json) ?? new List<Pedido>();
    }

    private void Guardar(List<Pedido> datos)
    {
        string json = JsonSerializer.Serialize(datos, _opciones);
        File.WriteAllText(_ruta, json);
    }

    public List<Pedido> ObtenerTodos(string? estado = null)
    {
        var consulta = Leer().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(estado))
        {
            consulta = consulta.Where(p =>
                p.Estado.Equals(estado, StringComparison.OrdinalIgnoreCase));
        }

        return consulta.ToList();
    }

    public List<Pedido> ObtenerPorUsuarioId(int usuarioId)
    {
        return Leer().Where(p => p.UsuarioId == usuarioId).ToList();
    }

    public Pedido? ObtenerPorId(int id)
    {
        return Leer().FirstOrDefault(p => p.Id == id);
    }

    public Pedido Agregar(Pedido nuevo)
    {
        var datos = Leer();
        nuevo.Id = datos.Count == 0 ? 1 : datos.Max(p => p.Id) + 1;

        if (string.IsNullOrWhiteSpace(nuevo.Folio))
        {
            nuevo.Folio = $"PED-{nuevo.Id:0000}";
        }

        if (nuevo.Fecha == default)
        {
            nuevo.Fecha = DateTime.Now;
        }

        if (string.IsNullOrWhiteSpace(nuevo.Estado))
        {
            nuevo.Estado = EstadosPedido.Pendiente;
        }

        for (int i = 0; i < nuevo.Detalles.Count; i++)
        {
            nuevo.Detalles[i].Id = i + 1;
            nuevo.Detalles[i].PedidoId = nuevo.Id;
        }

        datos.Add(nuevo);
        Guardar(datos);
        return nuevo;
    }

    public bool ActualizarEstado(int id, string nuevoEstado)
    {
        var datos = Leer();
        var existente = datos.FirstOrDefault(p => p.Id == id);

        if (existente == null)
        {
            return false;
        }

        existente.Estado = nuevoEstado;
        Guardar(datos);
        return true;
    }
}