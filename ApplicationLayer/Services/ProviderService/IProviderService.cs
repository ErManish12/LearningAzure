using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;  
using System.Threading.Tasks;

namespace ApplicationLayer.Services.ProviderService
{
    public interface IProviderService
    {
        Task<List<Provider>> GetProvidersDataAsync(string providerNpi, int recordType, string userId, int pageNumber, int pageSize);
    }
}
