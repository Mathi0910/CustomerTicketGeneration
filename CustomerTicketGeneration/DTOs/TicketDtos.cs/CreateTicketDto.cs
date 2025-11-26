namespace CustomerTicketGeneration.DTOs.TicketDtos.cs
{
    public class CreateTicketDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; } // "Low","Medium","High"
    }
}
