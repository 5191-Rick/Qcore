using AutoMapper;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.Mapper
{
    public class DisplayProfile : Profile
    {
        public DisplayProfile()
        {
            CreateMap<Display, QCoreDisplayDto>()
                .ForMember(dest => dest.MappedServicePoints, opt => opt.MapFrom(src => src.ServicePoints))
                .ForMember(dest => dest.MappedMedias, opt => opt.MapFrom(src => src.Medias));

            CreateMap<Display, QCoreDisplayNoCodeDto>()
                .ForMember(dest => dest.MappedServicePoints, opt => opt.MapFrom(src => src.ServicePoints))
                .ForMember(dest => dest.MappedMedias, opt => opt.MapFrom(src => src.Medias));


        }
    }
}
