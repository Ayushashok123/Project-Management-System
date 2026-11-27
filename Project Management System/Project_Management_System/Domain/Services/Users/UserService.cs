using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Enums;
using Domain.Models;
using Domain.Services.Authentication;
using Domain.Services.Users.DTO;
using Domain.Services.Users.Interface;
using Microsoft.AspNetCore.Identity;

namespace Domain.Services.Users
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly JwtHelper _jwthelper;
      

        public UserService(IUserRepository userRepository,IMapper mapper, JwtHelper jwthelper)
        {
            _userRepository = userRepository;
            _jwthelper = jwthelper;
            _mapper = mapper;
           
        }

       public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var existinguser = await _userRepository.GetByEmailAsync(dto.Email);

            if (existinguser != null)
            {
                return false;
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Role = UserRole.TeamMember,
                CreatedDate = DateTime.Now
            };
            var passwordHasher = new PasswordHasher<User>();
            user.PasswordHash = passwordHasher.HashPassword(user, dto.Password);
            await _userRepository.AddAsync(user);
            return true;
        }


        public async Task<string?> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
            {
                return null;
            }

            var passwordHasher = new PasswordHasher<User>();
            var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

            if (result==PasswordVerificationResult.Failed)
            {
                               return null;
            }

            return _jwthelper.GenerateToken(user);

        }

        public async Task<List<UserDto>> GetAllAsync()
        {
            var user = await _userRepository.GetAllAsync();
            return _mapper.Map<List<UserDto>>(user);
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user=await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return null;
            }

            return _mapper.Map<UserDto>(user);
        }


        public async Task<bool> UpdateRoleAsync(int userid, UpdateUserRoleDto dto)
        {
            var user=await _userRepository.GetByIdAsync(userid);
            if (user == null)
                return false;
            

            if (dto.Role == UserRole.Admin)
                return false;

            if (user.Role == UserRole.Admin)
                return false;


            user.Role = dto.Role;
            await _userRepository.UpdateAsync(user);
            return true;    
        }



    }
}
