using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Services.Tasks.Dto;

namespace Domain.Services.Tasks.Interface
{
    public interface ITaskService
    {
        Task<List<TaskDto>> GetAllAsync(int userId,string role);
        Task<List<TaskDto>> GetByProjectIdAsync(int projectId,int userId,string role);
        Task<TaskDto?> GetByIdAsync(int id,int userId,string role);
        Task<TaskDto?> CreateAsync(CreateTaskDto dto);
        Task<bool> UpdateAsync(int id, UpdateTaskDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateStatusAsync(int taskId,int userId, UpdatetaskStatusdto dto);
    }
}
