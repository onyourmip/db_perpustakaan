using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;
using db_perpustakaan.Model;
using db_perpustakaan.Controller;

namespace db_perpustakaan.View
{
    public partial class TentangUser : Form
    {
        private string _nimUser;
        private string _namaUser;

        private Connection conn = new Connection();
        private PeminjamanController peminjamanController = new PeminjamanController();

        public TentangUser(string nimUser, string namaUser)
        {
            InitializeComponent();
            _nimUser = nimUser;
            _namaUser = namaUser;

            LoadDataUser();
            LoadDataPeminjamanUser();
        }

     
        private void LoadDataUser()
        {
            try
            {
                using (var koneksi = conn.GetConn())
                {
                    koneksi.Open();

                    string query = "SELECT nama, nim, fakultas, prodi FROM users WHERE nim = @nim";

                    using (var cmd = new MySqlCommand(query, koneksi))
                    {
                        cmd.Parameters.AddWithValue("@nim", _nimUser);
                        using (var dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtNama.Text = dr["nama"].ToString();
                                txtNim.Text = dr["nim"].ToString();
                                txtFakultas.Text = dr["fakultas"].ToString();
                                txtProdi.Text = dr["prodi"].ToString();
                            }
                        }
                    }
                }

                txtNama.Enabled = false;
                txtNim.Enabled = false;
                txtFakultas.Enabled = false;
                txtProdi.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error load data user: " + ex.Message);
            }
        }

        private void LoadDataPeminjamanUser()
        {
            try
            {
                using (var koneksi = conn.GetConn())
                {
                    koneksi.Open();

                    string query = @"
                SELECT p.pinjam_id, b.judul AS 'Judul Buku', b.penulis AS 'Penulis',
                p.tanggal_pinjam AS 'Tanggal Pinjam', p.tanggal_kembali AS 'Tanggal Kembali'
                FROM peminjaman p
                JOIN buku b ON p.buku_id = b.buku_id
                WHERE p.nim = @nim AND p.status = 'dipinjam'";

                    using (var cmd = new MySqlCommand(query, koneksi))
                    {
                        cmd.Parameters.AddWithValue("@nim", _nimUser);

                        using (var da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvDataPeminjaman.DataSource = dt;
                        }
                    }
                }

                if (dgvDataPeminjaman.Columns.Contains("pinjam_id"))
                {
                    dgvDataPeminjaman.Columns["pinjam_id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error load data peminjaman: " + ex.Message);
            }
        }

        private void btnPengembalian_Click(object sender, EventArgs e)
        {
            if (dgvDataPeminjaman.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih buku yang ingin dikembalikan!");
                return;
            }

            string pinjamId =
                dgvDataPeminjaman.SelectedRows[0].Cells["pinjam_id"].Value.ToString();

            bool sukses = peminjamanController.KembalikanBuku(pinjamId);

            if (sukses)
            {
                MessageBox.Show("Buku berhasil dikembalikan 😊");
                LoadDataPeminjamanUser();
            }
            else
            {
                MessageBox.Show("Gagal mengembalikan buku!");
            }
        }

       
        private void btnBack_Click(object sender, EventArgs e)
        {
            DaftarBuku daftarBuku = new DaftarBuku(_nimUser, _namaUser);
            daftarBuku.Show();
            this.Close();
        }

        private void TentangUser_Load(object sender, EventArgs e)
        {
        }
    }
}
