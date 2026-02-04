using System.Data.SqlClient;
namespace EduProApp
{
    public static class DB
    {
        private static string _connectionString = @"Server=.\SQLLUMPICSRU;Database=EduProCenter;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}