// Controllers/TicketsController.cs
using CustomerTicketGeneration.DTOs;
using CustomerTicketGeneration.DTOs.TicketDtos.cs;
using CustomerTicketGeneration.Models;
using CustomerTicketGeneration.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CustomerTicketGeneration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // customers/agents/admins after login
    public class TicketsController : ControllerBase
    {
        private readonly ITicketRepository _ticketRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketsController(ITicketRepository ticketRepo, UserManager<ApplicationUser> userManager)
        {
            _ticketRepo = ticketRepo;
            _userManager = userManager;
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

                // Authorization logic:
                // - Admin can assign (AssignedToId) or change anything
                // - Agent can update status if assigned to them
                // - Customer can close ticket if createdBy matches
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var roles = User.Claims.Where(c => c.Type == System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToList();

                if (!string.IsNullOrEmpty(dto.AssignedToId) && roles.Contains("Admin"))
                {
                    ticket.AssignedToId = dto.AssignedToId;
                    ticket.Status = TicketStatus.Assigned;
                }

                if (!string.IsNullOrEmpty(dto.Status))
                {
                    // map string to enum if possible
                    if (Enum.TryParse<TicketStatus>(dto.Status, true, out var statusVal))
                    {
                        // agent can update if assigned
                        if (roles.Contains("Support"))
                        {
                            if (ticket.AssignedToId != userId) return Forbid();
                            ticket.Status = statusVal;
                        }
                        else if (roles.Contains("Customer"))
                        {
                            // customers only allowed to close after resolved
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
    }
}
