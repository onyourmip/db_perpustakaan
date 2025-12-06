using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using db_perpustakaan.Controller;

namespace db_perpustakaan.View
{
    public partial class PinjamBuku : Form
    {
        PeminjamanController peminjaman;

        private string _nimUser;
        private string _namaUser;

        public PinjamBuku()
        {
            InitializeComponent();
            peminjaman = new PeminjamanController();
        }

        public PinjamBuku(
            string idBuku,
            string judul,
            string penulis,
            string namaUser,
            string nimUser,
            DateTime tPinjam,
            DateTime tKembali
        )
        {
            InitializeComponent();
            peminjaman = new PeminjamanController();

            _nimUser = nimUser;
            _namaUser = namaUser;

            txtId.Text = idBuku;
            txtJudul.Text = judul;
            txtPenulis.Text = penulis;
            txtNama.Text = namaUser;
            txtNim.Text = nimUser;

            dateTimePickerPinjam.Value = tPinjam;
            dateTimePickerKembali.Value = tKembali;

            txtId.Enabled = false;
            txtJudul.Enabled = false;
            txtPenulis.Enabled = false;
            txtNama.Enabled = false;
            txtNim.Enabled = false;
            dateTimePickerPinjam.Enabled = false;
            dateTimePickerKembali.Enabled = false;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DaftarBuku daftarBuku = new DaftarBuku(_nimUser, _namaUser);
            daftarBuku.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string bukuId = txtId.Text;
            string nim = txtNim.Text;

            DateTime tPinjam = dateTimePickerPinjam.Value;
            DateTime tKembali = dateTimePickerKembali.Value;

            if (string.IsNullOrEmpty(bukuId) || string.IsNullOrEmpty(nim))
            {
                MessageBox.Show("Data tidak lengkap!");
                return;
            }

            bool sukses = peminjaman.PinjamBuku(
                nim,
                bukuId,
                tPinjam,
                tKembali
            );

            if (sukses)
            {
                MessageBox.Show("Berhasil meminjam buku!", "Success");

                DaftarBuku daftarBuku = new DaftarBuku(_nimUser, _namaUser);
                daftarBuku.Show();
                this.Close();
            }
        }
    }
}
