namespace CustomerTicketGeneration.DTOs.UserDtos.cs
{
    public class UserListDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
    }
}
