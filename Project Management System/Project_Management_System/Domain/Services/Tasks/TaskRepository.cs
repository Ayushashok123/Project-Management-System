using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Domain.Services.Tasks.Interface;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services.Tasks
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ProjectManagementDbContext _context;

        public TaskRepository(ProjectManagementDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskItem>> GetAllAsync()
        {
            return await _context.Tasks.Include(t=>t.AssignedUser).Include(t=>t.Project).ToListAsync();

        }

        public async Task<List<TaskItem>> GetByProjectIdAsync(int projectId)
        {
            return await _context.Tasks.Include(t=>t.AssignedUser).Include(t=>t.Project).Where(t=>t.ProjectId==projectId).ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.Tasks.Include(t=>t.AssignedUser).Include(t=>t.Project).FirstOrDefaultAsync(t=>t.TaskId==id);
        }

        public async Task AddAsync(TaskItem task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(TaskItem task)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }


    }
}
