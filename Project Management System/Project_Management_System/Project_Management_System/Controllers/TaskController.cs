using System.Security.Claims;
using Domain.Services.Tasks;
using Domain.Services.Tasks.Dto;
using Domain.Services.Tasks.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Project_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskservice;

        public TaskController(ITaskService taskservice)
        {
            _taskservice = taskservice;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role=User.FindFirstValue(ClaimTypes.Role)!;

            var task = await _taskservice.GetAllAsync(userid,role);
            return Ok(task);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role=User.FindFirstValue(ClaimTypes.Role)!;
            var task = await _taskservice.GetByIdAsync(id,userid,role);
            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpGet("project/{projectId}")]
        public async Task<IActionResult> GetByProject(int projectId)
        {
            var userid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role=User.FindFirstValue(ClaimTypes.Role)!;
            var task = await _taskservice.GetByProjectIdAsync(projectId, userid, role);
            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> Create(CreateTaskDto dto)
        {
            var task = await _taskservice.CreateAsync(dto);
            if (task == null)
                return BadRequest(new { message = "project ,user invalid" });

            return Ok(task);
        }

        [HttpPut("{id}")]
        [Authorize(Roles ="Admin,ProjectManager")]
        public async Task<IActionResult> Update(int id,UpdateTaskDto dto)
        {
            var task = await _taskservice.UpdateAsync(id, dto);
            if (!task)
                return BadRequest(new { message = "Task not found or assigned user is not project member" });

            return Ok(new { message = "Task Updated successfully" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles ="Admin,ProjectManager")]
        public async Task<IActionResult> Delete(int id)
        {
            var task=await _taskservice.DeleteAsync(id);

            if(!task)
                return NotFound();

            return Ok(new {message="Task Deleted Successfully"});

        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "TeamMember")]
        public async Task<IActionResult> UpdateStatus(int id,UpdatetaskStatusdto dto)
        {
            var userId =int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result =
                await _taskservice.UpdateStatusAsync(id,userId,dto);

            if(!result)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "Task not found or this task is not assigned to you."
                    });
            }


            return Ok(
                new
                {
                    message =
                        "Task status updated successfully."
                });
        }
    }
}
