using System.Security.Claims;
using Domain.Services.Projects.DTO;
using Domain.Services.Projects.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Project_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class projectController : ControllerBase
    {
        private readonly IprojectService _projectService;

        public projectController(IprojectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects=await _projectService.GetAllAsync();
            return Ok(projects);    
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }
            return Ok(project);
        }

        [HttpPost]
        [Authorize(Roles ="Admin,ProjectManager")]
        public async Task<IActionResult> Create(CreateProjectDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var project = await _projectService.CreateAsync(dto, userId);
            return Ok(project);
        }

        [HttpPut("{id}")]
        [Authorize(Roles ="Admin,ProjectManager")]
        public async Task<IActionResult> Update(int id,UpdateProjectDto dto)
        {

            var result=await _projectService.UpdateAsync(id,dto);
            if(!result)
            {
                return NotFound();
            }

            return Ok(
                new { message="Project updated successfully"}
            );
        }

        [HttpDelete("{id}")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result=await _projectService.DeleteAsync(id);
            if(!result)
            {
                return NotFound();
            }
             
            return Ok(new { message="Project deleted successfully" });
        }

        [HttpPost("{projectId}/members/{userId}")]
        [Authorize(Roles ="Admin,ProjectManager")]
        public async Task<IActionResult> AddMember(int projectId,int userId)
        {
            var result=await _projectService.AddMemberAsync(projectId,userId);
            if(!result)
            {
                return NotFound();
            }
            return Ok(new { message="Member added successfully" });
        }

        [HttpGet("{projectId}/members")]
        public async Task<IActionResult> GetMembers(int projectId)
        {
            var result=await _projectService.GetMembersAsync(projectId);
            return Ok(result);
        }
    }
}
