using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;



namespace Domain.Services.Users.Interface
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);   
        Task<User?> GetByIdAsync(int id);
        Task<List<User>> GetAllAsync();
        Task AddAsync(User user);
        Task UpdateAsync(User user);
    }
}
