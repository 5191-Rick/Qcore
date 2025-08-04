using AutoMapper;
using QCore.QM.Database;
using QCore.QM.DTO;

namespace QCore.QM.Mapper
{
    public class DisplayProfile : Profile
    {
        public DisplayProfile()
        {
            CreateMap<Display, QCoreDisplayDto>()
                .ForMember(dest => dest.MappedServicePoints, opt => opt.MapFrom(src => src.ServicePoints));
        }
    }
}
