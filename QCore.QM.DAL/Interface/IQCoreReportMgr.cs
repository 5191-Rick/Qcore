using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.QueueReportByServiceServingTimeDto;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreReportMgr
    {
        public Task<QueueAuditReportDto> GetQueueAuditReportAsync(DateTime startDate, DateTime endDate);
        public Task<AppointmentReportDto> GetAppointmentReportAsync(DateTime startDate, DateTime endDate, List<Guid> servicePointGuidsList, string contactFilter);
        public Task<QueueReportByServiceDto> GetQueueReportByServiceWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList);
        public Task<QueueReportByServiceDto> GetQueueReportByServiceWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList);
        public Task<QueueReportByServicePointDto> GetQueueReportByServicePointWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> servicePointGuidsList);
        public Task<QueueReportByServicePointDto> GetQueueReportByServicePointWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> servicePointGuidsList);
        public Task<QueueReportByUserDto> GetQueueReportByUserWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> userGuidsList);
        public Task<QueueReportByUserDto> GetQueueReportByUserWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> userGuidsList);
        public Task<QueueReportByDateDto> GetQueueReportByDateWithWaitingTimeAsync(DateTime startDate, DateTime endDate);
        public Task<QueueReportByDateDto> GetQueueReportByDateWithServingTimeAsync(DateTime startDate, DateTime endDate);

        public Task<MemoryStream> GetExcelAuditReportAsync(DateTime startDate, DateTime endDate);
        public Task<MemoryStream> GetExcelAppointmentReportAsync(DateTime startDate, DateTime endDate, List<Guid> servicePointGuidsList, string contactFilter );
        public Task<MemoryStream> GetExcelByServiceWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList);
        public Task<MemoryStream> GetExcelByServiceWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> serviceGuidsList);
        public Task<MemoryStream> GetExcelByServicePointWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> servicePointGuidsList);
        public Task<MemoryStream> GetExcelByServicePointWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> servicePointGuidsList);
        public Task<MemoryStream> GetExcelByUserWithWaitingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> userGuidsList);
        public Task<MemoryStream> GetExcelByUserWithServingTimeAsync(DateTime startDate, DateTime endDate, List<Guid> userGuidsList);
        public Task<MemoryStream> GetExcelByDateWithWaitingTimeAsync(DateTime startDate, DateTime endDate);
        public Task<MemoryStream> GetExcelByDateWithServingTimeAsync(DateTime startDate, DateTime endDate);
    }
}
