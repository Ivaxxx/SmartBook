using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartBook.Domain.Entities;

namespace SmartBook.Persistence.Data.Configurations
{
    public class UsuarioConfiguracion: IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("usuarios");

            builder.Property(x => x.Identificacion)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.Nombres)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.CorreoInstitucional)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Contrasena)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(x => x.Rol)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(x => x.CuentaConfirmada)
                .HasDefaultValue(false);

            builder.Property(x => x.TokenExpiracion)
                .IsRequired(false);

            builder.HasIndex(x => x.Identificacion);
            builder.HasIndex(x => x.CorreoInstitucional);
        }
    }
}
