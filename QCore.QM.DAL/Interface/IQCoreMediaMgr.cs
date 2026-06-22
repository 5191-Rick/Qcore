using Microsoft.AspNetCore.Http;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreMediaMgr
    {
        Task<QCoreMediaUploadResultDto> UploadMediaAsync(QCoreMediaUploadDto data);
        Task<QCoreMediaDeleteResultDto> DeleteMediaAsync(QCoreMediaDeleteDto data);
        Task<QCoreDisplayMediaListResultDto> ListVideosAsync();
        Task<QCoreDisplayMediaListResultDto> ListImagesAsync();
        Task<Media> GetMediaAsync(Guid guid);
    }
}