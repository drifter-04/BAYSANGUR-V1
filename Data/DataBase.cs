
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace Baysangur.Data
{
    public static class Database
    {
        private static readonly string connectionString = LoadConnectionString();

        private static string LoadConnectionString()
        {
            string filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "appsettings.json"
            );

            string json = File.ReadAllText(filePath);

            using JsonDocument document = JsonDocument.Parse(json);

            return document.RootElement
                .GetProperty("ConnectionStrings")
                .GetProperty("BaysangurDB")
                .GetString()!;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
