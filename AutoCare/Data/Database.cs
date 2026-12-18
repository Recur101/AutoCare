using System.Configuration;
using System.Data.SqlClient;

namespace AutoCare.Data
{
    public class Database
    {
        protected SqlConnection GetConnection()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["AutoCareDB"].ConnectionString;
            return new SqlConnection(connectionString);
        }
    }
}
