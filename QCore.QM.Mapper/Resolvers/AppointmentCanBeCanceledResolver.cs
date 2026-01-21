using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.Mapper.Resolvers
{
    //Resolvers are used to allow dependency injected services to be used in mapping
    internal class AppointmentCanBeCanceledResolver : IValueResolver<Appointment, AppointmentDto, bool>
    {
        private readonly IQCoreAppointmentMgr _apptMgr;

        public AppointmentCanBeCanceledResolver(IQCoreAppointmentMgr apptMgr)
        {
            _apptMgr = apptMgr;
        }

        // Resolve logic: Fetch latest price using the injected service
        public bool Resolve(Appointment source, AppointmentDto destination, bool destMember, ResolutionContext context)
        {
            return _apptMgr.CanBeCanceledAsync(source).Result; // Use the service
        }
    }
}
