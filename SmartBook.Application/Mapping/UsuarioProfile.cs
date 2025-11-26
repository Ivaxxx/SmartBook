using AutoMapper;
using SmartBook.Application.DTOs.Usuarios;
using SmartBook.Domain.Entities;

namespace SmartBook.Application.Mapping
{
    public class UsuarioProfile : Profile
    {
        public UsuarioProfile()
        {
            CreateMap<Usuario, UsuarioResponseDTO>();
            CreateMap<UsuarioCreateDTO, Usuario>();
            CreateMap<UsuarioUpdateDTO, Usuario>();
        }
    }
}
