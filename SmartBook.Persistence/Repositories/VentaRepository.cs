using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Persistence.Data;

namespace SmartBook.Persistence.Repositories
{
    public class VentaRepository : GenericRepository<Venta>, IVentaRepository
    {
        public VentaRepository(SmartBookDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Venta>> GetByClienteAsync(int clienteId)
        {
            return await _dbSet
                .Where(v => v.ClienteId == clienteId)
                .OrderByDescending(v => v.FechaVenta)
                .ToListAsync();
        }

        public async Task<IEnumerable<Venta>> GetByUsuarioAsync(int usuarioId)
        {
            return await _dbSet
                .Where(v => v.UsuarioId == usuarioId)
                .OrderByDescending(v => v.FechaVenta)
                .ToListAsync();
        }
    }
}