using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce_Full_Stack_main.Data.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(usuario => usuario.Id);

        builder.Property(usuario => usuario.Nombre).HasMaxLength(60).IsRequired();
        builder.Property(usuario => usuario.Apellidos).HasMaxLength(80).IsRequired();
        builder.Property(usuario => usuario.Email).HasMaxLength(120).IsRequired();
        builder.Property(usuario => usuario.PasswordHash).HasMaxLength(255).IsRequired();
        builder.Property(usuario => usuario.Telefono).HasMaxLength(10).IsRequired();
        builder.Property(usuario => usuario.Rol).HasMaxLength(20).HasDefaultValue("Cliente").IsRequired();
        builder.Property(usuario => usuario.FechaRegistro).IsRequired();
        builder.Property(usuario => usuario.Activo).HasDefaultValue(false).IsRequired();

        builder.HasIndex(usuario => usuario.Email).IsUnique();
        builder.HasMany(usuario => usuario.Direcciones)
            .WithOne(direccion => direccion.Usuario)
            .HasForeignKey(direccion => direccion.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(usuario => usuario.Pedidos)
            .WithOne(pedido => pedido.Usuario)
            .HasForeignKey(pedido => pedido.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(usuario => usuario.Carrito)
            .WithOne(carrito => carrito.Usuario)
            .HasForeignKey<Carrito>(carrito => carrito.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
