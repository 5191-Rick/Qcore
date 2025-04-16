using AutoMapper;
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
        public QueueProfile()
        {
            CreateMap<QCore.QM.Database.Queue, QueueDto>()// read from db to queueDTO
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name));//src is reffering to your Queue model 
            //CreateMap<QCore.QM.Database.Queue, QueueDto>()// read from db to queueDTO
            //    .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name));

        }
    }
}
