namespace SmartBook.Application.DTOs.Clientes
{
    public class ClienteCreateDTO
    {
        public string Identificacion { get; set; }
        public string Nombres { get; set; }
        public string Email { get; set; }
        public string Celular { get; set; }
        public DateTime FechaNacimiento { get; set; }
    }
}
