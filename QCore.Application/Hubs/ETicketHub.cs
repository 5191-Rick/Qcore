using EMS.API.Hubs.IHubs;
using Microsoft.AspNetCore.SignalR;
namespace EMS.API.Hubs
{
    public class ETicketHub : Hub<IETicketHub>
    {
        public async Task QueueStatusChanged(string queueGuid)
        {
            await Clients.Group(queueGuid).QueueStatusChanged(queueGuid);
        }

        public async Task AddToGroup(string serviceGuid,string queueGuid)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, queueGuid);
            await Groups.AddToGroupAsync(Context.ConnectionId, serviceGuid);

        }

        public async Task RemoveFromGroup(string serviceGuid, string queueGuid)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, queueGuid);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, serviceGuid);
        }
    }
}
