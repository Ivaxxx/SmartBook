using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Application.DTOs.DetalleVentas
{
    public class DetalleVentaResponseDTO
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public int LoteId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
