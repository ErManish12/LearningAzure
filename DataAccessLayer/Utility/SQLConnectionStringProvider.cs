using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;

namespace DataAccessLayer.Utility
{
    public sealed class SQLConnectionStringProvider
    {
        private static volatile SQLConnectionStringProvider _Instance = null;
        private static readonly object _Lock = new object();

        const string DefaultConnectionString = "Data Source=MANISH;Initial Catalog=ProviderDB;User Id=sa;Password=sa1234;TrustServerCertificate=True;";

        public string ConnectionString { get; private set; }
        public SQLConnectionStringProvider() { }

        public static void UpdateConnectionString(string connectionString)
        {
            if (_Instance == null)
            {
                Initialize(connectionString);
            }
            _Instance.ConnectionString = connectionString;
        }

        private static void Initialize(string connectionString)
        {
            lock (_Lock)
            {
                if (_Instance == null)
                {
                    _Instance = new SQLConnectionStringProvider();
                    _Instance.ConnectionString = connectionString;
                }
            }
        }
        public static SQLConnectionStringProvider GetInstance
        {
            get
            {
                if (_Instance == null)
                {
                    Initialize(DefaultConnectionString);
                }
                return _Instance;
            }
        }
    }
}
