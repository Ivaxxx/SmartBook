using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces
{
    public interface ILoteRepository : IGenericRepository<LoteIngreso>
    {
        Task<IEnumerable<LoteIngreso>> GetByLibroAsync(int libroId);
        Task<LoteIngreso?> GetByCodigoAsync(string codigo);
    }
}
