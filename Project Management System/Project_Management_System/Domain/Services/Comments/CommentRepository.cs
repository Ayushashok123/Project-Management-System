using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Domain.Services.Comments.Interface;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services.Comments
{
    public class CommentRepository:ICommentRepository
    {
        private readonly ProjectManagementDbContext _context;

        public CommentRepository(ProjectManagementDbContext context)
        {
            _context = context;
        }

        public async Task<List<Comment>> GetTaskByIdAsync(int Taskid)
        {
            return await _context.Comments.Include(c=>c.User).Where(c=>c.TaskId== Taskid).OrderBy(c=>c.CreatedDate).ToListAsync();
        }
        public async Task<Comment?> GetByIdAsync(int id)
        {
            return await _context.Comments.Include(c => c.User).FirstOrDefaultAsync(c=>c.CommentId== id);
        }
        public async Task AddAsync(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Comment comment)
        {
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
        }
    }
}
