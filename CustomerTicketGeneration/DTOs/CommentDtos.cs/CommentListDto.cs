namespace CustomerTicketGeneration.DTOs.CommentDtos.cs
{
    public class CommentListDto
    {
        public int CommentId { get; set; }
        public int TicketId { get; set; }
        public string UserId { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
