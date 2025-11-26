using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Persistence.Data;

namespace SmartBook.Persistence.Repositories
{
    public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(SmartBookDbContext context) : base(context)
        {
        }

        public async Task<Usuario?> GetByCorreoAsync(string correo)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.CorreoInstitucional == correo);
        }

        public async Task<Usuario?> GetByIdentificacionAsync(string identificacion)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Identificacion == identificacion);
        }
    }
}