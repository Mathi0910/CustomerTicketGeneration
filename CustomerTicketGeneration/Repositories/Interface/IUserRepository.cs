// Repositories/IUserRepository.cs
using CustomerTicketGeneration.DTOs;
using CustomerTicketGeneration.DTOs.UserDtos.cs;
using CustomerTicketGeneration.Models;

namespace CustomerTicketGeneration.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserListDto>> GetAllAsync();
        Task<bool> UpdateStatusAsync(string userId, bool isActive);
        Task<ApplicationUser?> GetByIdAsync(string userId);
    }
}
