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
    public class KioskProfile : Profile
    {
        public KioskProfile()
        {
            CreateMap<QCore.QM.Database.QCoreKiosk, QCoreKioskDto>()
                .ForMember(dest => dest.MappedServices, opt => opt.MapFrom(src => src.Services));
        }
    }
}
