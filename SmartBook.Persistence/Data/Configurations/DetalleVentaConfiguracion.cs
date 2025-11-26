using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartBook.Domain.Entities;

namespace SmartBook.Persistence.Data.Configurations
{
    public class DetalleVentaConfiguracion
    {
        public void Configure(EntityTypeBuilder<DetalleVenta> builder)
        {
            builder.ToTable("detalle_ventas");

            builder.Property(x => x.Cantidad)
                .IsRequired();

            builder.Property(x => x.PrecioUnitario)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(x => x.Subtotal)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.HasIndex(x => x.VentaId);
            builder.HasIndex(x => x.LoteId);

            builder.HasOne(x => x.Venta)
                .WithMany(x => x.Detalles)
                .HasForeignKey(x => x.VentaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Lote)
                .WithMany(x => x.DetallesVenta)
                .HasForeignKey(x => x.LoteId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
