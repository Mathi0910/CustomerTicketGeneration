// Repositories/Impl/TicketRepository.cs
using CustomerTicketGeneration.Data;
using CustomerTicketGeneration.DTOs;
using CustomerTicketGeneration.DTOs.TicketDtos.cs;
using CustomerTicketGeneration.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerTicketGeneration.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly AppDbContext _db;

        public TicketRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Ticket> CreateAsync(Ticket ticket)
        {
            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();
            return ticket;
        }

        public async Task<IEnumerable<TicketListDto>> GetAllAsync()
        {
            return await _db.Tickets
                .Select(t => new TicketListDto
                {
                    TicketId = t.TicketId,
                    Title = t.Title,
                    Priority = t.Priority.ToString(),
                    Status = t.Status.ToString(),
                    CreatedBy = t.CreatedById,
                    AssignedTo = t.AssignedToId,
                    CreatedDate = t.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<Ticket?> GetByIdAsync(int id)
        {
            return await _db.Tickets
                .Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.TicketId == id);
        }

        public async Task<bool> UpdateAsync(Ticket ticket)
        {
            _db.Tickets.Update(ticket);
            return (await _db.SaveChangesAsync()) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var t = await _db.Tickets.FindAsync(id);
            if (t == null) return false;
            _db.Tickets.Remove(t);
            return (await _db.SaveChangesAsync()) > 0;
        }
    }
}
