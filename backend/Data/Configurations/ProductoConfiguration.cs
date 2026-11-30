using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce_Full_Stack_main.Data.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos", tabla =>
            tabla.HasCheckConstraint("CK_Productos_Stock_NoNegativo", "[Stock] >= 0"));
        builder.HasKey(producto => producto.Id);

        builder.Property(producto => producto.Nombre).HasMaxLength(100).IsRequired();
        builder.Property(producto => producto.Descripcion).HasMaxLength(500).IsRequired();
        builder.Property(producto => producto.Precio).HasPrecision(18, 2).IsRequired();
        builder.Property(producto => producto.Stock).IsRequired();
        builder.Property(producto => producto.ImagenUrl).HasMaxLength(300);
        builder.Property(producto => producto.CategoriaId).IsRequired();
        builder.Property(producto => producto.Activo).HasDefaultValue(false).IsRequired();
        builder.Property(producto => producto.FechaAlta).IsRequired();

        builder.HasIndex(producto => producto.CategoriaId);
        builder.HasMany(producto => producto.DetallesCarrito)
            .WithOne(detalle => detalle.Producto)
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(producto => producto.DetallesPedido)
            .WithOne(detalle => detalle.Producto)
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
