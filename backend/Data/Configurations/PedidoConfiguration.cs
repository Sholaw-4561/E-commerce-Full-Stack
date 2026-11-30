using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce_Full_Stack_main.Data.Configurations;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");
        builder.HasKey(pedido => pedido.Id);

        builder.Property(pedido => pedido.Folio).HasMaxLength(30).IsRequired();
        builder.Property(pedido => pedido.UsuarioId).IsRequired();
        builder.Property(pedido => pedido.DireccionId).IsRequired();
        builder.Property(pedido => pedido.Fecha).IsRequired();
        builder.Property(pedido => pedido.Subtotal).HasPrecision(18, 2).IsRequired();
        builder.Property(pedido => pedido.CostoEnvio).HasPrecision(18, 2).IsRequired();
        builder.Property(pedido => pedido.Total).HasPrecision(18, 2).IsRequired();
        builder.Property(pedido => pedido.MetodoPago).HasMaxLength(20).IsRequired();
        builder.Property(pedido => pedido.Estado).HasMaxLength(20).HasDefaultValue("Pendiente").IsRequired();

        builder.HasIndex(pedido => pedido.Folio).IsUnique();
        builder.HasIndex(pedido => pedido.UsuarioId);
        builder.HasIndex(pedido => pedido.Estado);
        builder.HasOne(pedido => pedido.Direccion)
            .WithMany(direccion => direccion.Pedidos)
            .HasForeignKey(pedido => pedido.DireccionId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(pedido => pedido.Detalles)
            .WithOne(detalle => detalle.Pedido)
            .HasForeignKey(detalle => detalle.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
