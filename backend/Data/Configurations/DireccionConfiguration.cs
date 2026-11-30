using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce_Full_Stack_main.Data.Configurations;

public class DireccionConfiguration : IEntityTypeConfiguration<Direccion>
{
    public void Configure(EntityTypeBuilder<Direccion> builder)
    {
        builder.ToTable("Direcciones");
        builder.HasKey(direccion => direccion.Id);

        builder.Property(direccion => direccion.UsuarioId).IsRequired();
        builder.Property(direccion => direccion.Calle).HasMaxLength(100).IsRequired();
        builder.Property(direccion => direccion.NumeroExterior).HasMaxLength(20).IsRequired();
        builder.Property(direccion => direccion.NumeroInterior).HasMaxLength(20);
        builder.Property(direccion => direccion.Colonia).HasMaxLength(100).IsRequired();
        builder.Property(direccion => direccion.Ciudad).HasMaxLength(100).IsRequired();
        builder.Property(direccion => direccion.Estado).HasMaxLength(100).IsRequired();
        builder.Property(direccion => direccion.CodigoPostal).HasMaxLength(5).IsRequired();
        builder.Property(direccion => direccion.Referencias).HasMaxLength(300);
        builder.Property(direccion => direccion.Predeterminada).HasDefaultValue(false).IsRequired();

        builder.HasIndex(direccion => direccion.UsuarioId)
            .IsUnique()
            .HasFilter("[Predeterminada] = 1");
    }
}
