using System.Text.Json;
using Npgsql;

namespace _540550_Ramzi_Alfito_Rizky_ResponsiJuniorProject.Data
{
    internal static class Db
    {
        private static string? _connectionString;

        public static string ConnectionString => _connectionString ??= BacaConnectionString();

        private static string BacaConnectionString()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using JsonDocument dokumen = JsonDocument.Parse(File.ReadAllText(path));

            if (dokumen.RootElement.TryGetProperty("ConnectionStrings", out JsonElement connectionStrings) &&
                connectionStrings.TryGetProperty("Postgres", out JsonElement postgres) &&
                postgres.GetString() is { Length: > 0 } nilai)
            {
                return nilai;
            }

            throw new InvalidOperationException(
                "ConnectionStrings:Postgres tidak ditemukan di appsettings.json.");
        }

        public static NpgsqlConnection Buka()
        {
            var koneksi = new NpgsqlConnection(ConnectionString);
            koneksi.Open();
            return koneksi;
        }
    }
}
