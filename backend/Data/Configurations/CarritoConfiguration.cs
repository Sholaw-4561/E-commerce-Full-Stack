using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce_Full_Stack_main.Data.Configurations;

public class CarritoConfiguration : IEntityTypeConfiguration<Carrito>
{
    public void Configure(EntityTypeBuilder<Carrito> builder)
    {
        builder.ToTable("Carritos");
        builder.HasKey(carrito => carrito.Id);

        builder.Property(carrito => carrito.UsuarioId).IsRequired();
        builder.Property(carrito => carrito.FechaActualizacion).IsRequired();
        builder.HasIndex(carrito => carrito.UsuarioId).IsUnique();

        builder.HasMany(carrito => carrito.Items)
            .WithOne(detalle => detalle.Carrito)
            .HasForeignKey(detalle => detalle.CarritoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
