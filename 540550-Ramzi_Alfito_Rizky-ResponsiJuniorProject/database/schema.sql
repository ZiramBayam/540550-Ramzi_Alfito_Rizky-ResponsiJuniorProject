-- Hapus tabel lama (urutan penting: anak dulu, baru induk, karena foreign key)
DROP TABLE IF EXISTS developer_proyek;
DROP TABLE IF EXISTS developer;
DROP TABLE IF EXISTS proyek;

CREATE TABLE proyek (
    id_proyek    SERIAL PRIMARY KEY,
    nama_proyek  VARCHAR(100) NOT NULL,
    client       VARCHAR(100) NOT NULL,
    budget       NUMERIC(15,2) NOT NULL DEFAULT 0 CHECK (budget >= 0)
);

CREATE TABLE developer (
    id_dev          SERIAL PRIMARY KEY,
    id_proyek       INT NOT NULL REFERENCES proyek(id_proyek) ON DELETE CASCADE,
    nama_dev        VARCHAR(100) NOT NULL,
    status_kontrak  VARCHAR(10) NOT NULL CHECK (status_kontrak IN ('fulltime', 'freelance')),
    fitur_selsai    INT NOT NULL DEFAULT 0 CHECK (fitur_selsai >= 0),
    jumlah_bug      INT NOT NULL DEFAULT 0 CHECK (jumlah_bug >= 0)
);

-- Mempercepat join/filter developer berdasarkan proyek
CREATE INDEX idx_developer_id_proyek ON developer(id_proyek);
