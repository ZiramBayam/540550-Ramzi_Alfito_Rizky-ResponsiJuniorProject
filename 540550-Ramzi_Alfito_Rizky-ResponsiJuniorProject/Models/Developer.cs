namespace _540550_Ramzi_Alfito_Rizky_ResponsiJuniorProject.Models
{
    public class Developer
    {
        private string _nama = string.Empty;
        private string _statusKontrak = "Fulltime";
        private int _fiturDiselesaikan;
        private int _jumlahBug;

        public Developer(
            int id, string nama, string statusKontrak, int proyekId, string namaProyek,
            int fiturDiselesaikan, int jumlahBug)
        {
            Id = id;
            Nama = nama;
            StatusKontrak = statusKontrak;
            ProyekId = proyekId;
            NamaProyek = namaProyek;
            FiturDiselesaikan = fiturDiselesaikan;
            JumlahBug = jumlahBug;
        }

        public int Id { get; set; }

        public int ProyekId { get; set; }

        public string NamaProyek { get; set; }

        public string Nama
        {
            get => _nama;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nama developer tidak boleh kosong.");
                }

                _nama = value.Trim();
            }
        }

        public string StatusKontrak
        {
            get => _statusKontrak;
            set => _statusKontrak = value.Equals("freelance", StringComparison.OrdinalIgnoreCase)
                ? "Freelance"
                : "Fulltime";
        }

        public int FiturDiselesaikan
        {
            get => _fiturDiselesaikan;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(FiturDiselesaikan), "Fitur diselesaikan tidak boleh negatif.");
                }

                _fiturDiselesaikan = value;
            }
        }

        public int JumlahBug
        {
            get => _jumlahBug;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(JumlahBug), "Jumlah bug tidak boleh negatif.");
                }

                _jumlahBug = value;
            }
        }

        public double SkorPerforma => (FiturDiselesaikan * 10) - (JumlahBug * 5);
    }
}
