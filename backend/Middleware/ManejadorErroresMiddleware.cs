using System.Net;
using System.Text.Json;
using E_Commerce_Full_Stack_main.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Full_Stack_main.Middleware;

public class ManejadorErroresMiddleware
{
    private readonly RequestDelegate _siguiente;
    private readonly ILogger<ManejadorErroresMiddleware> _logger;

    public ManejadorErroresMiddleware(
        RequestDelegate siguiente,
        ILogger<ManejadorErroresMiddleware> logger)
    {
        _siguiente = siguiente;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _siguiente(contexto);
        }
        catch (Exception exception)
        {
            bool registroDuplicado = exception is DbUpdateException &&
                ObtenerSqlException(exception) is { Number: 2601 or 2627 };

            var estado = registroDuplicado
                ? HttpStatusCode.Conflict
                : exception switch
            {
                ValidacionException => HttpStatusCode.BadRequest,
                NoAutorizadoException => HttpStatusCode.Unauthorized,
                ProhibidoException => HttpStatusCode.Forbidden,
                NoEncontradoException => HttpStatusCode.NotFound,
                ConflictoException => HttpStatusCode.Conflict,
                _ => HttpStatusCode.InternalServerError
            };

            if (estado == HttpStatusCode.InternalServerError)
            {
                _logger.LogError(exception, "Error no controlado al procesar la solicitud");
            }
            else if (registroDuplicado)
            {
                _logger.LogWarning(exception, "La operación encontró un registro duplicado");
            }

            var mensaje = registroDuplicado
                ? "El registro ya existe"
                : estado == HttpStatusCode.InternalServerError
                    ? "Ocurrió un error interno"
                    : exception.Message;

            contexto.Response.StatusCode = (int)estado;
            contexto.Response.ContentType = "application/json";
            await contexto.Response.WriteAsync(
                JsonSerializer.Serialize(new { mensaje }));
        }
    }

    private static SqlException? ObtenerSqlException(Exception exception)
    {
        for (Exception? actual = exception; actual is not null; actual = actual.InnerException)
        {
            if (actual is SqlException sqlException)
            {
                return sqlException;
            }
        }

        return null;
    }
}
