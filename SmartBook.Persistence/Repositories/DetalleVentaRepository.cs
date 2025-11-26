using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Persistence.Data;

namespace SmartBook.Persistence.Repositories
{
    public class DetalleVentaRepository : GenericRepository<DetalleVenta>, IDetalleVentaRepository
    {
        public DetalleVentaRepository(SmartBookDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<DetalleVenta>> GetByVentaAsync(int ventaId)
        {
            return await _dbSet
                .Where(d => d.VentaId == ventaId)
                .ToListAsync();
        }
    }
}
