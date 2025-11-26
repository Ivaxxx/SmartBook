namespace SmartBook.Application.DTOs.DetalleVentas
{
    public class DetalleVentaCreateDTO
    {
        public int VentaId { get; set; }
        public int LoteId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
