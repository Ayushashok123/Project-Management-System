using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Services.Projects.Interface
{
    public interface IProjectRepository
    {
        Task<List<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(int id);
        Task AddAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(Project project);
        Task AddMemberAsync(ProjectMember member);
        Task<bool> MemberExistsAsync(int projectId, int userId);
        Task <List<ProjectMember>> GetMembersAsync(int projectId);
    }
}
