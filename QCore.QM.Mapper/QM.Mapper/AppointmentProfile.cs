using AutoMapper;
using NodaTime;
using QCore.QM.Clock.Implementation;
using QCore.QM.Clock.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.Mapper
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile():
            this(new NodaClock())
        {
        }

        public AppointmentProfile(INodaClock clock)
        {
            CreateMap<Appointment, AppointmentDto>()
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service.Name))
                .ForMember(dest => dest.Timeslot, opt => opt.MapFrom(src => ToLocalTime(src.TimeslotUTC, clock)))
                .ForMember(dest => dest.CreatedTimestamp, opt => opt.MapFrom(src => ToLocalTime(src.CreateTimestampUTC, clock)))
                .ForMember(dest => dest.CheckedInTimestamp, opt => opt.MapFrom(src => ToLocalTime(src.CheckinTimestampUTC, clock)));
                //.ForMember(dest => dest.CanCheckInNow, opt => opt.MapFrom(src => src.Service.Name));
        }

        private DateTime? ToLocalTime(Instant? utcTime, INodaClock clock)
        {
            return clock.ToLocal(utcTime)?.ToDateTimeUnspecified();
        }
    }
}
