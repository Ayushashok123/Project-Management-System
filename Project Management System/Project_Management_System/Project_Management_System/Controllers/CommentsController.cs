using System.Security.Claims;
using Domain.Services.Comments.Dto;
using Domain.Services.Comments.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Project_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet("task/{taskId}")]
        public async Task<IActionResult> GetByTask(int taskId)
        {
            var comments = await _commentService.GetByTaskIdAsync(taskId);
            return Ok(comments);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCommentsDto dto)
        {
            var userid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var comment=await _commentService.CreateAsync(dto, userid);
            if(comment==null)
                return NotFound(new {message="Task not found"});

            return Ok(comment);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var Userid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role=User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var result=await _commentService.DeleteAsync(id,Userid,role);
            if(!result)
                return Forbid();

            return Ok(new {message="Comment deleted successfully" });
        }
    }
}
