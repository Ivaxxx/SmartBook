namespace SmartBook.Application.DTOs.Usuarios
{
    public class AuthResponseDTO
    {
        public string Token { get; set; }
        public DateTime Expira { get; set; }
        public UsuarioResponseDTO Usuario { get; set; }
    }
}
