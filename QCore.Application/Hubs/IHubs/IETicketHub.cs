using QCore.QM.DTO;

namespace EMS.API.Hubs.IHubs
{
    public interface IETicketHub
    {
        Task QueueStatusChanged(string queueGuid);
    }
}   