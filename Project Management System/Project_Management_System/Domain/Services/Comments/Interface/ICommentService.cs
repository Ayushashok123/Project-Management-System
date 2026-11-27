using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Services.Comments.Dto;

namespace Domain.Services.Comments.Interface
{
    public interface ICommentService
    {
        Task<List<CommentDto>> GetByTaskIdAsync(int taskId);
        Task<CommentDto?> CreateAsync(CreateCommentsDto dto, int UserId);
        Task<bool> DeleteAsync(int id,int UserId,string Role);
    }
}
