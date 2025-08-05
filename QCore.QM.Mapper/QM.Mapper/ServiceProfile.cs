using AutoMapper;
using QCore.QM.DTO.DataModel;
using QCore.QM.Helper;

namespace QCore.QM.Mapper
{
    public class ServiceProfile : Profile
    {
        public ServiceProfile()
        {
            CreateMap<QCore.QM.Database.Service, QCoreServiceDto>();

            CreateMap<QCore.QM.Database.Service, QCoreServiceCompactDto>();

            CreateMap<QCore.QM.Database.Service, QCoreServiceCompactForKioskDto>()
                .ForMember(dest => dest.NumberOfWaitingQueues, opt => opt.MapFrom(src => src.Queues.Count(q => q.StatusId == (int)QueueStatusEnum.Waiting)));
        }
    }
}
