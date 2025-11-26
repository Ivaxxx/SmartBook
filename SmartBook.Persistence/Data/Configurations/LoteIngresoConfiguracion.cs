using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartBook.Domain.Entities;

namespace SmartBook.Persistence.Data.Configurations
{
    public class LoteIngresoConfiguracion: IEntityTypeConfiguration<LoteIngreso>
    {
        public void Configure(EntityTypeBuilder<LoteIngreso> builder)
        {
            builder.ToTable("lotes_ingreso");

            builder.Property(x => x.CodigoLote)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(x => x.UnidadesIngresadas)
                .IsRequired();

            builder.Property(x => x.StockActual)
                .IsRequired();

            builder.Property(x => x.ValorCompra)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(x => x.ValorVentaPublico)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.HasIndex(x => x.CodigoLote);

            builder.HasOne(x => x.Libro)
                .WithMany(x => x.Lotes)
                .HasForeignKey(x => x.LibroId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Usuario)
                .WithMany(x => x.LotesIngresados)
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
