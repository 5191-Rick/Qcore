using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreKioskMgr
    {
        public Task<List<Kiosk>> GetListAsync();
        public Task<Kiosk> GetAsync(int id);
        public Task<Kiosk> GetAsync(Guid guid);
        public Task<Kiosk> GetKioskViaCode(string code);
        public Task<Kiosk> GetEKioskViaCode(string code);
        public Task<Kiosk> CreateAsync(QCoreKioskCreateDto data);
        public Task<Kiosk> EditAsync(QCoreKioskEditDto data);
        public Task<bool> DeleteAsync(Guid guid);

        public Task<List<Service>> GetServiceListAsync(Guid guid);
        public Task<QCoreCurrentMediaDto> GetCurrentKioskMediaAsync(Guid kioskGuid);
        public Task AssignVideoAsync(Guid kioskGuid, Guid videoGuid);
        public Task AssignImagesAsync(Guid kioskGuid, List<Guid> imagesGuid);
        public Task<bool> ClearMediaAsync(Guid kioskGuid);
        
        Task<Queue?> CreateQueueAsync(Guid guid, Guid serviceGuid, string remarks);

        Task<Guid> GetSecretKeyByCodeAsync(string code);

        Task<QCoreQueuePositionDto> GetQueuePositionAsync(string queueNumber);
    }
}
