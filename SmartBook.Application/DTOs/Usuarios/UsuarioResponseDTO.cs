namespace SmartBook.Application.DTOs.Usuarios
{
    public class UsuarioResponseDTO
    {
        public int Id { get; set; }
        public string Identificacion { get; set; }
        public string Nombres { get; set; }
        public string CorreoInstitucional { get; set; }
        public string Rol { get; set; }
        public bool CuentaConfirmada { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
