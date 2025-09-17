using ApplicationLayer.Services.UserServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CRMProvider.Pages.Account
{
    public class ChangePasswordModel : PageModel
    {
        [BindProperty]
        public string UserName { get; set; }
        [BindProperty]
        public string CurrentPassword { get; set; }
        [BindProperty]
        public string NewPassword { get; set; }
        [BindProperty]
        public string ConfirmPassword { get; set; }

        private readonly IUserService _userService; // example DI service

        public ChangePasswordModel(IUserService userService)
        {
            _userService = userService;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPost()
        {
            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(CurrentPassword) || string.IsNullOrEmpty(NewPassword) || string.IsNullOrEmpty(ConfirmPassword))
            {
                ModelState.AddModelError("", "All fields are required.");
                return Page();
            }

            if (NewPassword != ConfirmPassword)
            {
                ModelState.AddModelError("", "New password and confirmation do not match.");
                return Page();
            }

            bool success = await _userService.ChangePassword(UserName, CurrentPassword, NewPassword);

            if (!success)
            {
                ModelState.AddModelError("", "Current password is incorrect.");
                return Page();
            }

            TempData["Message"] = "Password successfully changed.";
            HttpContext.Session.Clear();
            return RedirectToPage("/Index");
        }
    }
}
