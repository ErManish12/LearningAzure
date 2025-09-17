using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices.ComTypes;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer.Utility
{
    public class DBHelper
    {
        private static readonly SqlConnection _conn;
        public static readonly DBHelper Instance;

        public SqlTransaction transaction = null;
        private const int C_CONNECTION_TIMEOUT = 999999;

        static DBHelper()
        {
            Instance = new DBHelper();
            _conn = new SqlConnection(SQLConnectionStringProvider.GetInstance.ConnectionString);
        }

        private DBHelper() { }

        public List<T> ExecuteReader<T>(string query, CommandType cmdType)
        {
            DateTime debugStartTime = DateTime.Now;
            List<T> itemList = new List<T>();

            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = query;
                    cmd.CommandType = cmdType;
                    cmd.Transaction = transaction;
                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        itemList = DataReaderMapToList<T>(reader);
                    }
                }
            }
            finally
            {
                CloseConnection();
                Debug.Print($"ExecuteSelectQuery|{query}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }

            return itemList;
        }

        public List<T> ExecuteReader<T>(string query)
        {
            DateTime debugStartTime = DateTime.Now;
            List<T> itemList = new List<T>();

            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = query;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        itemList = DataReaderMapToList<T>(reader);
                    }
                }
            }
            finally
            {
                CloseConnection();
                Debug.Print($"ExecuteSelectQuery|{query}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }

            return itemList;
        }

        public Dictionary<string, List<T>> ExecuteReader<T>(string query, List<string> propToInclude, List<string> keyColumns)
        {
            DateTime debugStartTime = DateTime.Now;
            Dictionary<string, List<T>> dynamiclist = new Dictionary<string, List<T>>();

            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = query;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        dynamiclist = DataReaderMapToDictionary<T>(reader, propToInclude, keyColumns);
                    }
                }
            }
            finally
            {
                CloseConnection();
                Debug.Print($"ExecuteSelectQuery|{query}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }

            return dynamiclist;
        }

        public Dictionary<string, List<T>> ExecuteReader<T>(string query, DbParameter[] param, List<string> propToInclude, List<string> keyColumns)
        {
            DateTime debugStartTime = DateTime.Now;
            Dictionary<string, List<T>> dynamiclist = new Dictionary<string, List<T>>();

            try
            {
                int numberOfRecords = -1;
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = query;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(param);
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        numberOfRecords = reader.RecordsAffected;
                        if (numberOfRecords > 0)
                        {
                            dynamiclist = DataReaderMapToDictionary<T>(reader, propToInclude, keyColumns);
                        }
                    }
                }
            }
            finally
            {
                CloseConnection();
                Debug.Print($"ExecuteSelectQuery|{query}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }

            return dynamiclist;
        }

        public DataTable ExecuteReader(string query, CommandType cmdType)
        {
            DateTime debugStartTime = DateTime.Now;
            DataTable result = new DataTable();

            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = query;
                    cmd.CommandType = cmdType;
                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        result.Load(reader);
                    }
                }
            }
            finally
            {
                CloseConnection();
                Debug.Print($"ExecuteSelectQuery|{query}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }

            return result;
        }

        public List<T> ExecuteReader<T>(string query, DbParameter[] dbParameters)
        {
            DateTime debugStartTime = DateTime.Now;
            List<T> itemList = new List<T>();

            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = query;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Transaction = transaction;
                    cmd.Parameters.AddRange(dbParameters);

                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;

                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        itemList = DataReaderMapToList<T>(reader);
                    }
                    cmd.Parameters.Clear();
                }
            }
            finally
            {
                CloseConnection();
                Debug.Print($"ExecuteSelectQuery|{query}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }

            return itemList;
        }

        public T ExecuteScalar<T>(string storedProcName, DbParameter[] dbParameters)
        {
            DateTime debugStartTime = DateTime.Now;
            T obj = default;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = storedProcName;
                    cmd.Transaction = transaction;
                    cmd.Parameters.AddRange(dbParameters);
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;

                    object dbObj = cmd.ExecuteScalar();
                    if (dbObj != DBNull.Value)
                        obj = (T)dbObj;

                    cmd.Parameters.Clear();
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                    CloseConnection();

                Debug.Print($"ExecuteScalar|{storedProcName}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }
            return obj;
        }

        public void ExecuteReader(string storedProcName, DataSet dataSet, string tableName)
        {
            DateTime debugStartTime = DateTime.Now;

            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = storedProcName;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;

                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        var table = new DataTable();
                        table.Load(reader);
                        table.TableName = tableName;
                        dataSet.Tables.Add(table);
                    }
                    cmd.Parameters.Clear();
                }
            }
            finally
            {
                CloseConnection();
            }
        }

        public void ExecuteReader(DataSet dataSet, string storedProcName, DbParameter[] dbParameters, string tableName)
        {
            DateTime debugStartTime = DateTime.Now;

            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = storedProcName;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    cmd.Parameters.AddRange(dbParameters);
                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        var table = new DataTable();
                        table.Load(reader);
                        table.TableName = tableName;
                        dataSet.Tables.Add(table);
                    }
                    cmd.Parameters.Clear();
                }
            }
            finally
            {
                CloseConnection();
            }
        }
        public DataTable ExecuteReader(string storedProcName, DbParameter[] dbParameters)
        {
            DateTime debugStartTime = DateTime.Now;
            DataTable result = new DataTable();
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = storedProcName;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    cmd.Parameters.AddRange(dbParameters);
                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        result.Load(reader);
                    }
                    cmd.Parameters.Clear();
                }
            }
            finally
            {
                CloseConnection();
            }

            return result;
        }
        public DataTable ExecuteReader(string sqlQuery)
        {
            DateTime debugStartTime = DateTime.Now;
            DataTable dataTable = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = sqlQuery;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        dataTable = new DataTable();
                        dataTable.Load(reader);
                    }
                    cmd.Parameters.Clear();
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                    CloseConnection();

                Debug.Print($"ExecuteSelectQuery|{sqlQuery}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }
            return dataTable;
        }

        public int ExecuteInsertQuery(string storedProcName, DbParameter[] dbParameter)
        {
            DateTime debugStartTime = DateTime.Now;
            int numberOfRecords = -1;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = storedProcName;
                    cmd.Transaction = transaction;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    cmd.Parameters.AddRange(dbParameter);

                    var raw = cmd.ExecuteScalar();
                    numberOfRecords = Convert.ToInt32(raw);

                    cmd.Parameters.Clear();
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                    CloseConnection();

                Debug.Print($"ExecuteInsertQuery|{storedProcName}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }
            return numberOfRecords;
        }

        public bool ExecuteInsertQuery(string storedProcName, DbParameter[] dbParameter, SqlTransaction transaction)
        {
            DateTime debugStartTime = DateTime.Now;
            bool resultValue = false;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = storedProcName;
                    cmd.Transaction = transaction;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    cmd.Parameters.AddRange(dbParameter);

                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();

                    resultValue = true;
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                    CloseConnection();

                Debug.Print($"ExecuteInsertQuery|{storedProcName}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }
            return resultValue;
        }

        public bool ExecuteNonQuery(string storedProcName, DbParameter dbParameter)
        {
            // VERIFIED BY MANISH
            DateTime debugStartTime = DateTime.Now;
            bool isSuccess = false;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = storedProcName;
                    cmd.Transaction = transaction;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    cmd.Parameters.Add(dbParameter);
                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();

                    isSuccess = true;
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                    CloseConnection();

                Debug.Print("ExecuteInsertQuery|" + storedProcName + "|" + debugStartTime + " - " + DateTime.Now.Subtract(debugStartTime).Milliseconds + " ms");
            }
            return isSuccess;
        }
        public bool ExecuteNonQuery(string storedProcName, DbParameter[] dbParameter, SqlTransaction transaction = null)
        {
            DateTime debugStartTime = DateTime.Now;
            bool isSuccess = false;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = storedProcName;
                    cmd.Transaction = transaction;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    cmd.Parameters.AddRange(dbParameter);

                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();
                    isSuccess = true;
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                    CloseConnection();

                Debug.Print($"ExecuteInsertQuery|{storedProcName}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }
            return isSuccess;
        }


        public bool ExecuteNonQuery(string storedProcName, SqlTransaction transaction = null)
        {
            // VERIFIED BY MANISH
            DateTime debugStartTime = DateTime.Now;
            bool isSuccess = false;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = storedProcName;
                    cmd.Transaction = transaction;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;

                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();

                    isSuccess = true;
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                {
                    CloseConnection();
                }
                Debug.Print("ExecuteInsertQuery|" + storedProcName + "|" + debugStartTime + " - " + DateTime.Now.Subtract(debugStartTime).Milliseconds + " ms");
            }
            return isSuccess;
        }

        public int? ExecuteInsertQuery(string storedProcName, SqlTransaction transaction)
        {
            // VERIFIED BY MANISH
            DateTime debugStartTime = DateTime.Now;
            int? numberOfRecords = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = storedProcName;
                    cmd.Transaction = transaction;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    numberOfRecords = cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                    CloseConnection();

                Debug.Print("ExecuteInsertQuery|" + storedProcName + "|" + debugStartTime + " - " + DateTime.Now.Subtract(debugStartTime).Milliseconds + " ms");
            }
            return numberOfRecords;
        }

        public bool ExecuteUpdateQuery(string storedProcName, DbParameter[] dbParameter, SqlTransaction transaction)
        {
            DateTime debugStartTime = DateTime.Now;
            bool resultValue = false;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = storedProcName;
                    cmd.Transaction = transaction;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    cmd.Parameters.AddRange(dbParameter);

                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();
                    resultValue = true;
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                    CloseConnection();

                Debug.Print($"ExecuteInsertQuery|{storedProcName}|{debugStartTime} - {DateTime.Now.Subtract(debugStartTime).Milliseconds} ms");
            }
            return resultValue;
        }
        /// <summary>
        /// </summary>
        /// <param name="storedProcName"></param>
        /// <param name="dbParameter"></param>
        /// <returns></returns>
        public bool ExecuteDeleteQuery(string storedProcName, DbParameter[] dbParameter, SqlTransaction transaction)
        {
            // VERIFIED BY MANISH
            DateTime debugStartTime = DateTime.Now;
            bool resultValue = false;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = storedProcName;
                    cmd.Transaction = transaction;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;
                    cmd.Parameters.AddRange(dbParameter);

                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    resultValue = true;
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                    CloseConnection();

                Debug.Print("ExecuteDeleteQuery|" + storedProcName + "|" + debugStartTime + " - " + DateTime.Now.Subtract(debugStartTime).Milliseconds + " ms");
            }
            return resultValue;
        }

        public bool ExecuteDeleteQuery(string storedProcName, SqlTransaction transaction)
        {
            // VERIFIED BY MANISH
            DateTime debugStartTime = DateTime.Now;
            bool resultValue = false;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = storedProcName;
                    cmd.Transaction = transaction;
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;

                    cmd.ExecuteNonQuery();
                    resultValue = true;
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                    CloseConnection();

                Debug.Print("ExecuteDeleteQuery|" + storedProcName + "|" + debugStartTime + " - " + DateTime.Now.Subtract(debugStartTime).Milliseconds + " ms");
            }
            return resultValue;
        }

        public bool ExecuteScalar(string query, DbParameter[] dbParameters)
        {
            bool resultPresent = false;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = query;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Transaction = transaction;
                    cmd.Parameters.AddRange(dbParameters);
                    cmd.CommandTimeout = C_CONNECTION_TIMEOUT;

                    int result = Convert.ToInt32(cmd.ExecuteScalar());
                    if (result > 0)
                    {
                        resultPresent = true;
                    }

                    cmd.Parameters.Clear();
                }
            }
            finally
            {
                if (transaction?.Connection == null)
                {
                    CloseConnection();
                }
            }
            return resultPresent;
        }

        public bool ExecuteBulkInsertIntoDataBase(string storedProcName, DbParameter[] dbParameter)
        {
            bool isBulkInserted = false;
            DbDataAdapter dbAdapter = null;

            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    OpenConnection();
                    cmd.CommandText = storedProcName;
                    cmd.Parameters.AddRange(dbParameter);

                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    isBulkInserted = true;
                }
            }
            finally
            {
                CloseConnection();
            }

            return isBulkInserted;
        }

        /// <method>
        /// Open Database Connection if Closed or Broken
        /// </method>
        private SqlConnection OpenConnection()
        {
            if (_conn.State == ConnectionState.Closed || _conn.State == ConnectionState.Broken)
            {
                _conn.Open();
            }
            return _conn;
        }

        /// <summary>
        /// Begins the transaction for the current process
        /// </summary>
        /// <param name="isolationLevel">Defaulted to ReadUncommitted</param>
        /// <returns></returns>
        public SqlTransaction BeginDbTransaction(IsolationLevel isolationLevel = IsolationLevel.ReadUncommitted, string callerMethod = "")
        {
            transaction = OpenConnection().BeginTransaction(isolationLevel);
            return transaction;
        }

        /// <summary>
        /// Closing the existing db connection
        /// </summary>
        public void CloseConnection()
        {
            if (_conn.State != ConnectionState.Closed)
            {
                _conn.Close();
            }
        }

        public static List<T> DataReaderMapToList<T>(IDataReader dr)
        {
            List<T> objList = new List<T>();
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;

            // Get list of column names in data reader (case-insensitive)
            var columnNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < dr.FieldCount; i++)
            {
                columnNames.Add(dr.GetName(i));
            }

            while (dr.Read())
            {
                var obj = Activator.CreateInstance<T>();
                var properties = obj.GetType().GetProperties(flags);

                foreach (PropertyInfo prop in properties)
                {
                    if (columnNames.Contains(prop.Name) && !Equals(dr[prop.Name], DBNull.Value))
                    {
                        prop.SetValue(obj, dr[prop.Name], null);
                    }
                }

                objList.Add(obj);
            }

            return objList;
        }


        public static Dictionary<string, List<T>> DataReaderMapToDictionary<T>(IDataReader dr, List<string> propToInclude, List<string> keyColumns)
        {
            Dictionary<string, List<T>> keyValpairList = new Dictionary<string, List<T>>();
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;
            string keyForGroupedRecords = string.Empty;

            T dataObject = default(T);

            dataObject = Activator.CreateInstance<T>();

            var properties = dataObject?.GetType().GetProperties(flags).OrderBy(pr => pr.Name);
            if (!dr.IsClosed)
            {
                while (dr.Read())
                {
                    //Creating a new instance of the object
                    dataObject = Activator.CreateInstance<T>();
                    keyForGroupedRecords = string.Empty;

                    //Iterating through all the the properties to get the corresponding data from data reader
                    foreach (PropertyInfo prop in properties)
                    {
                        if (propToInclude.Contains(prop.Name) && !Object.Equals(dr[prop.Name], DBNull.Value))
                        {
                            prop.SetValue(dataObject, dr[prop.Name], null);
                        }
                    }

                    //Creating a key for grouping records
                    foreach (string keyColumn in keyColumns)
                    {
                        if (!object.Equals(dr[keyColumn], DBNull.Value))
                        {
                            keyForGroupedRecords += dr[keyColumn] + "_";
                        }

                    }

                    keyForGroupedRecords = keyForGroupedRecords.TrimEnd('_');

                    if (!String.IsNullOrEmpty(keyForGroupedRecords))
                    {
                        if(keyValpairList.ContainsKey(keyForGroupedRecords))
                            keyValpairList[keyForGroupedRecords].Add(dataObject);
                        else
                        keyValpairList.Add(keyForGroupedRecords, new List<T> { dataObject });
                    }
                }
            }
            return keyValpairList;
        }
    }
}
