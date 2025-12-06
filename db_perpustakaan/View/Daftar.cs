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
    public partial class Daftar : Form
    {
        UserController userController = new UserController();

        public Daftar()
        {
            InitializeComponent();
        }

        private void buttonMasuk_Click(object sender, EventArgs e)
        {
            Masuk login = new Masuk();
            login.Show();
            this.Hide();
        }

        private void cbFakultas_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbProdi.Items.Clear();

            if (cbFakultas.Text == "FAKULTAS ILMU KOMPUTER")
            {
                cbProdi.Items.Add("D3 Manajemen Informatika");
                cbProdi.Items.Add("S1 Teknik Informatika");
            }
            else if (cbFakultas.Text == "FAKULTAS EKONOMI")
            {
                cbProdi.Items.Add("S1 Akuntansi");
                cbProdi.Items.Add("S1 Manajemen");
            }
            else if (cbFakultas.Text == "FAKULTAS TEKNIK")
            {
                cbProdi.Items.Add("S1 Teknik Industri");
            }
            else if (cbFakultas.Text == "FAKULTAS SASTRA")
            {
                cbProdi.Items.Add("D3 Bahasa Inggris");
                cbProdi.Items.Add("D3 Bahasa Jepang");
            }
        }

        private void buttonDaftar_Click(object sender, EventArgs e)
        {
            string nim = txtNim.Text;
            string nama = txtNama.Text;
            string fakultas = cbFakultas.Text;
            string prodi = cbProdi.Text;
            string alamat = txtAlamat.Text;
            string password = txtPw.Text;

            if (nim == "" || nama == "" || fakultas == "" || prodi == "" || alamat == "" || password == "")
            {
                MessageBox.Show("Semua field wajib diisi!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (userController.CekNIM(nim))
            {
                MessageBox.Show("NIM sudah terdaftar!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            userController.InsertUser(nim, nama, fakultas, prodi, alamat, password);

            Masuk login = new Masuk();
            login.Show();
            this.Hide();
        }
    }
}
