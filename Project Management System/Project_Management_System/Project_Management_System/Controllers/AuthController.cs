using Domain.Services.Users.DTO;
using Domain.Services.Users.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Project_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userservice;

        public AuthController(IUserService userservice)
        {
            _userservice = userservice;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result=await _userservice.RegisterAsync(dto);
            if(!result)
            {
                return BadRequest("Email already exist");
            }
             return Ok(" Registered successfully");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token =await _userservice.LoginAsync(dto);

            if (token == null)
            {
                return Unauthorized("Invalid email or password");
            }

            return Ok(new{message="Login Successful", token = token});
        }
    }
}
