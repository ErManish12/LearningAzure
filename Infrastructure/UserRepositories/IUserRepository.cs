using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.UserRepositories
{
    public interface IUserRepository
    {
        Task<UserProfile> GetUserByUsernameAsync(string username);
        Task<UserProfile> GetUserByIdAsync(int id);
        Task<List<UserProfile>> GetAllUsersAsync();
        Task AddUserAsync(UserProfile user);
        Task UpdateUser(UserProfile user);
    }
}
