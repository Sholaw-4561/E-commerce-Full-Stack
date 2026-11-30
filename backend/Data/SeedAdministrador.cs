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
        await CrearUsuariosInicialesAsync(services, configuration, logger);
        await CrearAdministradorAlternativoAsync(services, configuration, logger);
    }

    private static async Task CrearUsuariosInicialesAsync(
        IServiceProvider services, IConfiguration configuration, ILogger logger)
    {
        var usuarios = new[]
        {
            (Nombre: "Moises", Email: "moises@tienda.local", Apellidos: "Admin", Rol: Roles.Administrador),
            (Nombre: "Alvaro", Email: "alvaro@tienda.local", Apellidos: "Admin", Rol: Roles.Administrador),
            (Nombre: "Andre", Email: "andre@tienda.local", Apellidos: "Admin", Rol: Roles.Administrador),
            (Nombre: "Angel", Email: "angel@tienda.local", Apellidos: "Admin", Rol: Roles.Administrador),
            (Nombre: "Jair", Email: "jair@tienda.local", Apellidos: "Demo", Rol: Roles.Cliente)
        };
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<TiendaDbContext>();
        foreach (var usuario in usuarios)
        {
            var password = configuration[$"Seed:{usuario.Nombre}:Password"];
            if (string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("Seed: falta la contraseña de {Nombre}", usuario.Nombre);
                continue;
            }

            // Una cuenta existente nunca se modifica, ni se cambia su contraseña.
            if (await context.Usuarios.AnyAsync(existente => existente.Email == usuario.Email))
            {
                continue;
            }

            context.Usuarios.Add(new Usuario
            {
                Nombre = usuario.Nombre,
                Apellidos = usuario.Apellidos,
                Email = usuario.Email,
                PasswordHash = PasswordHashService.CrearHash(password),
                Telefono = "",
                Rol = usuario.Rol,
                FechaRegistro = DateTime.UtcNow,
                Activo = true
            });
        }
        await context.SaveChangesAsync();
    }

    private static async Task CrearAdministradorAlternativoAsync(
        IServiceProvider services, IConfiguration configuration, ILogger logger)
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
