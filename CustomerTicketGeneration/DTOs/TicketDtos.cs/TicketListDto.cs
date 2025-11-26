namespace CustomerTicketGeneration.DTOs.TicketDtos.cs
{
    public class TicketListDto
    {
        public int TicketId { get; set; }
        public string Title { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public string CreatedBy { get; set; }
        public string AssignedTo { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
