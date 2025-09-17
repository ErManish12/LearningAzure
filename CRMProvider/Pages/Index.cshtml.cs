using ApplicationLayer.Services.UserServices;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualBasic;
using System.Data;
using System.Net.Security;
using System.Security.Claims;
using Constants = DataAccessLayer.Utility.Constants;

namespace CRMProvider.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IndexModel(IUserService userService, IRoleService roleService, IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            _roleService = roleService;
            _httpContextAccessor = httpContextAccessor;
        }

        [BindProperty] public string UserName { get; set; }
        [BindProperty] public string Password { get; set; }
        [BindProperty] public string FirstName { get; set; }
        [BindProperty] public string? MiddleName { get; set; }
        [BindProperty] public string LastName { get; set; }
        [BindProperty] public string EmailId { get; set; }
        [BindProperty] public List<int> SelectedRoleIds { get; set; }
        [BindProperty] public string SelectedRole { get; set; }

        public List<Role> AvailableRoles { get; set; }
        public string ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            AvailableRoles = await _roleService.GetAllRolesAsync();
        }
        public async Task<IActionResult> OnPostLoginAsync()
        {
            //OnPostRegisterAsync();
            AvailableRoles = await _roleService.GetAllRolesAsync();
            var user = await _userService.ValidateUserAsync(UserName, Password);
            if (user == null)
            {
                ErrorMessage = "Invalid login credentials.";
                return Page();
            }

            var role = null as string;
            var roles = await _roleService.GetRolesForUserAsync(user.UserID);
            if (roles != null)
            {
                if (!string.IsNullOrEmpty(SelectedRole))
                {
                    role = roles.FirstOrDefault(x => x.RoleName == SelectedRole)?.RoleName;
                }
                else
                {
                    role = roles.FirstOrDefault()?.RoleName;
                }
            }

            _httpContextAccessor.HttpContext?.Session.SetString("UserName", user.UserName);
            _httpContextAccessor.HttpContext?.Session.SetString("FullName", user.FullName);
            _httpContextAccessor.HttpContext?.Session.SetString("UserRole", role);

            if (role == Constants.PROVIDER_ADMIN) return RedirectToPage("/Admin/Dashboard");
            if (role == Constants.PROVIDER_QA) return RedirectToPage("/QualityAnalyst/Dashboard");
            if (role == Constants.PROVIDER_AGENT) return RedirectToPage("/UserAgent/Dashboard");

            return RedirectToPage("/Authenticate/AccessDenied");
        }

        

        public async Task<IActionResult> OnPostRegisterAsync()
        {
            AvailableRoles = await _roleService.GetAllRolesAsync();

            var newUser = new UserProfile
            {
                UserName = "KRawat1",
                FirstName = "Kajal",
                MiddleName = "",
                LastName = "Rawat",
                EmailId = "abc123@gmail.com"
            };

            await _userService.RegisterUserAsync(newUser, Password, SelectedRoleIds);
            _httpContextAccessor.HttpContext?.Session.SetString("UserName", newUser.UserName);
            _httpContextAccessor.HttpContext?.Session.SetString("FullName", $"{FirstName} {MiddleName} {LastName}");
            _httpContextAccessor.HttpContext?.Session.SetString("UserRole", SelectedRoleIds.FirstOrDefault().ToString());

            return RedirectToPage("/Admin/Dashboard"); // Or wherever you go next
        }

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnPostGetRolesAsync([FromBody] string username)
        {
            try {

                if (string.IsNullOrWhiteSpace(username))
                    return BadRequest("Username is empty");

                var user = await _userService.GetUserByUsernameAsync(username);
                if (user == null)
                    return NotFound("User not found");

                var roles = await _roleService.GetRolesForUserAsync(user.UserID);

                // Select only RoleName to avoid serialization issues
                var roleNames = roles.Select(r => r.RoleName).ToList();
                return new JsonResult(roleNames);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Server error: {ex.Message}");
            }

        }
    }
    
}
