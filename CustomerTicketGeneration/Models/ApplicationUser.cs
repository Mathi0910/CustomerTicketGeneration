using Microsoft.AspNetCore.Identity;

namespace CustomerTicketGeneration.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Ticket> CreatedTickets { get; set; }
        public ICollection<Ticket> AssignedTickets { get; set; }
        public ICollection<Comment> Comments { get; set; }
        

    }
}
