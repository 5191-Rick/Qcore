using Microsoft.AspNetCore.Http;
using QCore.QM.Common;
using QCore.QM.Database;
using QCore.QM.DTO.Audit;
using QCore.QM.DTO.DataModel;

namespace QCore.QM.DAL.Interface
{
    public interface IQCoreAppointmentSettingMgr
    {
        Task<AppointmentSetting> RetrieveAppropriateSettingsAsync(Service? service);

        Task<AppointmentSetting> GetGlobalAppointmentSettingAsync();
        Task<AppointmentSetting> GetServiceAppointmentSettingAsync(Guid serviceGuid);
        Task<AppointmentSetting> EditGlobalAppointmentSettingAsync(EditGlobalAppointmentSettingDto input);
        Task<AppointmentSetting> EditServiceAppointmentSettingAsync(EditServiceAppointmentSettingDto input);
        Task<bool> DeleteServiceAppointmentSettingAsync(Guid serviceGuid);
    }
}
