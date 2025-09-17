using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.UserRepositories
{
    public interface IRoleRepository
    {
        Task<List<Role>> GetAllRolesAsync();
        Task<List<Role>> GetRolesForUserAsync(int userId);
        Task<bool> IsUserInRoleAsync(int userId, string roleName);
    }
}
