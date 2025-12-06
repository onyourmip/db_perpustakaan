using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using db_perpustakaan.Model;
using MySqlConnector;

namespace db_perpustakaan.Controller
{
    internal class PeminjamanController : Model.Connection
    {



        // ============================
        // GET ALL
        // ============================
        public DataTable GetAll()
        {
            DataTable data = new DataTable();

            try
            {
                Connection koneksi = new Connection();
                MySqlConnection conn = koneksi.GetConn();

                string query = "SELECT * FROM peminjaman";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                da.Fill(data);
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error GetAll: " + ex.Message);
            }

            return data;
        }




        // ============================
        // GET BY USER
        // ============================
        public DataTable GetByUser(string nim)
            {
                DataTable data = new DataTable();

                using (MySqlConnection conn = GetConn())
                {
                    conn.Open();

                    string query = @"
                    SELECT 
                        p.pinjam_id,
                        b.judul AS judul_buku,
                        p.tanggal_pinjam,
                        p.tanggal_kembali,
                        p.status
                    FROM peminjaman p
                    JOIN buku b ON p.buku_id = b.buku_id
                    WHERE p.nim = @nim
                    ORDER BY p.pinjam_id DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nim", nim);

                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(data);
                    }
                }

                return data;
            }

            // ============================
            // CEK SUDAH PINJAM
            // ============================
            public int CekSudahPinjam(string nim, string bukuId)
            {
                using (MySqlConnection conn = GetConn())
                {
                    conn.Open();

                    string q = @"SELECT COUNT(*) 
                             FROM peminjaman 
                             WHERE nim=@nim AND buku_id=@buku AND status='dipinjam'";

                    using (MySqlCommand cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@nim", nim);
                        cmd.Parameters.AddWithValue("@buku", bukuId);

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }

            // ============================
            // CEK STOK
            // ============================
            public int CekStok(string bukuId)
            {
                using (MySqlConnection conn = GetConn())
                {
                    conn.Open();

                    string q = "SELECT stok FROM buku WHERE buku_id=@id";

                    using (MySqlCommand cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", bukuId);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }

        // ============================
        // INSERT PEMINJAMAN
        // ============================
        public bool InsertPeminjaman(string nim, string bukuId, DateTime tPinjam, DateTime tKembali)
        {
            try
            {
                using (MySqlConnection conn = GetConn())
                {
                    conn.Open();

                    string q = @"INSERT INTO peminjaman 
                (nim, buku_id, tanggal_pinjam, tanggal_kembali, status)
                VALUES (@nim, @buku, @tp, @tk, 'dipinjam')";

                    using (MySqlCommand cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@nim", nim);
                        cmd.Parameters.AddWithValue("@buku", bukuId);
                        cmd.Parameters.AddWithValue("@tp", tPinjam);
                        cmd.Parameters.AddWithValue("@tk", tKembali);

                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal meminjam buku: " + ex.Message);
                return false;
            }
        }


        // ============================
        // KURANGI STOK
        // ============================
        public void KurangiStok(string bukuId)
            {
                using (MySqlConnection conn = GetConn())
                {
                    conn.Open();

                    string q = "UPDATE buku SET jumlah = jumlah - 1 WHERE buku_id=@id";

                    using (MySqlCommand cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", bukuId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            // ============================
            // TAMBAH STOK
            // ============================
            public void TambahStok(string bukuId)
            {
                using (MySqlConnection conn = GetConn())
                {
                    conn.Open();

                    string q = "UPDATE buku SET jumlah = jumlah + 1 WHERE buku_id=@id";

                    using (MySqlCommand cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", bukuId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

        // ============================
        // PINJAM BUKU
        // ============================
        public bool PinjamBuku(string nim, string idBuku, DateTime tPinjam, DateTime tKembali)
        {
            bool sukses = false;

            using (var connection = GetConn())
            {
                try
                {
                    connection.Open();

                    string query = @"INSERT INTO peminjaman 
                            (nim, buku_id, tanggal_pinjam, tanggal_kembali, status)
                            VALUES (@nim, @buku_id, @tPinjam, @tKembali, 'dipinjam')";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@nim", nim);
                        cmd.Parameters.AddWithValue("@buku_id", idBuku);
                        cmd.Parameters.AddWithValue("@tPinjam", tPinjam.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@tKembali", tKembali.ToString("yyyy-MM-dd"));

                        cmd.ExecuteNonQuery();
                    }

                    sukses = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Pinjam Buku: " + ex.Message);
                }
            }

            return sukses;
        }



        // ============================
        // KEMBALIKAN BUKU
        // ============================
        public bool KembalikanBuku(string pinjamId)
            {
                try
                {
                    string bukuId = GetBukuId(pinjamId);

                    if (bukuId == null)
                    {
                        MessageBox.Show("Data peminjaman tidak ditemukan.");
                        return false;
                    }

                    HapusPeminjaman(pinjamId);
                    TambahStok(bukuId);

                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Kembali: " + ex.Message);
                    return false;
                }
            }


            public string GetBukuId(string pinjamId)
            {
                using (MySqlConnection conn = GetConn())
                {
                    conn.Open();

                    string q = "SELECT buku_id FROM peminjaman WHERE pinjam_id=@id";

                    using (MySqlCommand cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", pinjamId);
                        return cmd.ExecuteScalar()?.ToString();
                    }
                }
            }

            public void HapusPeminjaman(string pinjamId)
            {
                using (MySqlConnection conn = GetConn())
                {
                    conn.Open();

                    string q = "DELETE FROM peminjaman WHERE pinjam_id=@id";

                    using (MySqlCommand cmd = new MySqlCommand(q, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", pinjamId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        public DataTable Search(string keyword)
        {
            DataTable data = new DataTable();

            using (MySqlConnection conn = GetConn())
            {
                conn.Open();

                string query = @"SELECT 
                        p.pinjam_id,
                        p.nim,
                        b.judul AS judul_buku,
                        p.tanggal_pinjam,
                        p.tanggal_kembali,
                        p.status
                     FROM peminjaman p
                     JOIN buku b ON p.buku_id = b.buku_id
                     WHERE p.nim LIKE @key 
                        OR b.judul LIKE @key 
                        OR p.status LIKE @key";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(data);
                }
            }

            return data;
        }


    }
}
