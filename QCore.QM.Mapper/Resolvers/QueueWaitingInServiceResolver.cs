using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.Mapper.Resolvers
{
    //Resolvers are used to allow dependency injected services to be used in mapping
    internal class QueueWaitingInServiceResolver : IValueResolver<Service, QCoreServiceCompactForKioskDto, int>
    {
        private readonly IQCoreServiceMgr _serviceMgr;

        public QueueWaitingInServiceResolver(IQCoreServiceMgr serviceMgr)
        {
            _serviceMgr = serviceMgr;
        }

        // Resolve logic: Fetch latest price using the injected service
        public int Resolve(Service source, QCoreServiceCompactForKioskDto destination, int destMember, ResolutionContext context)
        {
            return _serviceMgr.GetWaitingQueuesCountAsync(source).Result; // Use the service
        }
    }
}
