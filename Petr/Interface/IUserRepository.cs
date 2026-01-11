using Petr.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petr.Data
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);
        Task<User?> GetByUsernameAsync(string username);
        Task<List<User>> GetAllAsync();
        Task CreateAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(Guid id);
        Task AssignRoleAsync(Guid userId, Guid roleId);
    }
}