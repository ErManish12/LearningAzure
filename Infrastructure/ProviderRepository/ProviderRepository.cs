using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Utility;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.ProviderRepository
{
    public class ProviderRepository :IProviderRepository
    {
        private readonly DapperHelper _dapper;
        private DBHelper _dbHelper;
        private readonly ApplicationDbContext _context;
        public ProviderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Provider>> GetProviderDataAsync(string providerNpi, int recordType, string userId, int pageNumber, int pageSize)
        {
            var providerNpiParam = new SqlParameter("@ProviderNPI", providerNpi ?? (object)DBNull.Value);
            var recordTypeParam = new SqlParameter("@RecordType", recordType);
            var userIdParam = new SqlParameter("@UserId", userId ?? (object)DBNull.Value);
            var pageNumberParam = new SqlParameter("@PageNumber", pageNumber);
            var pageSizeParam = new SqlParameter("@PageSize", pageSize);

            var result = await _context.providers.FromSqlRaw("EXEC usp_GetProviderData @ProviderNPI, @RecordType, @UserId, @PageNumber, @PageSize",
                providerNpiParam, recordTypeParam, userIdParam, pageNumberParam, pageSizeParam).ToListAsync();

            return result;
        }
    }
}
