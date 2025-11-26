using SmartBook.Domain.Entities;
using System.Linq.Expressions;

namespace SmartBook.Domain.Interfaces
{
    public interface IUsuarioRepository : IGenericRepository<Usuario>
    {
        Task<Usuario?> GetByCorreoAsync(string correo);
        Task<Usuario?> GetByIdentificacionAsync(string identificacion);

    }
}
