namespace E_Commerce_Full_Stack_main.Exceptions;

public class NoAutorizadoException : Exception
{
    public NoAutorizadoException(string mensaje) : base(mensaje)
    {
    }
}
