using E_Commerce_Full_Stack_main.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce_Full_Stack_main.Data.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");
        builder.HasKey(categoria => categoria.Id);

        builder.Property(categoria => categoria.Nombre).HasMaxLength(60).IsRequired();
        builder.Property(categoria => categoria.Descripcion).HasMaxLength(300).IsRequired();
        builder.Property(categoria => categoria.Activa).HasDefaultValue(false).IsRequired();

        builder.HasMany(categoria => categoria.Productos)
            .WithOne(producto => producto.Categoria)
            .HasForeignKey(producto => producto.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
