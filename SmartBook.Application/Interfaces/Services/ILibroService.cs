using SmartBook.Application.DTOs.Libros;

namespace SmartBook.Application.Interfaces.Services
{
    public interface ILibroService
    {
        Task<IEnumerable<LibroResponseDTO>> GetAllAsync();
        Task<LibroResponseDTO?> GetByIdAsync(int id);
        Task<LibroResponseDTO> CreateAsync(LibroCreateDTO dto);
        Task<bool> UpdateAsync(int id, LibroUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
