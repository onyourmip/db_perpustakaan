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
using db_perpustakaan.View;

namespace db_perpustakaan
{
    public partial class Masuk : Form
    {
        UserController userController = new UserController();

        public Masuk()
        {
            InitializeComponent();
        }

        private void buttonMasuk_Click(object sender, EventArgs e)
        {
            string nim = txtNim.Text;
            string password = txtPassword.Text;

            if (nim == "" || password == "")
            {
                MessageBox.Show("NIM dan Password harus diisi!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!userController.CekNIM(nim))
            {
                MessageBox.Show("NIM belum terdaftar! Silakan daftar terlebih dahulu.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string namaUser = userController.GetNamaByNIM(nim); 

            if (userController.Login(nim, password))
            {
                MessageBox.Show("Login Berhasil!", "Success");

                DaftarBuku home = new DaftarBuku(nim, namaUser);
                home.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Password salah!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void buttonDaftar_Click(object sender, EventArgs e)
        {

            Daftar daftar = new Daftar();
            daftar.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoginAdmin loginadmin = new LoginAdmin();
            loginadmin.Show();
            this.Hide();
        }
    }
}
