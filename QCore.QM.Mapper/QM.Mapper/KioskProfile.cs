using AutoMapper;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.Mapper
{
    public class KioskProfile : Profile
    {
        public KioskProfile()
        {
            CreateMap<Kiosk, QCoreKioskDto>()
                .ForMember(dest => dest.MappedServices, opt => opt.MapFrom(src => src.Services))
                .ForMember(dest => dest.MappedMedias, opt => opt.MapFrom(src => src.Medias));


            CreateMap<Kiosk, QCoreEKioskDto>()
                .ForMember(dest => dest.MappedServices, opt => opt.MapFrom(src => src.Services))
                .ForMember(dest => dest.MappedMedias, opt => opt.MapFrom(src => src.Medias));

        }
    }
}
