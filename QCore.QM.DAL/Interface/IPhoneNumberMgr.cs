using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.ServicePoint;

namespace QCore.QM.DAL.Interface
{
    public interface IPhoneNumberMgr
    {
        bool IsSingaporeMobileNumber(string mobileNumber);

        bool IsValidSgPhoneNumber(string phoneNumber);
        string GetE164InternationalPhoneNumberFromSG(string phoneNumber);
    }
}
