using AutoMapper;
using NodaTime;
using QCore.QM.Clock.Implementation;
using QCore.QM.Clock.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.QueueReportByServiceServingTimeDto;
using QCore.QM.Mapper.Resolvers;

namespace QCore.QM.Mapper
{
    public class QueueProfile : Profile
    {
        public QueueProfile():
            this(new NodaClock())
        {
        }

        public QueueProfile(INodaClock clock)
        {
            CreateMap<QCore.QM.Database.Queue, QCoreQueueDto>()// read from db to queueDTO
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name))
                .ForMember(dest => dest.IsFromAppointment, opt => opt.MapFrom(src => src.AppointmentId == null))
                .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => ToLocalTime(src.WaitingTimeUTC, clock)))
                .ForMember(dest => dest.ServingTime, opt => opt.MapFrom(src => ToLocalTime(src.ServingTimeUTC, clock)))
                .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => ToLocalTime(src.EndTimeUTC, clock)))
                .ForMember(dest => dest.CurrentPosition, opt => opt.MapFrom<QueueWaitingInFrontResolver>())
                .ForMember(dest => dest.ServicePointName, opt => opt.MapFrom(src => src.CurrentServicePoint != null ? src.CurrentServicePoint.Name : null))
                .ForMember(dest => dest.ServicePointGuid, opt => opt.MapFrom(src => src.CurrentServicePoint != null ? src.CurrentServicePoint.Guid.ToString() : null));
            //CreateMap<QCore.QM.Database.Queue, QueueDto>()// read from db to queueDTO
            //    .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name));

            CreateMap<QCore.QM.Database.QueueStatus, QueueStatusDto>();
        }
        private DateTime? ToLocalTime(Instant? utcTime, INodaClock clock)
        {
            return clock.ToLocal(utcTime)?.ToDateTimeUnspecified();
        }
    }
}
