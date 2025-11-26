using SmartBook.Application.DTOs.DetalleVentas;

namespace SmartBook.Application.DTOs.Ventas
{
    public class VentaCreateDTO
    {
        public int ClienteId { get; set; }
        public int UsuarioId { get; set; }
        public string NumeroReciboPago { get; set; }
        public decimal Total { get; set; }
        public List<DetalleVentaCreateDTO> Detalles { get; set; } = new();
    }
}
