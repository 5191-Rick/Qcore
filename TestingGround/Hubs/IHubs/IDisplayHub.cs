namespace EMS.API.Hubs.IHubs
{
    public interface IDisplayHub
    {
        Task QueueCreated(string queueNumber);
        Task QueueStatusChanged();
    }
}