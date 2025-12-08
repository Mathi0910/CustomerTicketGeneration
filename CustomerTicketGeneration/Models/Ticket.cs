using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerTicketGeneration.Models
{
    public enum TicketPriority { Low, Medium, High }
    public enum TicketStatus { New, Assigned, InProgress, Resolved, Closed }

    public class Ticket
    {
        [Key]
        public int TicketId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
        public TicketStatus Status { get; set; } = TicketStatus.New;

        [Required]
        public string CreatedById { get; set; }
        [ForeignKey("CreatedById")]
        public ApplicationUser CreatedBy { get; set; }

        public string? AssignedToId { get; set; }
        [ForeignKey("AssignedToId")]
        public ApplicationUser? AssignedTo { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
       

        public ICollection<Comment> Comments { get; set; }
    }
}
