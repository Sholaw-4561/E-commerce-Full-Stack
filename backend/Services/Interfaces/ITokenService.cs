using E_Commerce_Full_Stack_main.Dtos;

namespace E_Commerce_Full_Stack_main.Services;

public interface ITokenService
{
    string CrearToken(UsuarioRespuestaDto usuario);
}
