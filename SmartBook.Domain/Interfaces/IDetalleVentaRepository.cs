using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces
{
    public interface IDetalleVentaRepository : IGenericRepository<DetalleVenta>
    {
        Task<IEnumerable<DetalleVenta>> GetByVentaAsync(int ventaId);
    }
}
