using System.Data.SqlClient;

namespace ProjectManagement2
{
    public class Class1
    {
        public static string ConnectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=ProjectManagementDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}