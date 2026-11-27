using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Services.Projects.DTO;
using Domain.Services.Users.DTO;

namespace Domain.Services.Projects.Interface
{
    public interface IprojectService
    {
        Task<List<ProjectDto>> GetAllAsync();
        Task<ProjectDto?> GetByIdAsync(int id);
        Task<ProjectDto> CreateAsync(CreateProjectDto dto,int userid);
        Task<bool> UpdateAsync(int id,UpdateProjectDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> AddMemberAsync(int projectId,int userId);
        Task<List<UserDto>> GetMembersAsync(int projectId);
    }
}
