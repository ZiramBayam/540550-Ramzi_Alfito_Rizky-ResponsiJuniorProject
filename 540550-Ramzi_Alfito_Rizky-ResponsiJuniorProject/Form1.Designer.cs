namespace _540550_Ramzi_Alfito_Rizky_ResponsiJuniorProject
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            layoutUtama = new TableLayoutPanel();
            panelHeader = new Panel();
            tabelHeader = new TableLayoutPanel();
            lblJudul = new Label();
            lblSubjudul = new Label();
            grupDeveloper = new GroupBox();
            tabelDeveloper = new TableLayoutPanel();
            lblNama = new Label();
            txtNama = new TextBox();
            lblProyek = new Label();
            cmbProyek = new ComboBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            grupKinerja = new GroupBox();
            tabelKinerja = new TableLayoutPanel();
            lblFitur = new Label();
            numFitur = new NumericUpDown();
            lblBug = new Label();
            numBug = new NumericUpDown();
            flowTombol = new FlowLayoutPanel();
            btnSimpan = new Button();
            btnUbah = new Button();
            btnHapus = new Button();
            grupDaftar = new GroupBox();
            gridDeveloper = new DataGridView();
            colNamaDev = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colProyek = new DataGridViewTextBoxColumn();
            colFitur = new DataGridViewTextBoxColumn();
            colBug = new DataGridViewTextBoxColumn();
            colSkor = new DataGridViewTextBoxColumn();
            panelTotal = new Panel();
            lblTotal = new Label();
            panelFooter = new Panel();
            lblStatusDb = new Label();
            btnMuatUlang = new Button();
            layoutUtama.SuspendLayout();
            panelHeader.SuspendLayout();
            tabelHeader.SuspendLayout();
            grupDeveloper.SuspendLayout();
            tabelDeveloper.SuspendLayout();
            grupKinerja.SuspendLayout();
            tabelKinerja.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numFitur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBug).BeginInit();
            flowTombol.SuspendLayout();
            grupDaftar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDeveloper).BeginInit();
            panelTotal.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            //
            // layoutUtama
            //
            layoutUtama.ColumnCount = 1;
            layoutUtama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutUtama.Controls.Add(panelHeader, 0, 0);
            layoutUtama.Controls.Add(grupDeveloper, 0, 1);
            layoutUtama.Controls.Add(grupKinerja, 0, 2);
            layoutUtama.Controls.Add(flowTombol, 0, 3);
            layoutUtama.Controls.Add(grupDaftar, 0, 4);
            layoutUtama.Controls.Add(panelFooter, 0, 5);
            layoutUtama.Dock = DockStyle.Fill;
            layoutUtama.Location = new Point(0, 0);
            layoutUtama.Name = "layoutUtama";
            layoutUtama.Padding = new Padding(18, 14, 18, 8);
            layoutUtama.RowCount = 6;
            layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutUtama.Size = new Size(920, 780);
            layoutUtama.TabIndex = 0;
            //
            // panelHeader
            //
            panelHeader.Anchor = AnchorStyles.None;
            panelHeader.AutoSize = true;
            panelHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(tabelHeader);
            panelHeader.Margin = new Padding(0, 0, 0, 14);
            panelHeader.MinimumSize = new Size(340, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(30, 10, 30, 12);
            panelHeader.Size = new Size(340, 70);
            panelHeader.TabIndex = 0;
            //
            // tabelHeader
            //
            tabelHeader.AutoSize = true;
            tabelHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tabelHeader.ColumnCount = 1;
            tabelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tabelHeader.Controls.Add(lblJudul, 0, 0);
            tabelHeader.Controls.Add(lblSubjudul, 0, 1);
            tabelHeader.Dock = DockStyle.Fill;
            tabelHeader.Location = new Point(30, 10);
            tabelHeader.Name = "tabelHeader";
            tabelHeader.RowCount = 2;
            tabelHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabelHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabelHeader.Size = new Size(280, 48);
            tabelHeader.TabIndex = 0;
            //
            // lblJudul
            //
            lblJudul.AutoSize = true;
            lblJudul.Dock = DockStyle.Fill;
            lblJudul.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblJudul.ForeColor = Color.FromArgb(30, 41, 59);
            lblJudul.Location = new Point(0, 0);
            lblJudul.Margin = new Padding(0);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(280, 37);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "DevTrack";
            lblJudul.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSubjudul
            //
            lblSubjudul.AutoSize = true;
            lblSubjudul.Dock = DockStyle.Fill;
            lblSubjudul.Font = new Font("Segoe UI", 8.5F);
            lblSubjudul.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubjudul.Location = new Point(0, 39);
            lblSubjudul.Margin = new Padding(0, 2, 0, 0);
            lblSubjudul.Name = "lblSubjudul";
            lblSubjudul.Size = new Size(280, 9);
            lblSubjudul.TabIndex = 1;
            lblSubjudul.Text = "developer team performance tracker";
            lblSubjudul.TextAlign = ContentAlignment.MiddleCenter;
            //
            // grupDeveloper
            //
            grupDeveloper.AutoSize = true;
            grupDeveloper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grupDeveloper.Controls.Add(tabelDeveloper);
            grupDeveloper.Dock = DockStyle.Top;
            grupDeveloper.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grupDeveloper.ForeColor = Color.FromArgb(30, 41, 59);
            grupDeveloper.Location = new Point(18, 98);
            grupDeveloper.Margin = new Padding(0, 0, 0, 10);
            grupDeveloper.Name = "grupDeveloper";
            grupDeveloper.Padding = new Padding(10, 6, 10, 10);
            grupDeveloper.Size = new Size(884, 140);
            grupDeveloper.TabIndex = 1;
            grupDeveloper.TabStop = false;
            grupDeveloper.Text = "Data Developer";
            //
            // tabelDeveloper
            //
            tabelDeveloper.AutoSize = true;
            tabelDeveloper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tabelDeveloper.ColumnCount = 2;
            tabelDeveloper.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tabelDeveloper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tabelDeveloper.Controls.Add(lblNama, 0, 0);
            tabelDeveloper.Controls.Add(txtNama, 1, 0);
            tabelDeveloper.Controls.Add(lblProyek, 0, 1);
            tabelDeveloper.Controls.Add(cmbProyek, 1, 1);
            tabelDeveloper.Controls.Add(lblStatus, 0, 2);
            tabelDeveloper.Controls.Add(cmbStatus, 1, 2);
            tabelDeveloper.Dock = DockStyle.Top;
            tabelDeveloper.Font = new Font("Segoe UI", 9F);
            tabelDeveloper.Location = new Point(10, 22);
            tabelDeveloper.Name = "tabelDeveloper";
            tabelDeveloper.RowCount = 3;
            tabelDeveloper.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabelDeveloper.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabelDeveloper.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabelDeveloper.Size = new Size(864, 108);
            tabelDeveloper.TabIndex = 0;
            //
            // lblNama
            //
            lblNama.Anchor = AnchorStyles.Left;
            lblNama.AutoSize = true;
            lblNama.Margin = new Padding(0, 8, 8, 0);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(63, 15);
            lblNama.TabIndex = 0;
            lblNama.Text = "Cari Nama";
            //
            // txtNama
            //
            txtNama.Dock = DockStyle.Fill;
            txtNama.Margin = new Padding(0, 5, 0, 5);
            txtNama.Name = "txtNama";
            txtNama.PlaceholderText = "Cari atau ketik nama developer";
            txtNama.Size = new Size(856, 23);
            txtNama.TabIndex = 1;
            txtNama.TextChanged += TxtNama_TextChanged;
            //
            // lblProyek
            //
            lblProyek.Anchor = AnchorStyles.Left;
            lblProyek.AutoSize = true;
            lblProyek.Margin = new Padding(0, 8, 8, 0);
            lblProyek.Name = "lblProyek";
            lblProyek.Size = new Size(44, 15);
            lblProyek.TabIndex = 2;
            lblProyek.Text = "Proyek";
            //
            // cmbProyek
            //
            cmbProyek.Dock = DockStyle.Fill;
            cmbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProyek.Margin = new Padding(0, 5, 0, 5);
            cmbProyek.Name = "cmbProyek";
            cmbProyek.Size = new Size(856, 23);
            cmbProyek.TabIndex = 3;
            //
            // lblStatus
            //
            lblStatus.Anchor = AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Margin = new Padding(0, 8, 8, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(87, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status Kontrak";
            //
            // cmbStatus
            //
            cmbStatus.Dock = DockStyle.Fill;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Fulltime", "Freelance" });
            cmbStatus.Margin = new Padding(0, 5, 0, 5);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.SelectedIndex = 0;
            cmbStatus.Size = new Size(856, 23);
            cmbStatus.TabIndex = 5;
            //
            // grupKinerja
            //
            grupKinerja.AutoSize = true;
            grupKinerja.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grupKinerja.Controls.Add(tabelKinerja);
            grupKinerja.Dock = DockStyle.Top;
            grupKinerja.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grupKinerja.ForeColor = Color.FromArgb(30, 41, 59);
            grupKinerja.Location = new Point(18, 248);
            grupKinerja.Margin = new Padding(0, 0, 0, 10);
            grupKinerja.Name = "grupKinerja";
            grupKinerja.Padding = new Padding(10, 6, 10, 10);
            grupKinerja.Size = new Size(884, 106);
            grupKinerja.TabIndex = 2;
            grupKinerja.TabStop = false;
            grupKinerja.Text = "Data Kinerja";
            //
            // tabelKinerja
            //
            tabelKinerja.AutoSize = true;
            tabelKinerja.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tabelKinerja.ColumnCount = 2;
            tabelKinerja.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tabelKinerja.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tabelKinerja.Controls.Add(lblFitur, 0, 0);
            tabelKinerja.Controls.Add(numFitur, 1, 0);
            tabelKinerja.Controls.Add(lblBug, 0, 1);
            tabelKinerja.Controls.Add(numBug, 1, 1);
            tabelKinerja.Dock = DockStyle.Top;
            tabelKinerja.Font = new Font("Segoe UI", 9F);
            tabelKinerja.Location = new Point(10, 22);
            tabelKinerja.Name = "tabelKinerja";
            tabelKinerja.RowCount = 2;
            tabelKinerja.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabelKinerja.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tabelKinerja.Size = new Size(864, 74);
            tabelKinerja.TabIndex = 0;
            //
            // lblFitur
            //
            lblFitur.Anchor = AnchorStyles.Left;
            lblFitur.AutoSize = true;
            lblFitur.Margin = new Padding(0, 8, 8, 0);
            lblFitur.Name = "lblFitur";
            lblFitur.Size = new Size(88, 15);
            lblFitur.TabIndex = 0;
            lblFitur.Text = "Fitur Selesai";
            //
            // numFitur
            //
            numFitur.DecimalPlaces = 0;
            numFitur.Dock = DockStyle.Fill;
            numFitur.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numFitur.Margin = new Padding(0, 5, 0, 5);
            numFitur.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numFitur.Name = "numFitur";
            numFitur.Size = new Size(856, 23);
            numFitur.TabIndex = 1;
            numFitur.ThousandsSeparator = true;
            //
            // lblBug
            //
            lblBug.Anchor = AnchorStyles.Left;
            lblBug.AutoSize = true;
            lblBug.Margin = new Padding(0, 8, 8, 0);
            lblBug.Name = "lblBug";
            lblBug.Size = new Size(72, 15);
            lblBug.TabIndex = 2;
            lblBug.Text = "Jumlah Bug";
            //
            // numBug
            //
            numBug.DecimalPlaces = 0;
            numBug.Dock = DockStyle.Fill;
            numBug.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            numBug.Margin = new Padding(0, 5, 0, 5);
            numBug.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numBug.Name = "numBug";
            numBug.Size = new Size(856, 23);
            numBug.TabIndex = 3;
            numBug.ThousandsSeparator = true;
            //
            // flowTombol
            //
            flowTombol.Anchor = AnchorStyles.None;
            flowTombol.AutoSize = true;
            flowTombol.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowTombol.Controls.Add(btnSimpan);
            flowTombol.Controls.Add(btnUbah);
            flowTombol.Controls.Add(btnHapus);
            flowTombol.FlowDirection = FlowDirection.LeftToRight;
            flowTombol.Location = new Point(238, 364);
            flowTombol.Margin = new Padding(0, 0, 0, 12);
            flowTombol.Name = "flowTombol";
            flowTombol.Size = new Size(444, 38);
            flowTombol.TabIndex = 3;
            flowTombol.WrapContents = false;
            //
            // btnSimpan
            //
            btnSimpan.BackColor = Color.FromArgb(22, 163, 74);
            btnSimpan.Cursor = Cursors.Hand;
            btnSimpan.FlatAppearance.BorderSize = 0;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Margin = new Padding(6, 0, 6, 0);
            btnSimpan.MinimumSize = new Size(140, 38);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(140, 38);
            btnSimpan.TabIndex = 0;
            btnSimpan.Text = "Insert";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += BtnSimpan_Click;
            //
            // btnUbah
            //
            btnUbah.BackColor = Color.FromArgb(37, 99, 235);
            btnUbah.Cursor = Cursors.Hand;
            btnUbah.FlatAppearance.BorderSize = 0;
            btnUbah.FlatStyle = FlatStyle.Flat;
            btnUbah.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUbah.ForeColor = Color.White;
            btnUbah.Margin = new Padding(6, 0, 6, 0);
            btnUbah.MinimumSize = new Size(140, 38);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(140, 38);
            btnUbah.TabIndex = 1;
            btnUbah.Text = "Update";
            btnUbah.UseVisualStyleBackColor = false;
            btnUbah.Click += BtnUbah_Click;
            //
            // btnHapus
            //
            btnHapus.BackColor = Color.FromArgb(220, 38, 38);
            btnHapus.Cursor = Cursors.Hand;
            btnHapus.FlatAppearance.BorderSize = 0;
            btnHapus.FlatStyle = FlatStyle.Flat;
            btnHapus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHapus.ForeColor = Color.White;
            btnHapus.Margin = new Padding(6, 0, 6, 0);
            btnHapus.MinimumSize = new Size(140, 38);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(140, 38);
            btnHapus.TabIndex = 2;
            btnHapus.Text = "Delete";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += BtnHapus_Click;
            //
            // grupDaftar
            //
            grupDaftar.Controls.Add(gridDeveloper);
            grupDaftar.Controls.Add(panelTotal);
            grupDaftar.Dock = DockStyle.Fill;
            grupDaftar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grupDaftar.ForeColor = Color.FromArgb(30, 41, 59);
            grupDaftar.Location = new Point(18, 414);
            grupDaftar.Margin = new Padding(0);
            grupDaftar.Name = "grupDaftar";
            grupDaftar.Padding = new Padding(10, 6, 10, 10);
            grupDaftar.Size = new Size(884, 326);
            grupDaftar.TabIndex = 4;
            grupDaftar.TabStop = false;
            grupDaftar.Text = "Daftar Performa Tim";
            //
            // gridDeveloper
            //
            gridDeveloper.AllowUserToAddRows = false;
            gridDeveloper.AllowUserToDeleteRows = false;
            gridDeveloper.AllowUserToResizeRows = false;
            gridDeveloper.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            gridDeveloper.AutoGenerateColumns = false;
            gridDeveloper.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDeveloper.BackgroundColor = Color.White;
            gridDeveloper.BorderStyle = BorderStyle.None;
            gridDeveloper.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            gridDeveloper.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gridDeveloper.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridDeveloper.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            gridDeveloper.ColumnHeadersHeight = 36;
            gridDeveloper.Columns.AddRange(new DataGridViewColumn[] { colNamaDev, colStatus, colProyek, colFitur, colBug, colSkor });
            gridDeveloper.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            gridDeveloper.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            gridDeveloper.Dock = DockStyle.Fill;
            gridDeveloper.EnableHeadersVisualStyles = false;
            gridDeveloper.Font = new Font("Segoe UI", 9F);
            gridDeveloper.Location = new Point(10, 22);
            gridDeveloper.MultiSelect = false;
            gridDeveloper.Name = "gridDeveloper";
            gridDeveloper.ReadOnly = true;
            gridDeveloper.RowHeadersVisible = false;
            gridDeveloper.RowTemplate.Height = 28;
            gridDeveloper.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDeveloper.Size = new Size(864, 260);
            gridDeveloper.TabIndex = 0;
            gridDeveloper.SelectionChanged += GridDeveloper_SelectionChanged;
            //
            // colNamaDev
            //
            colNamaDev.DataPropertyName = "Nama";
            colNamaDev.FillWeight = 150F;
            colNamaDev.HeaderText = "Nama Dev";
            colNamaDev.Name = "colNamaDev";
            colNamaDev.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colStatus
            //
            colStatus.DataPropertyName = "StatusKontrak";
            colStatus.FillWeight = 105F;
            colStatus.HeaderText = "Status Kontrak";
            colStatus.Name = "colStatus";
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colProyek
            //
            colProyek.DataPropertyName = "NamaProyek";
            colProyek.FillWeight = 150F;
            colProyek.HeaderText = "Nama Proyek";
            colProyek.Name = "colProyek";
            colProyek.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colFitur
            //
            colFitur.DataPropertyName = "FiturDiselesaikan";
            colFitur.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colFitur.DefaultCellStyle.Format = "N0";
            colFitur.FillWeight = 95F;
            colFitur.HeaderText = "Fitur";
            colFitur.Name = "colFitur";
            colFitur.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colBug
            //
            colBug.DataPropertyName = "JumlahBug";
            colBug.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBug.DefaultCellStyle.Format = "N0";
            colBug.FillWeight = 80F;
            colBug.HeaderText = "Bug";
            colBug.Name = "colBug";
            colBug.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colSkor
            //
            colSkor.DataPropertyName = "SkorPerforma";
            colSkor.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSkor.DefaultCellStyle.Format = "N0";
            colSkor.FillWeight = 90F;
            colSkor.HeaderText = "Skor Performa";
            colSkor.Name = "colSkor";
            colSkor.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // panelTotal
            //
            panelTotal.BackColor = Color.White;
            panelTotal.Controls.Add(lblTotal);
            panelTotal.Dock = DockStyle.Bottom;
            panelTotal.Location = new Point(10, 282);
            panelTotal.Name = "panelTotal";
            panelTotal.Padding = new Padding(4, 0, 4, 0);
            panelTotal.Size = new Size(864, 34);
            panelTotal.TabIndex = 1;
            //
            // lblTotal
            //
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(30, 41, 59);
            lblTotal.Location = new Point(4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(856, 34);
            lblTotal.TabIndex = 0;
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            //
            // panelFooter
            //
            panelFooter.Controls.Add(lblStatusDb);
            panelFooter.Controls.Add(btnMuatUlang);
            panelFooter.Dock = DockStyle.Fill;
            panelFooter.Location = new Point(18, 748);
            panelFooter.Margin = new Padding(0, 6, 0, 0);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(884, 24);
            panelFooter.TabIndex = 5;
            //
            // lblStatusDb
            //
            lblStatusDb.AutoSize = true;
            lblStatusDb.Dock = DockStyle.Left;
            lblStatusDb.Font = new Font("Segoe UI", 8.5F);
            lblStatusDb.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatusDb.Location = new Point(0, 0);
            lblStatusDb.Name = "lblStatusDb";
            lblStatusDb.Size = new Size(88, 24);
            lblStatusDb.TabIndex = 0;
            lblStatusDb.Text = "Menghubungkan...";
            lblStatusDb.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnMuatUlang
            //
            btnMuatUlang.BackColor = Color.White;
            btnMuatUlang.Cursor = Cursors.Hand;
            btnMuatUlang.Dock = DockStyle.Right;
            btnMuatUlang.FlatStyle = FlatStyle.Flat;
            btnMuatUlang.Font = new Font("Segoe UI", 8.5F);
            btnMuatUlang.ForeColor = Color.FromArgb(51, 65, 85);
            btnMuatUlang.Location = new Point(792, 0);
            btnMuatUlang.Name = "btnMuatUlang";
            btnMuatUlang.Size = new Size(92, 24);
            btnMuatUlang.TabIndex = 1;
            btnMuatUlang.Text = "Muat Ulang";
            btnMuatUlang.UseVisualStyleBackColor = false;
            btnMuatUlang.Click += BtnMuatUlang_Click;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(920, 780);
            Controls.Add(layoutUtama);
            MinimumSize = new Size(860, 720);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DevTrack - Developer Team Performance Tracker";
            layoutUtama.ResumeLayout(false);
            layoutUtama.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            tabelHeader.ResumeLayout(false);
            tabelHeader.PerformLayout();
            grupDeveloper.ResumeLayout(false);
            grupDeveloper.PerformLayout();
            tabelDeveloper.ResumeLayout(false);
            tabelDeveloper.PerformLayout();
            grupKinerja.ResumeLayout(false);
            grupKinerja.PerformLayout();
            tabelKinerja.ResumeLayout(false);
            tabelKinerja.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numFitur).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBug).EndInit();
            flowTombol.ResumeLayout(false);
            flowTombol.PerformLayout();
            grupDaftar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridDeveloper).EndInit();
            panelTotal.ResumeLayout(false);
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layoutUtama;
        private Panel panelHeader;
        private TableLayoutPanel tabelHeader;
        private Label lblJudul;
        private Label lblSubjudul;
        private GroupBox grupDeveloper;
        private TableLayoutPanel tabelDeveloper;
        private Label lblNama;
        private TextBox txtNama;
        private Label lblProyek;
        private ComboBox cmbProyek;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private GroupBox grupKinerja;
        private TableLayoutPanel tabelKinerja;
        private Label lblFitur;
        private NumericUpDown numFitur;
        private Label lblBug;
        private NumericUpDown numBug;
        private FlowLayoutPanel flowTombol;
        private Button btnSimpan;
        private Button btnUbah;
        private Button btnHapus;
        private GroupBox grupDaftar;
        private DataGridView gridDeveloper;
        private DataGridViewTextBoxColumn colNamaDev;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colProyek;
        private DataGridViewTextBoxColumn colFitur;
        private DataGridViewTextBoxColumn colBug;
        private DataGridViewTextBoxColumn colSkor;
        private Panel panelTotal;
        private Label lblTotal;
        private Panel panelFooter;
        private Label lblStatusDb;
        private Button btnMuatUlang;
    }
}
