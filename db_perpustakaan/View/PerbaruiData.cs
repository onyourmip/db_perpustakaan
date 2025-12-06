using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using db_perpustakaan.Controller;

namespace db_perpustakaan.View
{
    public partial class PerbaruiData : Form
    {
        DataBukuController bukuController;
        ValidasiController validasi;
        public PerbaruiData()
        {
            InitializeComponent();
            bukuController = new DataBukuController();
            validasi = new ValidasiController();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            KelolaData kelola = new KelolaData();
            kelola.Show();
            this.Hide();

        }

        private void btnUpload_Click(object sender, EventArgs e)
        {

            OpenFileDialog opf = new OpenFileDialog();
            opf.Filter = "Image File (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";

            if (opf.ShowDialog() == DialogResult.OK)
            {
                pictureBox.Image = Image.FromFile(opf.FileName);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!validasi.ValidateIdBuku(txtId.Text)) return;
            if (!validasi.ValidateJudul(txtJudul.Text)) return;
            if (!validasi.ValidatePenulis(txtPenulis.Text)) return;
            if (!validasi.ValidatePenerbit(txtPenerbit.Text)) return;
            if (!validasi.ValidateTahun(txtTahun.Text)) return;
            if (!validasi.ValidateJumlah(txtJumlah.Text)) return;

            byte[] coverBytes = null;
            if (pictureBox.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pictureBox.Image.Save(ms, pictureBox.Image.RawFormat);
                    coverBytes = ms.ToArray();
                }
            }

            bool sukses = bukuController.UpdateBuku(
                Convert.ToInt32(txtId.Text),
                txtJudul.Text,
                txtPenulis.Text,
                txtPenerbit.Text,
                Convert.ToInt32(txtTahun.Text),
                Convert.ToInt32(txtJumlah.Text),
                coverBytes
            );

            if (sukses)
            {
                MessageBox.Show("Data buku berhasil diperbarui!");
                KelolaData k = new KelolaData();
                k.Show();
                this.Hide();
            }
        }
    }
}
