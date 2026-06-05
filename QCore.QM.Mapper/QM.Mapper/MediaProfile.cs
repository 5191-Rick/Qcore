using AutoMapper;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.Mapper
{
    public class MediaProfile : Profile
    {
        public MediaProfile()
        {
            CreateMap<Media, QCoreMediaDto>()
                .ForMember(
                    dest => dest.UploadTimestampUTC,
                    opt => opt.MapFrom(src =>
                        src.UploadTimestampUTC
                            .ToDateTimeUtc()
                            .ToString("yyyy-MM-dd HH:mm:ss"))
                );
        }
    }
}
