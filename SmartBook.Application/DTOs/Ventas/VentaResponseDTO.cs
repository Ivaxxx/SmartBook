namespace SmartBook.Application.DTOs.Ventas
{
    public class VentaResponseDTO
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int UsuarioId { get; set; }
        public string NumeroReciboPago { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }
    }
}
