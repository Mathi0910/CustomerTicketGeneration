using System;
using System.ComponentModel.DataAnnotations;

namespace CustomerTicketGeneration.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }
        public string UserId { get; set; } // target user
        public string Title { get; set; }
        public string Message { get; set; }
        public bool Seen { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
