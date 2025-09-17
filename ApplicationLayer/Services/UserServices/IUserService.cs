using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.UserServices
{
    public interface IUserService
    {
        Task<UserProfile> ValidateUserAsync(string username, string password);
        Task RegisterUserAsync(UserProfile user, string password, List<int> roleIds);
        Task<UserProfile> GetUserByIdAsync(int userId);
        Task<List<UserProfile>> GetAllUsersAsync();
        Task<bool> IsUserInRoleAsync(int userId, string roleName);
        Task<UserProfile> GetUserByUsernameAsync(string username);
        Task<bool> ChangePassword(string userId, string currentPassword, string newPassword);
    }
}
