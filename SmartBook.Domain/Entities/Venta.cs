using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Domain.Entities
{
    public class Venta
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int UsuarioId { get; set; }
        public string NumeroReciboPago { get; set; }
        public DateTime FechaVenta { get; set; }
        public decimal Total { get; set; }

        public Cliente Cliente { get; set; }
        public Usuario Usuario { get; set; }
        public ICollection<DetalleVenta> Detalles { get; set; }
    }
}
