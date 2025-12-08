using CustomerTicketGeneration.Data;
using CustomerTicketGeneration.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerTicketGeneration.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext _db;

        public NotificationRepository(AppDbContext db)
        {
            _db = db;
        }

        // ===================== ADD =====================
        public async Task<Notification> AddAsync(Notification n)
        {
            try
            {
                await _db.Set<Notification>().AddAsync(n);
                await _db.SaveChangesAsync();
                return n;
            }
            catch (Exception ex)
            {
                // log the exception if needed
                throw new Exception("Failed to add notification", ex);
            }
        }

        // ===================== GET FOR USER =====================
        public async Task<IEnumerable<Notification>> GetForUserAsync(string userId)
        {
            try
            {
                return await _db.Set<Notification>()
                    .Where(x => x.UserId == userId)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to fetch notifications for user", ex);
            }
        }

        // ===================== MARK SEEN =====================
        public async Task MarkSeenAsync(int notificationId)
        {
            try
            {
                var n = await _db.Set<Notification>().FindAsync(notificationId);
                if (n == null) return;

                n.Seen = true;
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to mark notification as seen", ex);
            }
        }
    }
}
