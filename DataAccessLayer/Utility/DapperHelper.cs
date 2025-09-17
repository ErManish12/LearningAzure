using System.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer.Utility
{
    public class DapperHelper
    {
        private const string DefaultConnectionString = "Data Source=MANISH;Initial Catalog=ProviderDB;User Id=sa;Password=sa1234;TrustServerCertificate=True;";
        private readonly string _connectionString;
        private SqlConnection _connection;
        private SqlTransaction _transaction;

        public DapperHelper(IConfiguration configuration)
        {
            // Fix for CS8601: Ensure GetConnectionString does not return null
            _connectionString = configuration.GetConnectionString("ProviderDbConnection")
                                ?? throw new InvalidOperationException("Connection string 'DefaultConnectionString' is not configured.");
        }

        private SqlConnection Connection
        {
            get
            {
                if (_connection == null)
                    _connection = new SqlConnection(_connectionString);

                if (_connection.State != ConnectionState.Open)
                    _connection.Open();

                return _connection;
            }
        }

        // Select queries
        public async Task<IEnumerable<T>> QueryAsync<T>(string procName, object param = null)
        {
            return await Connection.QueryAsync<T>(procName, param, transaction: _transaction, commandType: CommandType.StoredProcedure);
        }

        public async Task<T?> QueryFirstOrDefaultAsync<T>(string procName, object param = null)
        {
            return await Connection.QueryFirstOrDefaultAsync<T>(procName, param, transaction: _transaction, commandType: CommandType.StoredProcedure);
        }

        public async Task<T> QuerySingleAsync<T>(string procName, object param = null)
        {
            return await Connection.QuerySingleAsync<T>(procName, param, transaction: _transaction, commandType: CommandType.StoredProcedure);
        }

        public async Task QueryMultipleAsync(string procName, object param, Func<SqlMapper.GridReader, Task> readFunc)
        {
            using var multi = await Connection.QueryMultipleAsync(procName, param, transaction: _transaction, commandType: CommandType.StoredProcedure);
            await readFunc(multi);
        }

        // Insert / Update / Delete
        public async Task<int> ExecuteAsync(string procName, object? param = null)
        {
            return await Connection.ExecuteAsync(procName, param, transaction: _transaction, commandType: CommandType.StoredProcedure);
        }

        public async Task<T?> ExecuteScalarAsync<T>(string procName, object? param = null)
        {
            return await Connection.ExecuteScalarAsync<T>(procName, param, transaction: _transaction, commandType: CommandType.StoredProcedure);
        }

        // XML parameter support
        public async Task<int> ExecuteWithXmlAsync(string procName, string xmlParam, string xmlParamName = "@XmlData")
        {
            var parameters = new DynamicParameters();
            parameters.Add(xmlParamName, xmlParam, DbType.Xml);
            return await Connection.ExecuteAsync(procName, parameters, transaction: _transaction, commandType: CommandType.StoredProcedure);
        }

        // Bulk insert / update with TVP (DataTable)
        public async Task<int> ExecuteBulkAsync(string procName, string tvpParamName, DataTable dataTable, string typeName)
        {
            var parameters = new DynamicParameters();
            parameters.Add(tvpParamName, dataTable.AsTableValuedParameter(typeName));
            return await Connection.ExecuteAsync(procName, parameters, transaction: _transaction, commandType: CommandType.StoredProcedure);
        }

        // Transaction management
        public void BeginTransaction()
        {
            if (_transaction == null)
            {
                Connection.Open();
                _transaction = Connection.BeginTransaction();
            }
        }

        public void Commit()
        {
            _transaction?.Commit();
            _transaction = null;
        }

        public void Rollback()
        {
            _transaction?.Rollback();
            _transaction = null;
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _connection?.Dispose();
        }
    }
}
