using QCore.QM.DTO;

namespace EMS.API.Hubs.IHubs
{
    public interface IDisplayHub
    {
        Task QueueCreated(string queueNumber);
        Task QueueStatusChanged(string queueNumber);
        Task QueueEnded(string queueNumber);
        Task QueueMissed(string queueNumber);
        Task QueueTransferred(string queueNumber);
        Task QueueStored(string queueNumber);
        Task QueueReactivated(string queueNumber);
        Task VideosUpdated(List<string> videoUrls);
        Task QueueRecalled(string queueNumber);

        Task QueuesArchived();

        Task MediaUpdated(List<string> mediaUrls);
        Task DisplayMediaUpdated();
    }
}   