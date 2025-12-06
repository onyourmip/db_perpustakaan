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
    public partial class KelolaData : Form
    {
        DataBukuController bukuController;
        public KelolaData()
        {
            InitializeComponent();
            bukuController = new DataBukuController();
        }

        void LoadTable()
        {
            dgvData.DataSource = bukuController.GetAllBuku();
            dgvData.RowTemplate.Height = 120;

            DataGridViewImageColumn imgCol = (DataGridViewImageColumn)dgvData.Columns["cover"];
            imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
        }

        private void KelolaData_Load(object sender, EventArgs e)
        {
            LoadTable();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            TambahData tambah = new TambahData();
            tambah.Show();
            this.Hide();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            PerbaruiData p = new PerbaruiData();

            p.txtId.Text = dgvData.CurrentRow.Cells["buku_id"].Value.ToString();
            p.txtJudul.Text = dgvData.CurrentRow.Cells["judul"].Value.ToString();
            p.txtPenulis.Text = dgvData.CurrentRow.Cells["penulis"].Value.ToString();
            p.txtTahun.Text = dgvData.CurrentRow.Cells["tahun_terbit"].Value.ToString();
            p.txtPenerbit.Text = dgvData.CurrentRow.Cells["penerbit"].Value.ToString();
            p.txtJumlah.Text = dgvData.CurrentRow.Cells["jumlah"].Value.ToString();

            if (dgvData.CurrentRow.Cells["cover"].Value != DBNull.Value)
            {
                byte[] img = (byte[])dgvData.CurrentRow.Cells["cover"].Value;
                using (MemoryStream ms = new MemoryStream(img))
                {
                    p.pictureBox.Image = Image.FromStream(ms);
                }
            }

            p.Show();
            this.Hide();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvData.CurrentRow.Cells["buku_id"].Value);
            bukuController.DeleteBuku(id);
            LoadTable();
        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            dgvData.DataSource = bukuController.Search(txtSearch.Text);

        }

        private void btnDataPeminjaman_Click(object sender, EventArgs e)
        {
            AllDataPeminjaman data = new AllDataPeminjaman();
            data.Show();
            this.Close();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
