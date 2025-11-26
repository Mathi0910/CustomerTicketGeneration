// Repositories/Impl/CommentRepository.cs
using CustomerTicketGeneration.Data;
using CustomerTicketGeneration.DTOs;
using CustomerTicketGeneration.DTOs.CommentDtos.cs;
using CustomerTicketGeneration.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerTicketGeneration.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly AppDbContext _db;

        public CommentRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Comment> AddAsync(Comment comment)
        {
            _db.Comments.Add(comment);
            await _db.SaveChangesAsync();
            return comment;
        }

        public async Task<IEnumerable<CommentListDto>> GetByTicketIdAsync(int ticketId)
        {
            return await _db.Comments
                .Where(c => c.TicketId == ticketId)
                .Select(c => new CommentListDto
                {
                    CommentId = c.CommentId,
                    TicketId = c.TicketId,
                    UserId = c.UserId,
                    Message = c.Message,
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync();
        }
    }
}
