using DataAccessLayer.Models;

namespace Infrastructure.ProviderRepository
{
    public interface IProviderRepository
    {
        Task<List<Provider>> GetProviderDataAsync(string providerNpi, int recordType, string userId, int pageNumber, int pageSize);
    }
}
