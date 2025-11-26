using AutoMapper;
using SmartBook.Application.DTOs.Ventas;
using SmartBook.Domain.Entities;

namespace SmartBook.Application.Mapping
{
    public class VentaProfile : Profile
    {
        public VentaProfile()
        {
            CreateMap<Venta, VentaResponseDTO>();
            CreateMap<VentaCreateDTO, Venta>();
        }
    }
}
