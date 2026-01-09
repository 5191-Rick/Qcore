using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreServiceMgr
    {
        public Task<List<Service>> GetListAsync();
        public Task<Service> GetAsync(int id);
        public Task<Service> GetAsync(Guid guid);
        public Task<Service> CreateAsync(QCoreServiceCreateDto data);
        public Task<Service> EditAsync(QCoreServiceEditDto data);
        public Task<bool> DeleteAsync(Guid guid);

        public Task<int> GetWaitingQueuesCountAsync(Service service);
        public Task<List<Service>> GetAppointmentServiceListAsync();


        public Task<string> GenerateNextQueueNumber(Service service);
        public Task<string> GenerateNextQueueNumberAndSaveAsync(Service service);
    }
}
