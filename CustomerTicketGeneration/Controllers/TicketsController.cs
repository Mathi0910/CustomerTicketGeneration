// Controllers/TicketsController.cs
using CustomerTicketGeneration.Data;
using CustomerTicketGeneration.DTOs;
using CustomerTicketGeneration.DTOs.TicketDtos.cs;
using CustomerTicketGeneration.Models;
using CustomerTicketGeneration.Repositories;
using CustomerTicketGeneration.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CustomerTicketGeneration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // customers/agents/admins after login
    public class TicketsController : ControllerBase
    {
        private readonly ITicketRepository _ticketRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notificationService;
        private readonly AppDbContext _db; // for TicketHistory simple writes

        public TicketsController(
            ITicketRepository ticketRepo,
            UserManager<ApplicationUser> userManager,
            INotificationService notificationService,
            AppDbContext db)
        {
            _ticketRepo = ticketRepo;
            _userManager = userManager;
            _notificationService = notificationService;
            _db = db;
        }

        // POST api/tickets
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTicketDto dto)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                var ticket = new Ticket
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    Priority = Enum.TryParse<TicketPriority>(dto.Priority, true, out var p) ? p : TicketPriority.Medium,
                    Status = TicketStatus.New,
                    CreatedById = userId,
                    CreatedDate = DateTime.UtcNow
                };

                var created = await _ticketRepo.CreateAsync(ticket);

                // create initial history entry (New)
                try
                {
                    var history = new TicketHistory
                    {
                        TicketId = created.TicketId,
                        ChangedById = userId,
                        FromStatus = null,
                        ToStatus = created.Status.ToString(),
                        ChangedAt = DateTime.UtcNow,
                        Note = "Ticket created"
                    };
                    _db.TicketHistories.Add(history);
                    await _db.SaveChangesAsync();
                }
                catch
                {
                    // history write failure should not block creation — log if you have logger
                }

                return CreatedAtAction(nameof(GetById), new { id = created.TicketId }, created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // GET api/tickets
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var tickets = await _ticketRepo.GetAllAsync();
                return Ok(tickets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // GET api/tickets/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var t = await _ticketRepo.GetByIdAsync(id);
                if (t == null) return NotFound();
                return Ok(t);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // PUT api/tickets/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTicketDto dto)
        {
            try
            {
                var ticket = await _ticketRepo.GetByIdAsync(id);
                if (ticket == null) return NotFound();

                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var roles = User.Claims.Where(c => c.Type == System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToList();

                var oldStatus = ticket.Status;

                // Admin assign
                if (!string.IsNullOrEmpty(dto.AssignedToId) && roles.Contains("Admin"))
                {
                    ticket.AssignedToId = dto.AssignedToId;
                    ticket.Status = TicketStatus.Assigned;
                }

                if (!string.IsNullOrEmpty(dto.Status))
                {
                    if (Enum.TryParse<TicketStatus>(dto.Status, true, out var statusVal))
                    {
                        if (roles.Contains("Support"))
                        {
                            if (ticket.AssignedToId != userId) return Forbid();
                            ticket.Status = statusVal;
                        }
                        else if (roles.Contains("Customer"))
                        {
                            if (statusVal == TicketStatus.Closed && ticket.CreatedById == userId && ticket.Status == TicketStatus.Resolved)
                                ticket.Status = TicketStatus.Closed;
                            else
                                return Forbid();
                        }
                        else if (roles.Contains("Admin"))
                        {
                            ticket.Status = statusVal;
                        }
                    }
                }

                var updated = await _ticketRepo.UpdateAsync(ticket);
                if (!updated) return StatusCode(500, new { message = "Update failed" });

                // If status changed, write TicketHistory and notify the ticket owner
                if (oldStatus != ticket.Status)
                {
                    try
                    {
                        var history = new TicketHistory
                        {
                            TicketId = ticket.TicketId,
                            ChangedById = userId,
                            FromStatus = oldStatus.ToString(),
                            ToStatus = ticket.Status.ToString(),
                            ChangedAt = DateTime.UtcNow,
                            Note = "Status changed"
                        };
                        _db.TicketHistories.Add(history);
                        await _db.SaveChangesAsync();
                    }
                    catch
                    {
                        // non-fatal: log if possible
                    }

                    try
                    {
                        // notify the ticket creator
                        await _notificationService.NotifyUserAsync(ticket.CreatedById,
                            "Ticket status updated",
                            $"Your ticket #{ticket.TicketId} status changed to {ticket.Status}");
                    }
                    catch
                    {
                        // non-fatal: notification failure should not break the update
                    }
                }

                return Ok(new { message = "Ticket updated" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // DELETE api/tickets/{id}  (Admin only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _ticketRepo.DeleteAsync(id);
                if (!deleted) return NotFound(new { message = "Ticket not found or delete failed" });
                return Ok(new { message = "Ticket deleted" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // ========== NEW ENDPOINT: GET /api/tickets/mine ==========
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "Customer";
                var list = await _ticketRepo.GetByUserAsync(userId, role);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // ========== NEW ENDPOINT: GET /api/tickets/ordered ==========
        [HttpGet("ordered")]
        [Authorize(Roles = "Admin,Support")]
        public async Task<IActionResult> GetOrdered()
        {
            try
            {
                var list = await _ticketRepo.GetAllOrderedAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
