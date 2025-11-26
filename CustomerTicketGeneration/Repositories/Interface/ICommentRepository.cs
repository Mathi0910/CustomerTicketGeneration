// Repositories/ICommentRepository.cs
using CustomerTicketGeneration.DTOs;
using CustomerTicketGeneration.DTOs.CommentDtos.cs;
using CustomerTicketGeneration.Models;

namespace CustomerTicketGeneration.Repositories
{
    public interface ICommentRepository
    {
        Task<Comment> AddAsync(Comment comment);
        Task<IEnumerable<CommentListDto>> GetByTicketIdAsync(int ticketId);
    }
}
