// Repositories/ITicketRepository.cs
using CustomerTicketGeneration.DTOs;
using CustomerTicketGeneration.DTOs.TicketDtos.cs;
using CustomerTicketGeneration.Models;

namespace CustomerTicketGeneration.Repositories
{
    public interface ITicketRepository
    {
        Task<Ticket> CreateAsync(Ticket ticket);
        Task<IEnumerable<TicketListDto>> GetAllAsync();
        Task<Ticket?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(Ticket ticket);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<TicketListDto>> GetByUserAsync(string userId, string role);
        Task<IEnumerable<TicketListDto>> GetAllOrderedAsync();

    }
}
