using AutoMapper;
using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.Identity;

namespace QCore.QM.Mapper
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.DisplayName))
                .ForMember(dest => dest.MappedModulesList, opt => opt.MapFrom(src => src.Modules));
            CreateMap<User, UserContextDto>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.DisplayName));
        }
    }
}
