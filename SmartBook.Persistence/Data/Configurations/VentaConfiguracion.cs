using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Persistence.Data.Configurations
{
    public class VentaConfiguracion: IEntityTypeConfiguration<Venta>
    {
        public void Configure(EntityTypeBuilder<Venta> builder)
        {
            builder.ToTable("ventas");

            builder.Property(x => x.NumeroReciboPago)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Total)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.HasIndex(x => x.FechaVenta);
            builder.HasIndex(x => x.ClienteId);

            builder.HasOne(x => x.Cliente)
                .WithMany(x => x.Ventas)
                .HasForeignKey(x => x.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Usuario)
                .WithMany(x => x.VentasRealizadas)
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
