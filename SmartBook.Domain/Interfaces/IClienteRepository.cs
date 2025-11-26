using SmartBook.Domain.Entities;
using System.Linq.Expressions;

namespace SmartBook.Domain.Interfaces
{
    public interface IClienteRepository : IGenericRepository<Cliente>
    {
        Task<Cliente?> GetByIdentificacionAsync(string identificacion);

    }
}
