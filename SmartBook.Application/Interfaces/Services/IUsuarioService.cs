using SmartBook.Application.DTOs.Usuarios;

namespace SmartBook.Application.Interfaces.Services
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioResponseDTO>> GetAllAsync();
        Task<UsuarioResponseDTO?> GetByIdAsync(int id);
        Task<UsuarioResponseDTO> CreateAsync(UsuarioCreateDTO dto);
        Task<bool> UpdateAsync(int id, UsuarioUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> VerificarCuentaAsync(string token, string email);
    }
}
