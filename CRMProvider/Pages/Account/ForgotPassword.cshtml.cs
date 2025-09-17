using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CRMProvider.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Email))
            {
                ModelState.AddModelError("", "Please enter your email.");
                return Page();
            }

            // TODO: Generate a secure token and send email
            // Example: _emailService.SendPasswordReset(Email, tokenUrl);

            TempData["Message"] = "If an account exists, a reset link was sent.";
            return RedirectToPage("ForgotPasswordConfirmation");
        }
    }
}
