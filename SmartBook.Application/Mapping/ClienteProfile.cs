using AutoMapper;
using SmartBook.Application.DTOs.Clientes;
using SmartBook.Domain.Entities;

namespace SmartBook.Application.Mapping
{
    public class ClienteProfile : Profile
    {
        public ClienteProfile()
        {
            CreateMap<Cliente, ClienteResponseDTO>();
            CreateMap<ClienteCreateDTO, Cliente>();
            CreateMap<ClienteUpdateDTO, Cliente>();
        }
    }
}
