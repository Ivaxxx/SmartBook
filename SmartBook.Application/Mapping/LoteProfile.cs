using AutoMapper;
using SmartBook.Application.DTOs.Lotes;
using SmartBook.Domain.Entities;

namespace SmartBook.Application.Mapping
{
    public class LoteProfile : Profile
    {
        public LoteProfile()
        {
            CreateMap<LoteIngreso, LoteResponseDTO>();

            CreateMap<LoteCreateDTO, LoteIngreso>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.StockActual, opt => opt.Ignore());
        }
    }
}
