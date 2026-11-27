using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Services.Comments.Interface
{
    public interface ICommentRepository
    {
        Task<List<Comment>> GetTaskByIdAsync(int Taskid);
        Task<Comment?> GetByIdAsync(int id);
        Task AddAsync(Comment comment);
        Task DeleteAsync(Comment comment);
    }
}
