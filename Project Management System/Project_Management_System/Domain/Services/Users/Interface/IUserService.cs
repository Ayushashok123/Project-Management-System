using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Services.Users.DTO;

namespace Domain.Services.Users.Interface
{
    public interface IUserService
    {
       Task<bool> RegisterAsync(RegisterDto dto);
       Task<string?> LoginAsync(LoginDto dto);
        Task<List<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task<bool> UpdateRoleAsync(int userid, UpdateUserRoleDto dto);

    }
}
