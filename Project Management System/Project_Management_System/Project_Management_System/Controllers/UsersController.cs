using Domain.Services.Users.DTO;
using Domain.Services.Users.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Project_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> GetAll()
        {
            var user=await _userService.GetAllAsync();
            return Ok(user);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPut("{id}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateRole(int id, UpdateUserRoleDto dto)
        {
            var result = await _userService.UpdateRoleAsync(id, dto);
            if (!result)
                return NotFound(new { mesaage = "User not found or Admin Role cannot be assigned or changed!!" });

            return Ok(new { message = "User role updated successfully" });

        }
        // TODO: Change User Role response from enum number (1, 2) to string ("Admin", "ProjectManager", etc.)
    }
}
