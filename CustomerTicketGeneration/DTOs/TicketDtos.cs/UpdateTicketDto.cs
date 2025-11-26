namespace CustomerTicketGeneration.DTOs.TicketDtos.cs
{
    public class UpdateTicketDto
    {
        public string? Status { get; set; }       // e.g. "InProgress", "Resolved", "Closed"
        public string? AssignedToId { get; set; } // Admin assigns agent id
    }
}
