using AutoMapper;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.Mapper
{
    public class ServicePointProfile : Profile
    {
        public ServicePointProfile()
        {
            CreateMap<QCore.QM.Database.ServicePoint, QCoreServicePointDto>()
                .ForMember(dest => dest.MappedServices, opt => opt.MapFrom(src => src.ServicePointServiceMappings));
        }
    }
}
