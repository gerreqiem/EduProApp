using Microsoft.Data.SqlClient;
namespace EduProApp
{
    public static class DB
    {
        private static string _connectionString = @"Server=WIN-SHTGM5MQ7L1\SQLLUMPICSRU;Database=EduProCenter;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}