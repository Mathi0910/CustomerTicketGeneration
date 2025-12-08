using CustomerTicketGeneration.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CustomerTicketGeneration.Repositories
{
    public interface INotificationRepository
    {
        Task<Notification> AddAsync(Notification n);
        Task<IEnumerable<Notification>> GetForUserAsync(string userId);
        Task MarkSeenAsync(int notificationId);
    }
}
