using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Persistence.Data;

namespace SmartBook.Persistence.Repositories
{
    public class ClienteRepository : GenericRepository<Cliente>, IClienteRepository
    {
        public ClienteRepository(SmartBookDbContext context) : base(context)
        {
        }

        public async Task<Cliente?> GetByIdentificacionAsync(string identificacion)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Identificacion == identificacion);
        }
    }
}