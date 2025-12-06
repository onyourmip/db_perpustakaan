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
    public partial class LoginAdmin : Form
    {
        ValidasiController validasi;
        public LoginAdmin()
        {
            InitializeComponent();
            validasi = new ValidasiController();
        }

        private void buttonMasuk_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();


            if (username == "Admin123" && password == "Admin123")
            {
                MessageBox.Show("Login berhasil!", "Sukses");

                KelolaData kelola = new KelolaData();
                kelola.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username atau Password salah!", "Gagal");
            }

        }

        private void buttonKembali_Click(object sender, EventArgs e)
        {
            Masuk masuk = new Masuk();
            masuk.Show();
            this.Close();
        }
    }
}
