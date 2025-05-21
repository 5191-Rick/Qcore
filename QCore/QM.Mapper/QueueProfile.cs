using AutoMapper;
using NodaTime;
using QCore.QM.DAL.Implementation;
using QCore.QM.DAL.Interface;
using QCore.QM.DTO;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            CreateMap<QCore.QM.Database.QCoreQueue, QCoreQueueDto>()// read from db to queueDTO
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name))
                .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => ToLocalTime(src.CreateTimeUTC, clock)))
                .ForMember(dest => dest.ServingTime, opt => opt.MapFrom(src => ToLocalTime(src.ServingTimeUTC, clock)))
                .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => ToLocalTime(src.EndTimeUTC, clock)))
                .ForMember(dest => dest.ServicePointName, opt => opt.MapFrom(src => src.ServicePoint != null ? src.ServicePoint.Name : null))
                .ForMember(dest => dest.ServicePointGuid, opt => opt.MapFrom(src => src.ServicePoint != null ? src.ServicePoint.Guid.ToString() : null));
            //CreateMap<QCore.QM.Database.Queue, QueueDto>()// read from db to queueDTO
            //    .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name));

        }

        private DateTime? ToLocalTime(Instant? utcTime, INodaClock clock)
        {
            return clock.ToLocal(utcTime)?.ToDateTimeUnspecified();
        }
    }
}
