using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce_Full_Stack_main.Data.Configurations;

public class DetallePedidoConfiguration : IEntityTypeConfiguration<DetallePedido>
{
    public void Configure(EntityTypeBuilder<DetallePedido> builder)
    {
        builder.ToTable("DetallesPedido");
        builder.HasKey(detalle => detalle.Id);

        builder.Property(detalle => detalle.PedidoId).IsRequired();
        builder.Property(detalle => detalle.ProductoId).IsRequired();
        builder.Property(detalle => detalle.Cantidad).IsRequired();
        builder.Property(detalle => detalle.PrecioUnitario).HasPrecision(18, 2).IsRequired();
        builder.Property(detalle => detalle.Subtotal).HasPrecision(18, 2).IsRequired();
    }
}
