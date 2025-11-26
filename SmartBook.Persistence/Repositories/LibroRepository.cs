using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Persistence.Data;

namespace SmartBook.Persistence.Repositories
{
    public class LibroRepository : GenericRepository<Libro>, ILibroRepository
    {
        public LibroRepository(SmartBookDbContext context) : base(context)
        {
        }

        public async Task<Libro?> GetByFullDataAsync(string nombre, string nivel, string tipo, string editorial, string edicion)
        {
            return await _dbSet.FirstOrDefaultAsync(l =>
                l.Nombre == nombre &&
                l.Nivel == nivel &&
                l.Tipo == tipo &&
                l.Editorial == editorial &&
                l.Edicion == edicion
            );
        }
    }
}