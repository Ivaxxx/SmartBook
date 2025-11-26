using AutoMapper;
using SmartBook.Application.DTOs.Clientes;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Application.Interfaces.Services;

namespace SmartBook.Application.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public ClienteService(IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ClienteResponseDTO>> GetAllAsync()
        {
            var clientes = await _unit.Clientes.GetAllAsync();
            return _mapper.Map<IEnumerable<ClienteResponseDTO>>(clientes);
        }

        public async Task<ClienteResponseDTO> GetByIdAsync(int id)
        {
            var cliente = await _unit.Clientes.GetByIdAsync(id);
            if (cliente == null)
                throw new KeyNotFoundException("Cliente no encontrado");

            return _mapper.Map<ClienteResponseDTO>(cliente);
        }

        public async Task<ClienteResponseDTO> CreateAsync(ClienteCreateDTO dto)
        {
            var exists = await _unit.Clientes.ExistsAsync(c =>
                c.Identificacion == dto.Identificacion ||
                c.Email == dto.Email ||
                c.Celular == dto.Celular
            );

            if (exists)
                throw new InvalidOperationException("La identificación, email o celular ya existen");

            var entity = _mapper.Map<Cliente>(dto);

            await _unit.Clientes.AddAsync(entity);
            await _unit.SaveAsync();

            return _mapper.Map<ClienteResponseDTO>(entity);
        }

        public async Task<ClienteResponseDTO> UpdateAsync(int id, ClienteUpdateDTO dto)
        {
            var cliente = await _unit.Clientes.GetByIdAsync(id);
            if (cliente == null)
                throw new KeyNotFoundException("Cliente no encontrado");

            _mapper.Map(dto, cliente);

            _unit.Clientes.Update(cliente);
            await _unit.SaveAsync();

            return _mapper.Map<ClienteResponseDTO>(cliente);
        }

        public async Task DeleteAsync(int id)
        {
            var cliente = await _unit.Clientes.GetByIdAsync(id);
            if (cliente == null)
                throw new KeyNotFoundException("Cliente no encontrado");

            _unit.Clientes.Delete(cliente);
            await _unit.SaveAsync();
        }

        Task<bool> IClienteService.UpdateAsync(int id, ClienteUpdateDTO dto)
        {
            throw new NotImplementedException();
        }

        Task<bool> IClienteService.DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
