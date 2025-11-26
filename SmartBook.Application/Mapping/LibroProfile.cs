using AutoMapper;
using SmartBook.Application.DTOs.Libros;
using SmartBook.Domain.Entities;

namespace SmartBook.Application.Mapping
{
    public class LibroProfile : Profile
    {
        public LibroProfile()
        {
            CreateMap<Libro, LibroResponseDTO>();
            CreateMap<LibroCreateDTO, Libro>();
            CreateMap<LibroUpdateDTO, Libro>();
        }
    }
}
