using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using System.Reflection;

namespace SmartBook.Persistence.Data
{
    public class SmartBookDbContext: DbContext
    {
        public SmartBookDbContext(DbContextOptions<SmartBookDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<LoteIngreso> LotesIngreso { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

    }
}
