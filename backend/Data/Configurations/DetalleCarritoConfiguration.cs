using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce_Full_Stack_main.Data.Configurations;

public class DetalleCarritoConfiguration : IEntityTypeConfiguration<DetalleCarrito>
{
    public void Configure(EntityTypeBuilder<DetalleCarrito> builder)
    {
        builder.ToTable("DetallesCarrito");
        builder.HasKey(detalle => detalle.Id);

        builder.Property(detalle => detalle.CarritoId).IsRequired();
        builder.Property(detalle => detalle.ProductoId).IsRequired();
        builder.Property(detalle => detalle.Cantidad).IsRequired();

        builder.HasIndex(detalle => new { detalle.CarritoId, detalle.ProductoId }).IsUnique();
    }
}
