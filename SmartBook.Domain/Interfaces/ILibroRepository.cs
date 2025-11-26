using SmartBook.Domain.Entities;
using System.Linq.Expressions;

namespace SmartBook.Domain.Interfaces
{
    public interface ILibroRepository : IGenericRepository<Libro>
    {
        Task<Libro?> GetByFullDataAsync(string nombre, string nivel, string tipo, string editorial, string edicion);

    }
}
