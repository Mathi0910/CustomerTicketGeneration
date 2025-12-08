using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CustomerTicketGeneration.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CustomerTicketGeneration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly ITicketRepository _ticketRepo;

        public ReportsController(ITicketRepository ticketRepo)
        {
            _ticketRepo = ticketRepo;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> Summary()
        {
            try
            {
                var all = (await _ticketRepo.GetAllAsync()).ToList();

                var total = all.Count;
                var open = all.Count(t => t.Status != "Closed");
                var inProgress = all.Count(t => t.Status == "InProgress" || t.Status == "Assigned");
                var closed = all.Count(t => t.Status == "Closed");

                var byPriority = all
                    .GroupBy(t => t.Priority)
                    .Select(g => new { priority = g.Key, count = g.Count() });

                return Ok(new
                {
                    total,
                    open,
                    inProgress,
                    closed,
                    byPriority
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
