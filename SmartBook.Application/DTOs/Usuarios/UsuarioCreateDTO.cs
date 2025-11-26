namespace SmartBook.Application.DTOs.Usuarios
{
    public class UsuarioCreateDTO
    {
        public string Identificacion { get; set; }
        public string Nombres { get; set; }
        public string CorreoInstitucional { get; set; }
        public string Contrasena { get; set; }
        public string Rol { get; set; }
    }
}
