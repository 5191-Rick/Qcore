using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.QueueReportByServiceServingTimeDto;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreReportMgr
    {
        public Task<List<Queue>> GetQueueReportAsync(DateTime startDate, DateTime endDate, string queueFilter);

        public Task<QueueReportByServiceWithWaitingTimeDto> GetQueueReportByServiceWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList);
        public Task<QueueReportByServiceWithServingTimeDto> GetQueueReportByServiceWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList);
    }
}
