using ApplicationLayer.Services.ProviderService;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CRMProvider.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly IProviderService _providerService;

        //// Change the initialization to avoid CS0144 error
        public List<Provider> Providers { get; set; } = new List<Provider>();
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public double pageSize { get; set; } = 10;

        public int PastDueCount { get; set; }
        public int Due0to5Count { get; set; }
        public int Due6to10Count { get; set; }
        public int Due11to15Count { get; set; }

        public DashboardModel(IProviderService providerService)
        {
            _providerService = providerService;
        }

        public async Task OnGetAsync(int pageNumber = 1) // Change method to async to handle asynchronous calls
        {
            var UserName = HttpContext?.Session.GetString("UserName") ?? string.Empty; // Handle possible null value for 'UserName'
            var userRole = HttpContext?.Session.GetString("UserRole") ?? string.Empty; // Handle possible null value for 'UserRole'
            if(string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(userRole))
            {
                RedirectToPage("/Index");
                return; // Ensure no further code is executed after redirect
            }
            else {
                var providers = Providers = await _providerService.GetProvidersDataAsync("", 1, "", pageNumber, 10); // Await the asynchronous call

                var totalCount = providers[0].TotalCount;
                CurrentPage = pageNumber;

                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
                PastDueCount = providers.Count(p => p.Status == "Past Due");
                Due0to5Count = providers.Count(p => p.Status == "Due in 0-5 Days");
                Due6to10Count = providers.Count(p => p.Status == "Due in 6-10 Days");
                Due11to15Count = providers.Count(p => p.Status == "Due in 11-15 Days");

            }
        }
    }
}
