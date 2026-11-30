using System.Security.Claims;
using E_Commerce_Full_Stack_main.Exceptions;

namespace E_Commerce_Full_Stack_main.Services;

public sealed class UsuarioActualService(IHttpContextAccessor httpContextAccessor) : IUsuarioActualService
{
    public int ObtenerId()
    {
        var sujeto = httpContextAccessor.HttpContext?.User.FindFirstValue("sub");
        if (!int.TryParse(sujeto, out var usuarioId) || usuarioId <= 0)
        {
            throw new NoAutorizadoException("El token no contiene un usuario válido");
        }

        return usuarioId;
    }
}
