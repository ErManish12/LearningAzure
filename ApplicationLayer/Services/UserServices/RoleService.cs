using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Infrastructure.UserRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.UserServices
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepo;

        public RoleService(IRoleRepository roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public Task<List<Role>> GetAllRolesAsync() => _roleRepo.GetAllRolesAsync();

        public Task<List<Role>> GetRolesForUserAsync(int userId) => _roleRepo.GetRolesForUserAsync(userId);
    }
}
