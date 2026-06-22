using QCore.QM.DTO;

namespace EMS.API.Hubs.IHubs
{
    public interface IKioskHub
    {
        Task ServiceWaitingNumChanged(string serviceGuid, int numWaiting);

        Task KioskMediaUpdated();
    }
}   