using System.Threading.Tasks;
using CustomerTicketGeneration.Models;

namespace CustomerTicketGeneration.Services
{
    public interface INotificationService
    {
        Task NotifyUserAsync(string userId, string title, string message);
    }
}
