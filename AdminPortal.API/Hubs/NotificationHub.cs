using Microsoft.AspNetCore.SignalR;

namespace AdminPortal.API.Hubs
{
    public class NotificationHub : Hub
    {
        public async Task Broadcast(string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", message);
        }
    }
}
