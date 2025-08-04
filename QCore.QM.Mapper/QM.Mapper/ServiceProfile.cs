using AutoMapper;
using QCore.QM.DTO;

namespace QCore.QM.Mapper
{
    public class ServiceProfile : Profile
    {
        public ServiceProfile()
        {
            CreateMap<QCore.QM.Database.Service, QCoreServiceDto>();

            CreateMap<QCore.QM.Database.Service, QCoreServiceCompactDto>();
        }
    }
}
