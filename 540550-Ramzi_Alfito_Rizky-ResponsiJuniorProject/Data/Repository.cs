using Npgsql;
using _540550_Ramzi_Alfito_Rizky_ResponsiJuniorProject.Models;

namespace _540550_Ramzi_Alfito_Rizky_ResponsiJuniorProject.Data
{
    public static class Repository
    {
        public static List<Proyek> AmbilSemuaProyek()
        {
            var daftar = new List<Proyek>();

            const string sql = @"
                SELECT id_proyek, nama_proyek, client, budget
                FROM proyek
                ORDER BY nama_proyek";

            using NpgsqlConnection koneksi = Db.Buka();
            using var perintah = new NpgsqlCommand(sql, koneksi);
            using NpgsqlDataReader reader = perintah.ExecuteReader();

            while (reader.Read())
            {
                daftar.Add(new Proyek(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetDecimal(3)));
            }

            return daftar;
        }

        public static List<Developer> AmbilSemuaDeveloper()
        {
            var daftar = new List<Developer>();

            const string sql = @"
                SELECT d.id_dev, d.nama_dev, d.status_kontrak, d.id_proyek,
                       p.nama_proyek, d.fitur_selsai, d.jumlah_bug
                FROM developer d
                INNER JOIN proyek p ON p.id_proyek = d.id_proyek
                ORDER BY d.nama_dev";

            using NpgsqlConnection koneksi = Db.Buka();
            using var perintah = new NpgsqlCommand(sql, koneksi);
            using NpgsqlDataReader reader = perintah.ExecuteReader();

            while (reader.Read())
            {
                daftar.Add(new Developer(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetInt32(3),
                    reader.GetString(4),
                    reader.GetInt32(5),
                    reader.GetInt32(6)));
            }

            return daftar;
        }

        public static void TambahDeveloper(Developer developer)
        {
            const string sql = @"
                INSERT INTO developer (id_proyek, nama_dev, status_kontrak, fitur_selsai, jumlah_bug)
                VALUES (@proyek, @nama, @status, @fitur, @bug)";

            using NpgsqlConnection koneksi = Db.Buka();
            using var perintah = new NpgsqlCommand(sql, koneksi);
            IsiParameter(perintah, developer);
            perintah.ExecuteNonQuery();
        }

        public static void UbahDeveloper(Developer developer)
        {
            const string sql = @"
                UPDATE developer
                SET id_proyek = @proyek, nama_dev = @nama, status_kontrak = @status,
                    fitur_selsai = @fitur, jumlah_bug = @bug
                WHERE id_dev = @id";

            using NpgsqlConnection koneksi = Db.Buka();
            using var perintah = new NpgsqlCommand(sql, koneksi);
            IsiParameter(perintah, developer);
            perintah.Parameters.AddWithValue("@id", developer.Id);
            perintah.ExecuteNonQuery();
        }

        public static void HapusDeveloper(int developerId)
        {
            using NpgsqlConnection koneksi = Db.Buka();
            using var perintah = new NpgsqlCommand(
                "DELETE FROM developer WHERE id_dev = @id", koneksi);
            perintah.Parameters.AddWithValue("@id", developerId);
            perintah.ExecuteNonQuery();
        }

        private static void IsiParameter(NpgsqlCommand perintah, Developer developer)
        {
            perintah.Parameters.AddWithValue("@proyek", developer.ProyekId);
            perintah.Parameters.AddWithValue("@nama", developer.Nama);
            perintah.Parameters.AddWithValue("@status", developer.StatusKontrak.ToLowerInvariant());
            perintah.Parameters.AddWithValue("@fitur", developer.FiturDiselesaikan);
            perintah.Parameters.AddWithValue("@bug", developer.JumlahBug);
        }
    }
}
