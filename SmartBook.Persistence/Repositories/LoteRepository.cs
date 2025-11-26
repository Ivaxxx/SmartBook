using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Persistence.Data;

namespace SmartBook.Persistence.Repositories
{
    public class LoteRepository : GenericRepository<LoteIngreso>, ILoteRepository
    {
        public LoteRepository(SmartBookDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<LoteIngreso>> GetByLibroAsync(int libroId)
        {
            return await _dbSet
                .Where(l => l.LibroId == libroId)
                .OrderByDescending(l => l.FechaIngreso)
                .ToListAsync();
        }

        public async Task<LoteIngreso?> GetByCodigoAsync(string codigo)
        {
            return await _dbSet.FirstOrDefaultAsync(l => l.CodigoLote == codigo);
        }
    }
}