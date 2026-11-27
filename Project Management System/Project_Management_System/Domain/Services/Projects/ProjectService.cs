using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Models;
using Domain.Services.Projects.DTO;
using Domain.Services.Projects.Interface;
using Domain.Services.Users.DTO;
using Domain.Services.Users.Interface;

namespace Domain.Services.Projects
{
    public class ProjectService : IprojectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public ProjectService(IProjectRepository projectRepository, IUserRepository userRepository, IMapper mapper)
        {
            _projectRepository = projectRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<List<ProjectDto>> GetAllAsync()
        {
            var project = await _projectRepository.GetAllAsync() ;
            return _mapper.Map<List<ProjectDto>>(project);
        }

        public async Task<ProjectDto?> GetByIdAsync(int id)
        {
            var project=await _projectRepository.GetByIdAsync(id);
            if (project == null)
            {
               return null;
            }

            return _mapper.Map<ProjectDto>(project);
        }

        public async Task<ProjectDto> CreateAsync(CreateProjectDto dto, int userid)
        {
            var project=_mapper.Map<Project>(dto);

            project.CreatedBy=userid;
            project.CreatedDate=DateTime.UtcNow;

            await _projectRepository.AddAsync(project);
            return _mapper.Map<ProjectDto>(project);
        }

        public async Task<bool> UpdateAsync(int id, UpdateProjectDto dto)
        {
            var project=await _projectRepository.GetByIdAsync(id);
            if(project==null)
            {
                return false;
            }

            _mapper.Map(dto, project);
            await _projectRepository.UpdateAsync(project);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var project=await _projectRepository.GetByIdAsync(id);
            if(project==null)
            {
                return false;
            }

            await _projectRepository.DeleteAsync(project);
            return true;
        }

        public async Task<bool> AddMemberAsync(int projectId, int userId)
        {
            var project =await _projectRepository.GetByIdAsync(projectId);
            if(project==null)
            {
                return false;
            }

            var user=await _userRepository.GetByIdAsync(userId);
            
            if(user==null)
            {
                return false;
            }

            var existingmember=await _projectRepository.MemberExistsAsync(projectId,userId);

            if(existingmember)
            {
                return false;
            }

            var member = new ProjectMember
            {
                ProjectId = projectId,
                UserId = userId
            };

            await _projectRepository.AddMemberAsync(member);
            return true;
            
        }

        public async Task<List<UserDto>> GetMembersAsync(int projectId)
        {
            var member = await _projectRepository.GetMembersAsync(projectId) ;

            var user=member.Where(m=>m.User !=null).Select(m=>m.User!).ToList();

            return _mapper.Map<List<UserDto>>(user);
        }


    }
}
