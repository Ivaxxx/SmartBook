using AutoMapper;
using SmartBook.Application.DTOs.Ventas;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;

namespace SmartBook.Application.Interfaces.Services
{
    public class VentaService : IVentaService
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public VentaService(IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        public Task<VentaResponseDTO> CreateAsync(VentaCreateDTO dto)
        {
            throw new NotImplementedException();
        }

        public async Task<VentaResponseDTO> CreateVentaAsync(VentaCreateDTO dto)
        {
            var venta = _mapper.Map<Venta>(dto);
            await _unit.Ventas.AddAsync(venta);

            decimal total = 0;

            foreach (var item in dto.Detalles)
            {
                var lote = await _unit.Lotes.GetByIdAsync(item.LoteId);
                if (lote == null)
                    throw new InvalidOperationException("Lote no encontrado");

                if (lote.StockActual < item.Cantidad)
                    throw new InvalidOperationException("Stock insuficiente");

                lote.StockActual -= item.Cantidad;
                _unit.Lotes.Update(lote);

                var libro = await _unit.Libros.GetByIdAsync(lote.LibroId);
                libro.Stock -= item.Cantidad;
                _unit.Libros.Update(libro);

                var detalle = new DetalleVenta
                {
                    VentaId = venta.Id,
                    LoteId = lote.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = lote.ValorVentaPublico,
                    Subtotal = lote.ValorVentaPublico * item.Cantidad
                };

                total += detalle.Subtotal;

                await _unit.DetallesVenta.AddAsync(detalle);
            }

            venta.Total = total;
            await _unit.SaveAsync();

            return _mapper.Map<VentaResponseDTO>(venta);
        }

        public Task<IEnumerable<VentaResponseDTO>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<VentaResponseDTO?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
