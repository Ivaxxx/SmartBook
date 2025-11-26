using SmartBook.Application.DTOs.Ventas;

namespace SmartBook.Application.Interfaces.Services
{
    public interface IVentaService
    {
        Task<VentaResponseDTO> CreateAsync(VentaCreateDTO dto);
        Task<VentaResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<VentaResponseDTO>> GetAllAsync();
    }
}
