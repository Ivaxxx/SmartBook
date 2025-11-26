using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartBook.Domain.Entities;

namespace SmartBook.Persistence.Data.Configurations
{
    public class ClienteConfiguracion : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("clientes");

            builder.Property(x => x.Id).HasColumnName("id");

            builder.Property(x => x.Identificacion)
                .HasColumnName("identificacion")
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.Nombres)
                .HasColumnName("nombres")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Email)
                .HasColumnName("email")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Celular)
                .HasColumnName("celular")
                .IsRequired()
                .HasMaxLength(15);

            builder.Property(x => x.FechaNacimiento)
                .HasColumnName("fecha_nacimiento");

            builder.Property(x => x.FechaCreacion)
                .HasColumnName("fecha_creacion");

            builder.Property(x => x.FechaUltimaActualizacion)
                .HasColumnName("fecha_ultima_actualizacion");

            builder.HasIndex(x => x.Identificacion);
            builder.HasIndex(x => x.Email);
        }
    }
}
