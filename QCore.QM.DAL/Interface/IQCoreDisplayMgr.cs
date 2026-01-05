using Microsoft.AspNetCore.Http;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreDisplayMgr
    {
        public Task<List<Display>> GetListAsync();
        public Task<Display> GetAsync(int id);
        public Task<Display> GetAsync(Guid guid);
        public Task<Display> GetDisplayViaCode(string code);
        public Task<Display> CreateAsync(QCoreDisplayCreateDto data);
        public Task<Display> EditAsync(QCoreDisplayEditDto data);
        public Task<bool> DeleteAsync(Guid guid);
        public Task<List<Queue>> GetQueuesAsync(Guid displayGuid);
        public Task<List<Queue>> GetMissedQueuesAsync(Guid displayGuid);

        public Task<QCoreDisplayVideoUploadResultDto> UploadVideoAsync(QCoreDisplayVideoUploadDto data);
        public Task<QCoreDisplayVideoDeleteResultDto> DeleteVideoAsync(QCoreDisplayVideoDeleteDto data);
        public Task<QCoreDisplayCurrentVideoDto> GetCurrentVideoAsync();
        public Task<QCoreDisplayVideoListResultDto> ListVideosAsync();

    }
}
