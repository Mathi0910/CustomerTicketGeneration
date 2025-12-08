using CustomerTicketGeneration.Models;
using CustomerTicketGeneration.Repositories;
using Microsoft.AspNetCore.SignalR;
using CustomerTicketGeneration.Hubs;

namespace CustomerTicketGeneration.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repo;
        private readonly IHubContext<NotificationHub> _hub;

        public NotificationService(INotificationRepository repo, IHubContext<NotificationHub> hub)
        {
            _repo = repo;
            _hub = hub;
        }

        public async Task NotifyUserAsync(string userId, string title, string message)
        {
            try
            {
                var n = new Notification
                {
                    UserId = userId,
                    Title = title,
                    Message = message
                };

                // Save to DB
                await _repo.AddAsync(n);

                // Push real-time notification via SignalR
                await _hub.Clients.Group($"u_{userId}")
                    .SendAsync("ReceiveNotification", new
                    {
                        notificationId = n.NotificationId,
                        title = n.Title,
                        message = n.Message,
                        createdAt = n.CreatedAt
                    });
            }
            catch (Exception ex)
            {
                // Throw exact error upwards
                throw new Exception("Failed to send notification to user", ex);
            }
        }
    }
}
