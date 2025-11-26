// Controllers/CommentsController.cs
using CustomerTicketGeneration.DTOs;
using CustomerTicketGeneration.DTOs.CommentDtos.cs;
using CustomerTicketGeneration.Models;
using CustomerTicketGeneration.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerTicketGeneration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentRepository _commentRepo;

        public CommentsController(ICommentRepository commentRepo)
        {
            _commentRepo = commentRepo;
        }

        // POST api/comments
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCommentDto dto)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                var comment = new Comment
                {
                    TicketId = dto.TicketId,
                    Message = dto.Message,
                    UserId = userId,
                    CreatedDate = DateTime.UtcNow
                };

                var created = await _commentRepo.AddAsync(comment);
                return CreatedAtAction(nameof(GetByTicket), new { ticketId = created.TicketId }, created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // GET api/comments/{ticketId}
        [HttpGet("{ticketId}")]
        public async Task<IActionResult> GetByTicket(int ticketId)
        {
            try
            {
                var comments = await _commentRepo.GetByTicketIdAsync(ticketId);
                return Ok(comments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
