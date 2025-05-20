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
    public class ServiceProfile : Profile
    {
        public ServiceProfile()
        {
            CreateMap<QCore.QM.Database.QCoreService, QCoreServiceDto>();

            CreateMap<QCore.QM.Database.QCoreService, QCoreServiceCompactDto>();
        }
    }
}
