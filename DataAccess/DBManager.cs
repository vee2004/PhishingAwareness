using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace PhishingAwareness.DataAccess
{
    public class DBManager
    {
        private readonly string _connectionString;

        public DBManager(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public void ExecuteNonQuery(SqlCommand cmd)
        {
            using (var con = GetConnection())
            {
                cmd.Connection = con;
                if (con.State != System.Data.ConnectionState.Open)
                {
                    con.Open();
                }
                cmd.ExecuteNonQuery();
            }
        }
    }
}