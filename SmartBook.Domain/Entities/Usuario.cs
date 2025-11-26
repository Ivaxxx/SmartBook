namespace SmartBook.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Identificacion { get; set; }
        public string Nombres { get; set; }
        public string CorreoInstitucional { get; set; }
        public string Contrasena { get; set; }
        public string Rol { get; set; }
        public bool CuentaConfirmada { get; set; }
        public string TokenVerificacion {  get; set; }
        public DateTime? TokenExpiracion { get; set; }
        public DateTime FechaCreacion { get; set; }

        public ICollection<LoteIngreso> LotesIngresados { get; set; }
        public ICollection<Venta> VentasRealizadas { get; set; }
    }
}
