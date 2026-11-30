using System.ComponentModel.DataAnnotations;
using E_Commerce_Full_Stack_main.Constantes;
using E_Commerce_Full_Stack_main.Models;
using E_Commerce_Full_Stack_main.Services;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Full_Stack_main.Data;

public static class SeedAdministrador
{
    public static async Task EjecutarAsync(
        IServiceProvider services,
        IConfiguration configuration,
        ILogger logger)
    {
        var email = configuration["AdminSeed:Email"];
        var password = configuration["AdminSeed:Password"];
        var sinEmail = string.IsNullOrWhiteSpace(email);
        var sinPassword = string.IsNullOrWhiteSpace(password);

        if (sinEmail && sinPassword)
        {
            logger.LogInformation("No se configuró el seed de administrador; se omite.");
            return;
        }

        if (sinEmail || sinPassword)
        {
            throw new InvalidOperationException(
                "AdminSeed:Email y AdminSeed:Password deben configurarse juntos");
        }

        email = email!.Trim().ToLowerInvariant();
        if (!new EmailAddressAttribute().IsValid(email) || password!.Length is < 16 or > 64)
        {
            throw new InvalidOperationException("La configuración del seed de administrador no es válida");
        }

        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<TiendaDbContext>();
        var existente = await context.Usuarios.SingleOrDefaultAsync(usuario => usuario.Email == email);
        if (existente is not null)
        {
            if (existente.Rol != Roles.Administrador)
            {
                throw new InvalidOperationException(
                    "El correo configurado para el administrador pertenece a una cuenta no administrativa");
            }

            return;
        }

        context.Usuarios.Add(new Usuario
        {
            Nombre = "Administrador",
            Apellidos = "Sistema",
            Email = email,
            PasswordHash = PasswordHashService.CrearHash(password),
            Telefono = "",
            Rol = Roles.Administrador,
            FechaRegistro = DateTime.UtcNow,
            Activo = true
        });
        await context.SaveChangesAsync();
        logger.LogInformation("Se creó el administrador inicial configurado.");
    }
}
