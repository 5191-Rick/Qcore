using AutoMapper;
using NodaTime;
using QCore.QM.Clock.Implementation;
using QCore.QM.Clock.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.QueueReportByServiceServingTimeDto;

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
                .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => ToLocalTime(src.WaitingTimeUTC, clock)))
                .ForMember(dest => dest.ServingTime, opt => opt.MapFrom(src => ToLocalTime(src.ServingTimeUTC, clock)))
                .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => ToLocalTime(src.EndTimeUTC, clock)))
                .ForMember(dest => dest.ServicePointName, opt => opt.MapFrom(src => src.CurrentServicePoint != null ? src.CurrentServicePoint.Name : null))
                .ForMember(dest => dest.ServicePointGuid, opt => opt.MapFrom(src => src.CurrentServicePoint != null ? src.CurrentServicePoint.Guid.ToString() : null));
            //CreateMap<QCore.QM.Database.Queue, QueueDto>()// read from db to queueDTO
            //    .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name));

            CreateMap<QueueJourney, QueueAuditReportQueueJourneyDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.Name))
                .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(src => ToLocalTime(src.TimestampUTC, clock)))
                .ForMember(dest => dest.Action, opt => opt.MapFrom(src => src.QueueJourneyAction.Name))
                .ForMember(dest => dest.Service, opt => opt.MapFrom(src => src.Service.Name))
                .ForMember(dest => dest.User, opt => opt.MapFrom(src => (src.User != null) ? src.User.DisplayName : "-"))
                .ForMember(dest => dest.ServicePoint, opt => opt.MapFrom(src => (src.ServicePoint != null) ? src.ServicePoint.Name : "-"));

            CreateMap<QCore.QM.Database.Queue, QueueAuditReportQueueDto>()// read from db to queueDTO
                .ForMember(dest => dest.QueueNumber, opt => opt.MapFrom(src => src.QueueNumber))
                .ForMember(dest => dest.Remarks, opt => opt.MapFrom(src => src.Remarks))
                .ForMember(dest => dest.Journeys, opt => opt.MapFrom(src => src.QueueJourneys.OrderBy(qj => qj.TimestampUTC)));
        }

        private DateTime? ToLocalTime(Instant? utcTime, INodaClock clock)
        {
            return clock.ToLocal(utcTime)?.ToDateTimeUnspecified();
        }
    }
}
