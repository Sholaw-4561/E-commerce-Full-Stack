namespace E_Commerce_Full_Stack_main.Models;

public class Categoria
{
    public int Id {get; set;}
    public string Nombre {get; set;} = "";
    public string Descripcion {get; set;} = "";
    public bool Activa {get; set;}

    public List<Producto> Productos { get; set; } = new();
}