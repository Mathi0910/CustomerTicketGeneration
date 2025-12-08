using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using CustomerTicketGeneration.Repositories;

namespace CustomerTicketGeneration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationRepository _repo;

        public NotificationsController(INotificationRepository repo)
        {
            _repo = repo;
        }

        // ===================== GET USER NOTIFICATIONS =====================
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var list = await _repo.GetForUserAsync(userId);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // ===================== MARK SEEN =====================
        [HttpPut("{id}/seen")]
        public async Task<IActionResult> MarkSeen(int id)
        {
            try
            {
                await _repo.MarkSeenAsync(id);
                return Ok(new { message = "Notification marked as seen" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
