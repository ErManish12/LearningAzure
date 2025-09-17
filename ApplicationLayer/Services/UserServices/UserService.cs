using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Infrastructure.UserRepositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.UserServices
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IRoleRepository _roleRepo;
        private readonly PasswordHasher<UserProfile> _passwordHasher = new();

        public UserService(IUserRepository userRepo, IRoleRepository roleRepo)
        {
            _userRepo = userRepo;
            _roleRepo = roleRepo;
        }

        public async Task<UserProfile?> ValidateUserAsync(string username, string password)
        {
            var user = await _userRepo.GetUserByUsernameAsync(username);
            if (user == null) return null;

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            return result == PasswordVerificationResult.Success ? user : null;
        }

        public async Task RegisterUserAsync(UserProfile user, string password, List<int> roleIds)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            user.IsActive = true;
            foreach (var roleId in roleIds)
            {
                user.UserRoles.Add(new UserRole
                {
                    User = user, // optional
                    RoleID = roleId
                });
            }
            await _userRepo.AddUserAsync(user);
        }

        public async Task<UserProfile> GetUserByIdAsync(int userId)
        {
            var user = await _userRepo.GetUserByIdAsync(userId);
            if (user == null) return null;

            user.Roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList();
            return user;
        }

        public async Task<List<UserProfile>> GetAllUsersAsync()
        {
            var users = await _userRepo.GetAllUsersAsync();
            foreach (var u in users)
            {
                u.Roles = u.UserRoles.Select(ur => ur.Role.RoleName).ToList();
            }
            return users;
        }

        public async Task<bool> IsUserInRoleAsync(int userId, string roleName) =>
            await _roleRepo.IsUserInRoleAsync(userId, roleName);

        public async Task<UserProfile> GetUserByUsernameAsync(string username)
        {
            var user = await _userRepo.GetUserByUsernameAsync(username);
            return user; 
        }

        public async Task<bool> ChangePassword(string userName, string currentPassword, string newPassword)
        {
            var user = await _userRepo.GetUserByUsernameAsync(userName);
            if (user == null)
                return false;

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, currentPassword);
            if (result == PasswordVerificationResult.Failed)
                return false;

            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
            _userRepo.UpdateUser(user);
            return true;
        }
    }
}
