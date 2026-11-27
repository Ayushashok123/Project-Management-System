using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Domain.Services.Projects.Interface;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services.Projects
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ProjectManagementDbContext _context;

        public ProjectRepository(ProjectManagementDbContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> GetAllAsync()
        {
            return await _context.Projects.ToListAsync();

        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _context.Projects.FirstOrDefaultAsync(p => p.ProjectId == id);
        }

        public async Task AddAsync(Project project)
        {
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Project project)
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Project project)
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }

        public async Task AddMemberAsync(ProjectMember member)
        {
            await _context.ProjectMembers.AddAsync(member);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> MemberExistsAsync(int projectId, int userId)
        {
            return await _context.ProjectMembers.AnyAsync(pm=>pm.ProjectId==projectId && pm.UserId==userId);
        }

        public async Task<List<ProjectMember>> GetMembersAsync(int projectId)
        {
            return await _context.ProjectMembers.Where(pm => pm.ProjectId == projectId).Include(pm => pm.User).ToListAsync();
        }




    }
}
