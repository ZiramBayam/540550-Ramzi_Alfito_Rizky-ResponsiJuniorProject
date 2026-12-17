namespace _540550_Ramzi_Alfito_Rizky_ResponsiJuniorProject.Models
{
    public sealed class Proyek
    {
        public Proyek(int id, string namaProyek, string client, decimal budget)
        {
            Id = id;
            NamaProyek = namaProyek;
            Client = client;
            Budget = budget;
        }

        public int Id { get; }

        public string NamaProyek { get; }

        public string Client { get; }

        public decimal Budget { get; }

        public override string ToString() => NamaProyek;
    }
}
