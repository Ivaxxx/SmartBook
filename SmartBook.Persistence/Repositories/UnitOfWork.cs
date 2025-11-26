using SmartBook.Domain.Interfaces;
using SmartBook.Persistence.Data;

namespace SmartBook.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SmartBookDbContext _context;

        public IClienteRepository Clientes { get; }
        public IUsuarioRepository Usuarios { get; }
        public ILibroRepository Libros { get; }
        public ILoteRepository Lotes { get; }
        public IVentaRepository Ventas { get; }
        public IDetalleVentaRepository DetallesVenta { get; }

        public UnitOfWork(
            SmartBookDbContext context,
            IClienteRepository clientes,
            IUsuarioRepository usuarios,
            ILibroRepository libros,
            ILoteRepository lotes,
            IVentaRepository ventas,
            IDetalleVentaRepository detallesVenta)
        {
            _context = context;
            Clientes = clientes;
            Usuarios = usuarios;
            Libros = libros;
            Lotes = lotes;
            Ventas = ventas;
            DetallesVenta = detallesVenta;
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
