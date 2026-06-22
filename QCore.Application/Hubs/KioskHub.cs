using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.SignalR;
namespace EMS.API.Hubs
{
    public class KioskHub : Hub<IKioskHub>
    {
        public async Task ServiceWaitingNumChanged(string serviceGuid, int numWaiting)
        {
            await Clients.Group(serviceGuid).ServiceWaitingNumChanged(serviceGuid, numWaiting);
        }

        public async Task AddToGroup(string serviceGuid)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, serviceGuid);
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

        public async Task KioskVideoUpdated()
        {
            await Clients.All.KioskMediaUpdated();
        }
    }
}
