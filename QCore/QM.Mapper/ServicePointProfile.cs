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
    public class ServicePointProfile : Profile
    {
        public ServicePointProfile()
        {
            CreateMap<QCore.QM.Database.QCoreServicePoint, QCoreServicePointDto>()
                .ForMember(dest => dest.MappedServices, opt => opt.MapFrom(src => src.Services));
        }
    }
}
