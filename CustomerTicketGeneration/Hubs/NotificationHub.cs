using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace CustomerTicketGeneration.Hubs
{
    public class NotificationHub : Hub
    {
        // Clients will be identified by user id claim -> map in OnConnectedAsync
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"u_{userId}");
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(System.Exception exception)
        {
            var userId = Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"u_{userId}");
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}
