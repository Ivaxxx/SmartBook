namespace SmartBook.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IClienteRepository Clientes { get; }
        IUsuarioRepository Usuarios { get; }
        ILibroRepository Libros { get; }
        ILoteRepository Lotes { get; }
        IVentaRepository Ventas { get; }
        IDetalleVentaRepository DetallesVenta { get; }

        Task<int> SaveAsync();
    }
}
