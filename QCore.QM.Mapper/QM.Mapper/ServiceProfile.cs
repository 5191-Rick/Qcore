using AutoMapper;
using QCore.QM.Common;
using QCore.QM.DTO.DataModel;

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

            CreateMap<QCore.QM.Database.ServicePointServiceMapping, QCoreServiceWithPriorityDto>()
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Service.Name))
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Service.Guid));
        }
    }
}
