using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.UserRepositories
{
    public class UserRepository : IUserRepository, IRoleRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserProfile?> GetUserByUsernameAsync(string username) =>
            await _context.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.UserName == username && u.IsActive);

        public async Task<UserProfile?> GetUserByIdAsync(int id) =>
            await _context.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.UserID == id);

        public async Task<List<UserProfile>> GetAllUsersAsync() =>
            await _context.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ToListAsync();

        public async Task AddUserAsync(UserProfile user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Role>> GetAllRolesAsync() =>
            await _context.Roles.ToListAsync();

        public async Task<List<Role>> GetRolesForUserAsync(int userId) =>
            await _context.UserRoles.Where(ur => ur.UserID == userId)
                .Include(ur => ur.Role).Select(ur => ur.Role).ToListAsync();

        public async Task<bool> IsUserInRoleAsync(int userId, string roleName) =>
            await _context.UserRoles.AnyAsync(ur => ur.UserID == userId && ur.Role.RoleName == roleName);

        public async Task UpdateUser(UserProfile user)
        {
            _context.Users.Update(user);
             await _context.SaveChangesAsync();
        }
    }
}
