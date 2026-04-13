using AutoMapper;
using QCore.QM.Database;
using QCore.QM.DTO.ServicePoint;
using QCore.QM.Mapper.Resolvers;

namespace QCore.QM.Mapper
{
    public class OtpProfile : Profile
    {
        public OtpProfile()
        {
            CreateMap<OTP, OtpDto>()
                .ForMember(dest => dest.MaxTries, opt => opt.MapFrom<OtpMaxTriesResolver>());
        }
    }
}
