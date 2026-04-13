using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.ServicePoint;

namespace QCore.QM.DAL.Interface
{
    public interface IOtpMgr
    {
        Task<OTP> CreateOtpAsync(string contact, OtpPurposeEnum purpose);
        Task<bool> VerifyOtpAsync(Guid guid, string otpToVerify);
        Task<OTP> ResendOtpAsync(Guid guid, OtpPurposeEnum purpose);
        Task<OTP?> GetOtpAsync(Guid guid);

        int GetOtpMaxTries();
    }
}
