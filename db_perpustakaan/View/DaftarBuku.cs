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
    public partial class DaftarBuku : Form
    {

        private string nimUser;
        private string namaUser;

        DataBukuController bukuController;

        public DaftarBuku(string nim, string nama)
        {
            InitializeComponent();
            nimUser = nim;
            namaUser = nama;

            bukuController = new DataBukuController();
        }

       

        void LoadTable()
        {
            dgvData.DataSource = bukuController.GetAllBuku();
            dgvData.RowTemplate.Height = 120;

            if (dgvData.Columns["cover"] is DataGridViewImageColumn imgCol)
            {
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            }
        }

        private void btnPinjam_Click(object sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih buku terlebih dahulu.", "Peringatan");
                return;
            }

            var row = dgvData.SelectedRows[0];

            string idBuku = row.Cells["buku_id"].Value.ToString();
            string judul = row.Cells["judul"].Value.ToString();
            string penulis = row.Cells["penulis"].Value.ToString();

            DateTime tPinjam = DateTime.Today;
            DateTime tKembali = DateTime.Today.AddDays(7);

           
            PinjamBuku pb = new PinjamBuku(
                idBuku,
                judul,
                penulis,
                namaUser,
                nimUser,
                tPinjam,
                tKembali
            );

            pb.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TentangUser about = new TentangUser(nimUser, namaUser);
            about.Show();
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvData.DataSource = bukuController.Search(txtSearch.Text);

        }

        private void DaftarBuku_Load(object sender, EventArgs e)
        {
            LoadTable();
        }
    }
}
