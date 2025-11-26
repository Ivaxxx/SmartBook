using SmartBook.Application.DTOs.Lotes;

namespace SmartBook.Application.Interfaces.Services
{
    public interface ILoteService
    {
        Task<IEnumerable<LoteResponseDTO>> GetAllAsync();
        Task<LoteResponseDTO?> GetByIdAsync(int id);
        Task<LoteResponseDTO> CreateAsync(LoteCreateDTO dto);
    }
}
