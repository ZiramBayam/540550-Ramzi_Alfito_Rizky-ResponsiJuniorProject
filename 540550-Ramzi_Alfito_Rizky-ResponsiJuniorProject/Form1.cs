using System.ComponentModel;
using _540550_Ramzi_Alfito_Rizky_ResponsiJuniorProject.Data;
using _540550_Ramzi_Alfito_Rizky_ResponsiJuniorProject.Models;

namespace _540550_Ramzi_Alfito_Rizky_ResponsiJuniorProject
{
    public partial class Form1 : Form
    {
        private readonly BindingList<Developer> _daftarDeveloper = new();
        private readonly List<Developer> _semuaDeveloper = new();
        private readonly List<Proyek> _daftarProyek = new();

        private int _idTerpilih;
        private bool _sedangMemuat;
        private bool _mengisiForm;

        public Form1()
        {
            InitializeComponent();
            gridDeveloper.DataSource = _daftarDeveloper;
            Load += (_, _) => MuatData();
        }

        private void MuatData()
        {
            try
            {
                _sedangMemuat = true;

                _daftarProyek.Clear();
                _daftarProyek.AddRange(Repository.AmbilSemuaProyek());

                cmbProyek.DataSource = null;
                cmbProyek.DataSource = _daftarProyek;
                cmbProyek.DisplayMember = nameof(Proyek.NamaProyek);
                cmbProyek.ValueMember = nameof(Proyek.Id);

                _semuaDeveloper.Clear();
                _semuaDeveloper.AddRange(Repository.AmbilSemuaDeveloper());

                lblStatusDb.Text = "● Terhubung ke PostgreSQL";
                lblStatusDb.ForeColor = Color.FromArgb(22, 163, 74);

                _idTerpilih = 0;
                gridDeveloper.ClearSelection();
            }
            catch (Exception ex)
            {
                lblStatusDb.Text = "● Gagal terhubung ke database";
                lblStatusDb.ForeColor = Color.FromArgb(220, 38, 38);
                TampilkanError("Memuat data", ex);
            }
            finally
            {
                _sedangMemuat = false;
            }

            TerapkanFilter();
        }

        private void TerapkanFilter()
        {
            if (_sedangMemuat)
            {
                return;
            }

            string kunci = txtNama.Text.Trim();
            IEnumerable<Developer> hasil = kunci.Length == 0
                ? _semuaDeveloper
                : _semuaDeveloper.Where(d =>
                    d.Nama.Contains(kunci, StringComparison.OrdinalIgnoreCase));

            _sedangMemuat = true;
            try
            {
                gridDeveloper.ClearSelection();
                _daftarDeveloper.Clear();
                foreach (Developer developer in hasil)
                {
                    _daftarDeveloper.Add(developer);
                }
            }
            finally
            {
                _sedangMemuat = false;
            }

            double rataSkor = _daftarDeveloper.Count == 0
                ? 0
                : _daftarDeveloper.Average(d => d.SkorPerforma);

            lblTotal.Text = $"Total Developer: {_daftarDeveloper.Count}   |   Rata-rata Skor Performa: {rataSkor:N0}";
        }

        private void TxtNama_TextChanged(object? sender, EventArgs e)
        {
            if (_mengisiForm)
            {
                return;
            }

            TerapkanFilter();
        }

        private void TampilkanDataTerpilih()
        {
            if (_sedangMemuat || gridDeveloper.CurrentRow?.DataBoundItem is not Developer developer)
            {
                return;
            }

            _idTerpilih = developer.Id;

            _mengisiForm = true;
            try
            {
                txtNama.Text = developer.Nama;
                cmbStatus.SelectedItem = developer.StatusKontrak;
                cmbProyek.SelectedValue = developer.ProyekId;
                numFitur.Value = Math.Min(numFitur.Maximum, developer.FiturDiselesaikan);
                numBug.Value = Math.Min(numBug.Maximum, developer.JumlahBug);
            }
            finally
            {
                _mengisiForm = false;
            }
        }

        private void BtnMuatUlang_Click(object? sender, EventArgs e)
        {
            MuatData();
        }

        private void GridDeveloper_SelectionChanged(object? sender, EventArgs e)
        {
            TampilkanDataTerpilih();
        }

        private void BtnSimpan_Click(object? sender, EventArgs e)
        {
            if (!ValidasiInput(out string pesan))
            {
                MessageBox.Show(this, pesan, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Repository.TambahDeveloper(BuatDeveloperDariInput(0));
                MuatData();
                BersihkanInput();
                MessageBox.Show(this, "Data developer berhasil disimpan.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                TampilkanError("Menyimpan data", ex);
            }
        }

        private void BtnUbah_Click(object? sender, EventArgs e)
        {
            if (_idTerpilih == 0)
            {
                MessageBox.Show(this, "Pilih dulu baris data pada tabel yang ingin diubah.",
                    "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidasiInput(out string pesan))
            {
                MessageBox.Show(this, pesan, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Repository.UbahDeveloper(BuatDeveloperDariInput(_idTerpilih));
                MuatData();
                BersihkanInput();
                MessageBox.Show(this, "Data developer berhasil diubah.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                TampilkanError("Mengubah data", ex);
            }
        }

        private void BtnHapus_Click(object? sender, EventArgs e)
        {
            if (_idTerpilih == 0)
            {
                MessageBox.Show(this, "Pilih dulu baris data pada tabel yang ingin dihapus.",
                    "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult jawab = MessageBox.Show(
                this,
                $"Hapus developer \"{txtNama.Text}\"?",
                "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (jawab != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Repository.HapusDeveloper(_idTerpilih);
                MuatData();
                BersihkanInput();
            }
            catch (Exception ex)
            {
                TampilkanError("Menghapus data", ex);
            }
        }

        private void BersihkanInput()
        {
            _idTerpilih = 0;
            _sedangMemuat = true;
            gridDeveloper.ClearSelection();
            _sedangMemuat = false;

            _mengisiForm = true;
            try
            {
                txtNama.Clear();
                cmbStatus.SelectedIndex = 0;
                numFitur.Value = 0;
                numBug.Value = 0;
                if (cmbProyek.Items.Count > 0)
                {
                    cmbProyek.SelectedIndex = 0;
                }
            }
            finally
            {
                _mengisiForm = false;
            }

            TerapkanFilter();
            txtNama.Focus();
        }

        private bool ValidasiInput(out string pesan)
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                pesan = "Nama developer wajib diisi.";
                return false;
            }

            if (cmbProyek.SelectedItem is not Proyek)
            {
                pesan = "Pilih proyek terlebih dahulu.";
                return false;
            }

            pesan = string.Empty;
            return true;
        }

        private Developer BuatDeveloperDariInput(int developerId)
        {
            var proyek = (Proyek)cmbProyek.SelectedItem!;
            string status = cmbStatus.SelectedItem as string ?? "Fulltime";

            return new Developer(
                developerId, txtNama.Text, status, proyek.Id, proyek.NamaProyek,
                (int)numFitur.Value, (int)numBug.Value);
        }

        private void TampilkanError(string aksi, Exception ex)
        {
            MessageBox.Show(this, $"{aksi} gagal:\n{ex.Message}",
                "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
