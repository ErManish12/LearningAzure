using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.UserServices
{
    public interface IRoleService
    {
        Task<List<Role>> GetAllRolesAsync();
        Task<List<Role>> GetRolesForUserAsync(int userId);
    }
}
