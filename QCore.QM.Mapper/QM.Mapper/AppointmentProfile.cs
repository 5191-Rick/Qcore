using AutoMapper;
using NodaTime;
using QCore.QM.Clock.Implementation;
using QCore.QM.Clock.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.Mapper.Resolvers;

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
                .ForMember(dest => dest.CheckedInTimestamp, opt => opt.MapFrom(src => ToLocalTime(src.CheckinTimestampUTC, clock)))
                .ForMember(dest => dest.CanceledTimestamp, opt => opt.MapFrom(src => ToLocalTime(src.CanceledTimestampUTC, clock)))
                .ForMember(dest => dest.CanCheckInNow, opt => opt.MapFrom<AppointmentCanCheckInResolver>())
                .ForMember(dest => dest.IsLateForAppointment, opt => opt.MapFrom<AppointmentIsLateForAppointmentResolver>())
                .ForMember(dest => dest.CanBeCanceled, opt => opt.MapFrom<AppointmentCanBeCanceledResolver>());

            CreateMap<AppointmentReservation, AppointmentReservationDto>()
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service.Name))
                .ForMember(dest => dest.IsExpired, opt => opt.MapFrom(src => ExceededTime( src.ExpiryTimestampUTC, clock)))
                .ForMember(dest => dest.ExpiryTime, opt => opt.MapFrom(src => ToLocalTime(src.ExpiryTimestampUTC, clock)))
                .ForMember(dest => dest.Timeslot, opt => opt.MapFrom(src => ToLocalTime(src.TimeslotUTC, clock)))
                .ForMember(dest => dest.AppointmentReservationType, opt => opt.MapFrom(src => src.AppointmentReservationType.Name));

            CreateMap<AppointmentSetting, AppointmentSettingDto>()
                .ForMember(dest => dest.StartTimeSG, opt => opt.MapFrom(src => src.StartTimeSG!.Value.ToTimeOnly()));
        }

        private DateTime? ToLocalTime(Instant? utcTime, INodaClock clock)
        {
            return clock.ToLocal(utcTime)?.ToDateTimeUnspecified();
        }

        private bool ExceededTime(Instant utcTime, INodaClock clock)
        {
            return clock.Now > utcTime;
        }
    }
}
