using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.Mapper.Resolvers
{
    //Resolvers are used to allow dependency injected services to be used in mapping
    internal class QueueWaitingInFrontResolver : IValueResolver<Queue, QCoreQueueDto, int>
    {
        private readonly IQCoreQueueMgr _queueMgr;

        public QueueWaitingInFrontResolver(IQCoreQueueMgr queueMgr)
        {
            _queueMgr = queueMgr;
        }

        // Resolve logic: Fetch latest price using the injected service
        public int Resolve(Queue source, QCoreQueueDto destination, int destMember, ResolutionContext context)
        {
            return _queueMgr.GetQueuePositionAsync(source).Result; // Use the service
        }
    }
}
