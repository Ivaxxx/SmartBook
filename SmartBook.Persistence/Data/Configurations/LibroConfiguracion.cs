using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartBook.Domain.Entities;

namespace SmartBook.Persistence.Data.Configurations
{
    public class LibroConfiguracion: IEntityTypeConfiguration<Libro>
    {
        public void Configure(EntityTypeBuilder<Libro> builder)
        {
            builder.ToTable("libros");

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Nivel)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Tipo)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Editorial)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Edicion)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Stock)
                .IsRequired();

            builder.HasIndex(x => x.Nombre);

            builder.HasIndex(x => new { x.Nombre, x.Nivel, x.Tipo, x.Editorial, x.Edicion })
                .IsUnique();
        }
    }
}
