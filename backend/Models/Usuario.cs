using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Full_Stack_main.Models;

public class Usuario
{
    public int Id {get; set;}
    public string Nombre {get; set;} = "";
    public string Apellidos {get; set;} = "";
    public string Email {get; set;} = "";
    public string PasswordHash {get; set;} = "";
    public string Telefono {get; set;} = "";
    public string Rol {get; set;} = "Cliente";
    public DateTime FechaRegistro {get; set;}
    public bool Activo {get; set;}

    public List<Direccion> Direcciones { get; set; } = new();
    public List<Pedido> Pedidos { get; set; } = new();
    public Carrito? Carrito { get; set; }
}