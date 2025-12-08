using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerTicketGeneration.Models
{
    public class TicketHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TicketId { get; set; }
        [ForeignKey("TicketId")]
        public Ticket Ticket { get; set; }

        public string ChangedById { get; set; }
        [ForeignKey("ChangedById")]
        public ApplicationUser ChangedBy { get; set; }

        public string FromStatus { get; set; }
        public string ToStatus { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
        public string Note { get; set; } // optional short note
    }
}
