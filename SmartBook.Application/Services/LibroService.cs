using AutoMapper;
using SmartBook.Application.DTOs.Libros;
using SmartBook.Application.Interfaces.Services;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Application.Services
{
    public class LibroService : ILibroService
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public LibroService(IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LibroResponseDTO>> GetAllAsync()
        {
            var libros = await _unit.Libros.GetAllAsync();
            return _mapper.Map<IEnumerable<LibroResponseDTO>>(libros);
        }

        public async Task<LibroResponseDTO> GetByIdAsync(int id)
        {
            var libro = await _unit.Libros.GetByIdAsync(id);
            if (libro == null)
                throw new KeyNotFoundException("Libro no encontrado");

            return _mapper.Map<LibroResponseDTO>(libro);
        }

        public async Task<LibroResponseDTO> CreateAsync(LibroCreateDTO dto)
        {
            var exists = await _unit.Libros.ExistsAsync(l =>
                l.Nombre == dto.Nombre &&
                l.Nivel == dto.Nivel &&
                l.Tipo == dto.Tipo &&
                l.Editorial == dto.Editorial &&
                l.Edicion == dto.Edicion
            );

            if (exists)
                throw new InvalidOperationException("El libro ya existe");

            var entity = _mapper.Map<Libro>(dto);

            await _unit.Libros.AddAsync(entity);
            await _unit.SaveAsync();

            return _mapper.Map<LibroResponseDTO>(entity);
        }

        public async Task<LibroResponseDTO> UpdateAsync(int id, LibroUpdateDTO dto)
        {
            var libro = await _unit.Libros.GetByIdAsync(id);
            if (libro == null)
                throw new KeyNotFoundException("Libro no encontrado");

            _mapper.Map(dto, libro);

            _unit.Libros.Update(libro);
            await _unit.SaveAsync();

            return _mapper.Map<LibroResponseDTO>(libro);
        }

        public async Task DeleteAsync(int id)
        {
            var libro = await _unit.Libros.GetByIdAsync(id);
            if (libro == null)
                throw new KeyNotFoundException("Libro no encontrado");

            _unit.Libros.Delete(libro);
            await _unit.SaveAsync();
        }

        Task<bool> ILibroService.UpdateAsync(int id, LibroUpdateDTO dto)
        {
            throw new NotImplementedException();
        }

        Task<bool> ILibroService.DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
