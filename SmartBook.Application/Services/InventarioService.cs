using AutoMapper;
using SmartBook.Application.Interfaces.Services;
using SmartBook.Application.DTOs.Lotes;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;

namespace SmartBook.Application.Services
{
    public class InventarioService : ILoteService
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public InventarioService(IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }


        public async Task<IEnumerable<LoteResponseDTO>> GetAllAsync()
        {
            var lotes = await _unit.Lotes.GetAllAsync();
            return _mapper.Map<IEnumerable<LoteResponseDTO>>(lotes);
        }

        public Task<LoteResponseDTO?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<LoteResponseDTO> CreateAsync(LoteCreateDTO dto)
        {
            var libro = await _unit.Libros.GetByIdAsync(dto.LibroId);
            if (libro == null)
                throw new KeyNotFoundException("El libro no existe");

            var entity = _mapper.Map<LoteIngreso>(dto);
            entity.StockActual = dto.UnidadesIngresadas;

            await _unit.Lotes.AddAsync(entity);

            libro.Stock += dto.UnidadesIngresadas;
            _unit.Libros.Update(libro);

            await _unit.SaveAsync();

            return _mapper.Map<LoteResponseDTO>(entity);
        }
    }
}
