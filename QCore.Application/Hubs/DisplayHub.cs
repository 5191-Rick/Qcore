using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.SignalR;
namespace EMS.API.Hubs
{
    public class DisplayHub : Hub<IDisplayHub>
    {
        public async Task QueueCreated(string queueNumber)
        {
            await Clients.All.QueueCreated(queueNumber);
        }

        public async Task QueueStatusChanged(string queueNumber)
        {
            await Clients.All.QueueStatusChanged(queueNumber);
        }

        public async Task QueuesArchived()
        {
            await Clients.All.QueuesArchived();
        }


        public override Task OnConnectedAsync()
        {
            //LogDebug($"({Context.ConnectionId}) connected to notification hub.");
            return base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            //LogDebug($"({Context.ConnectionId}) disconnected to notification hub.");
            await base.OnDisconnectedAsync(exception);
        }

        public async Task VideosUpdated(List<string> videoUrls)
        {
            await Clients.All.VideosUpdated(videoUrls);
        }
        public async Task QueueRecalled(string queueNumber)
        {
            await Clients.All.QueueRecalled(queueNumber);
        }
    }
}
