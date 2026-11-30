using E_Commerce_Full_Stack_main.Models;
using System.Text.Json;

namespace E_Commerce_Full_Stack_main.Repositories;

public class CarritoJSONRepository : ICarritoRepository
{
    private readonly string _ruta;
    private readonly JsonSerializerOptions _opciones = new()
    {
        WriteIndented = true
    };

    public CarritoJSONRepository(IWebHostEnvironment environment)
    {
        _ruta = Path.Combine(environment.ContentRootPath, "Data", "carritos.json");

        Directory.CreateDirectory(Path.GetDirectoryName(_ruta)!);

        if (!File.Exists(_ruta))
        {
            File.WriteAllText(_ruta, "[]");
        }
    }

    private List<Carrito> Leer()
    {
        string json = File.ReadAllText(_ruta);
        return JsonSerializer.Deserialize<List<Carrito>>(json) ?? new List<Carrito>();
    }

    private void Guardar(List<Carrito> datos)
    {
        string json = JsonSerializer.Serialize(datos, _opciones);
        File.WriteAllText(_ruta, json);
    }

    private Carrito ObtenerOCrearInterno(List<Carrito> datos, int usuarioId)
    {
        var carrito = datos.FirstOrDefault(c => c.UsuarioId == usuarioId);
        if (carrito == null)
        {
            carrito = new Carrito
            {
                Id = datos.Count == 0 ? 1 : datos.Max(c => c.Id) + 1,
                UsuarioId = usuarioId,
                FechaActualizacion = DateTime.Now
            };
            datos.Add(carrito);
        }
        return carrito;
    }

    public Carrito ObtenerPorUsuarioId(int usuarioId)
    {
        var datos = Leer();
        var carrito = ObtenerOCrearInterno(datos, usuarioId);
        Guardar(datos);
        return carrito;
    }

    public DetalleCarrito AgregarOActualizarItem(int usuarioId, int productoId, int cantidad)
    {
        var datos = Leer();
        var carrito = ObtenerOCrearInterno(datos, usuarioId);

        var detalle = carrito.Detalles.FirstOrDefault(d => d.ProductoId == productoId);
        if (detalle == null)
        {
            int nuevoDetalleId = carrito.Detalles.Count == 0
                ? 1
                : carrito.Detalles.Max(d => d.Id) + 1;

            detalle = new DetalleCarrito
            {
                Id = nuevoDetalleId,
                CarritoId = carrito.Id,
                ProductoId = productoId,
                Cantidad = cantidad
            };
            carrito.Detalles.Add(detalle);
        }
        else
        {
            detalle.Cantidad += cantidad;
        }

        carrito.FechaActualizacion = DateTime.Now;
        Guardar(datos);
        return detalle;
    }

    public bool ActualizarCantidad(int usuarioId, int detalleId, int cantidad)
    {
        var datos = Leer();
        var carrito = datos.FirstOrDefault(c => c.UsuarioId == usuarioId);
        if (carrito == null)
        {
            return false;
        }

        var detalle = carrito.Detalles.FirstOrDefault(d => d.Id == detalleId);
        if (detalle == null)
        {
            return false;
        }

        if (cantidad <= 0)
        {
            carrito.Detalles.Remove(detalle);
        }
        else
        {
            detalle.Cantidad = cantidad;
        }

        carrito.FechaActualizacion = DateTime.Now;
        Guardar(datos);
        return true;
    }

    public bool EliminarItem(int usuarioId, int detalleId)
    {
        var datos = Leer();
        var carrito = datos.FirstOrDefault(c => c.UsuarioId == usuarioId);
        if (carrito == null)
        {
            return false;
        }

        var detalle = carrito.Detalles.FirstOrDefault(d => d.Id == detalleId);
        if (detalle == null)
        {
            return false;
        }

        carrito.Detalles.Remove(detalle);
        carrito.FechaActualizacion = DateTime.Now;
        Guardar(datos);
        return true;
    }

    public bool VaciarCarrito(int usuarioId)
    {
        var datos = Leer();
        var carrito = datos.FirstOrDefault(c => c.UsuarioId == usuarioId);
        if (carrito == null)
        {
            return false;
        }

        carrito.Detalles.Clear();
        carrito.FechaActualizacion = DateTime.Now;
        Guardar(datos);
        return true;
    }
}