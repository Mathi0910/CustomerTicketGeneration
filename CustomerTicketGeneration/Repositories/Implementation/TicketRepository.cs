// Repositories/Impl/TicketRepository.cs
using CustomerTicketGeneration.Data;
using CustomerTicketGeneration.DTOs.TicketDtos.cs;
using CustomerTicketGeneration.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CustomerTicketGeneration.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly AppDbContext _db;

        public TicketRepository(AppDbContext db)
        {
            _db = db;
        }

        // ===================== CREATE =====================
        public async Task<Ticket> CreateAsync(Ticket ticket)
        {
            try
            {
                await _db.Tickets.AddAsync(ticket);
                await _db.SaveChangesAsync();
                return ticket;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create ticket", ex);
            }
        }

        // ===================== GET ALL =====================
        public async Task<IEnumerable<TicketListDto>> GetAllAsync()
        {
            try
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
            catch (Exception ex)
            {
                throw new Exception("Failed to fetch all tickets", ex);
            }
        }

        // ===================== GET BY ID =====================
        public async Task<Ticket?> GetByIdAsync(int id)
        {
            try
            {
                return await _db.Tickets
                    .Include(t => t.Comments)
                    .FirstOrDefaultAsync(t => t.TicketId == id);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to fetch ticket by ID", ex);
            }
        }

        // ===================== UPDATE =====================
        public async Task<bool> UpdateAsync(Ticket ticket)
        {
            try
            {
                _db.Tickets.Update(ticket);
                return (await _db.SaveChangesAsync()) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to update ticket", ex);
            }
        }

        // ===================== DELETE =====================
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var t = await _db.Tickets.FindAsync(id);
                if (t == null) return false;

                _db.Tickets.Remove(t);
                return (await _db.SaveChangesAsync()) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete ticket", ex);
            }
        }

        // ===================== GET FOR USER =====================
        public async Task<IEnumerable<TicketListDto>> GetByUserAsync(string userId, string role)
        {
            try
            {
                if (role == "Customer")
                {
                    return await _db.Tickets
                        .Where(t => t.CreatedById == userId)
                        .OrderByDescending(t => t.CreatedDate)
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
                else if (role == "Support")
                {
                    return await _db.Tickets
                        .OrderByDescending(t => t.Priority == TicketPriority.High)
                        .ThenBy(t => t.Status)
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
                else // Admin
                {
                    return await GetAllAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to fetch user-specific tickets", ex);
            }
        }

        // ===================== GET ALL ORDERED =====================
        public async Task<IEnumerable<TicketListDto>> GetAllOrderedAsync()
        {
            try
            {
                return await _db.Tickets
                    .OrderByDescending(t => t.Priority == TicketPriority.High)
                    .ThenByDescending(t => t.CreatedDate)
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
            catch (Exception ex)
            {
                throw new Exception("Failed to fetch ordered tickets", ex);
            }
        }
    }
}
