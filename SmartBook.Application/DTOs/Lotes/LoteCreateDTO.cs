namespace SmartBook.Application.DTOs.Lotes
{
    public class LoteCreateDTO
    {
        public string CodigoLote { get; set; }
        public int LibroId { get; set; }
        public int UsuarioId { get; set; }
        public int UnidadesIngresadas { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVentaPublico { get; set; }
    }
}
