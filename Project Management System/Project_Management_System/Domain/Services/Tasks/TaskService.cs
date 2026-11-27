using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Models;
using Domain.Services.Projects.Interface;
using Domain.Services.Tasks.Dto;
using Domain.Services.Tasks.Interface;
using Domain.Services.Users.Interface;

namespace Domain.Services.Tasks
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly IUserRepository _userRepository;
        private IMapper _mapper;

        public TaskService(ITaskRepository taskRepository,IProjectRepository projectRepository,IUserRepository userRepository,IMapper mapper)
        {
            _taskRepository = taskRepository;
            _projectRepository = projectRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<List<TaskDto>> GetAllAsync(int userId,string role)
        {
            var task = await _taskRepository.GetAllAsync();
            var visibletasks=task.Where(t=>canviewtask(t,userId,role)).ToList();

            return _mapper.Map<List<TaskDto>>(visibletasks);

        }
        public async Task<List<TaskDto>> GetByProjectIdAsync(int projectId, int userId, string role)
        {
            var task=await _taskRepository.GetByProjectIdAsync(projectId);
            var visibletask=task.Where(t=>canviewtask(t,userId,role)).ToList();
            
            return _mapper.Map<List<TaskDto>>(visibletask);
        }
        public async Task<TaskDto?> GetByIdAsync(int id, int userId, string role)
        {
            var task=await _taskRepository.GetByIdAsync(id);
            if(task == null || !canviewtask(task,userId,role))
            {
                return null;
            }

            return _mapper.Map<TaskDto>(task);
        }
        public async Task<TaskDto?> CreateAsync(CreateTaskDto dto)
        {
            var project=await _projectRepository.GetByIdAsync(dto.ProjectId);
            if(project == null)
                return null;
           

            var user=await _userRepository.GetByIdAsync(dto.AssignedTo);
            if(user == null)
                return null;

            var isMember=await _projectRepository.MemberExistsAsync(dto.ProjectId,dto.AssignedTo);

            if(!isMember)
                return null;

            var task = _mapper.Map<TaskItem>(dto);
            task.CreatedDate = DateTime.Now;
            await _taskRepository.AddAsync(task);
            return _mapper.Map<TaskDto>(task);

        }
        public async Task<bool> UpdateAsync(int id, UpdateTaskDto dto)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
                return false;

            var user = await _userRepository.GetByIdAsync(dto.AssignedTo);
            if(user == null)
                return false;

            var IsMember = await _projectRepository.MemberExistsAsync(task.ProjectId, dto.AssignedTo);
            if(!IsMember)
                return false;

            _mapper.Map(dto, task);
            await _taskRepository.UpdateAsync(task);
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if(task == null)
                return false;

            await _taskRepository.DeleteAsync(task);
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int taskId, int userId, UpdatetaskStatusdto dto)
        {
            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
                return false;

            if (task.AssignedTo != userId)
                return false;
            

            task.Status = dto.Status;

            await _taskRepository.UpdateAsync(task);

            return true;
        }

        private bool canviewtask(TaskItem task,int userid,string role)
        {
            if (role == "Admin") {
                return true;
            }

            if (role == "TeamMember") {
                return task.AssignedTo == userid;
            }

            if (role == "ProjectManager")
            {
                return task.Project !=null && task.Project.CreatedBy == userid;
            }

            return false;

        }
    }
}
