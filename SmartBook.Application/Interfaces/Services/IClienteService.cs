using SmartBook.Application.DTOs.Clientes;

namespace SmartBook.Application.Interfaces.Services
{
    public interface IClienteService
    {
        Task<IEnumerable<ClienteResponseDTO>> GetAllAsync();
        Task<ClienteResponseDTO?> GetByIdAsync(int id);
        Task<ClienteResponseDTO> CreateAsync(ClienteCreateDTO dto);
        Task<bool> UpdateAsync(int id, ClienteUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
