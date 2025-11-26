namespace SmartBook.Domain.Entities
{
    public class LoteIngreso
    {
        public int Id { get; set; }
        public string CodigoLote { get; set; }
        public int LibroId { get; set; }
        public int UsuarioId { get; set; }
        public int UnidadesIngresadas { get; set; }
        public int StockActual { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVentaPublico { get; set; }
        public DateTime FechaIngreso { get; set; }

        public Libro Libro { get; set; }
        public Usuario Usuario { get; set; }

        public ICollection<DetalleVenta> DetallesVenta { get; set; }
    }
}
