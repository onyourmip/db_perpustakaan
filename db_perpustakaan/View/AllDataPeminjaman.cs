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
    public partial class AllDataPeminjaman : Form
    {
        PeminjamanController peminjaman = new PeminjamanController();
        public AllDataPeminjaman()
        {
            InitializeComponent();
            LoadPeminjaman();
        }


        private void LoadPeminjaman()
        {
            dgvData.DataSource = peminjaman.GetAll();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvData.DataSource = peminjaman.Search(txtSearch.Text);

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            KelolaData data = new KelolaData();
            data.Show();
            this.Close();
        }
    }
}
