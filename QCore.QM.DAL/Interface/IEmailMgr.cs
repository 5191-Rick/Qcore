using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.ServicePoint;

namespace QCore.QM.DAL.Interface
{
    public interface IEmailMgr
    {
        Task SendEmailAsync(SendEmailDto request);
    }
}
