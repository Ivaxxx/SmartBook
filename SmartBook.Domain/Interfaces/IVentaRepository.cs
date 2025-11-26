using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces
{
    public interface IVentaRepository : IGenericRepository<Venta>
    {
        Task<IEnumerable<Venta>> GetByClienteAsync(int clienteId);
        Task<IEnumerable<Venta>> GetByUsuarioAsync(int usuarioId);
    }
}
