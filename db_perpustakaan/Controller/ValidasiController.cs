using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace db_perpustakaan.Controller
{
    internal class ValidasiController
    {
        // 1. Validasi Username (8 huruf, tanpa karakter aneh)
        public bool ValidateUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Username tidak boleh kosong!");
                return false;
            }

            if (!Regex.IsMatch(username, @"^[A-Za-z]{8}$"))
            {
                MessageBox.Show("Username harus 8 huruf tanpa angka dan simbol!");
                return false;
            }

            return true;
        }


        // 2. Validasi Password (aturan umum: min 6 char, wajib huruf dan angka)
        public bool ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Password tidak boleh kosong!");
                return false;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password minimal 6 karakter!");
                return false;
            }

            if (!Regex.IsMatch(password, @"^(?=.*[A-Za-z])(?=.*\d).+$"))
            {
                MessageBox.Show("Password harus mengandung huruf dan angka!");
                return false;
            }

            return true;
        }


        // 3. Validasi Nama (huruf + spasi saja)
        public bool ValidateNama(string nama)
        {
            if (string.IsNullOrWhiteSpace(nama))
            {
                MessageBox.Show("Nama tidak boleh kosong!");
                return false;
            }

            if (!Regex.IsMatch(nama, @"^[A-Za-z\s]+$"))
            {
                MessageBox.Show("Nama hanya boleh berisi huruf dan spasi!");
                return false;
            }

            return true;
        }


        // 4. Validasi NIM (12 angka tepat)
        public bool ValidateNIM(string nim)
        {
            if (!Regex.IsMatch(nim, @"^\d{12}$"))
            {
                MessageBox.Show("NIM harus 12 digit angka!");
                return false;
            }

            return true;
        }


        // 5. Validasi ID Buku (8 angka)
        public bool ValidateIdBuku(string id)
        {
            if (!Regex.IsMatch(id, @"^\d{8}$"))
            {
                MessageBox.Show("ID Buku harus 8 angka!");
                return false;
            }

            return true;
        }


        // 6. Validasi Judul (max 50 char, huruf + angka + spasi)
        public bool ValidateJudul(string judul)
        {
            if (string.IsNullOrWhiteSpace(judul))
            {
                MessageBox.Show("Judul tidak boleh kosong!");
                return false;
            }

            if (judul.Length > 50)
            {
                MessageBox.Show("Judul maksimal 50 karakter!");
                return false;
            }

            if (!Regex.IsMatch(judul, @"^[A-Za-z0-9\s]+$"))
            {
                MessageBox.Show("Judul hanya boleh huruf, angka, dan spasi!");
                return false;
            }

            return true;
        }


        // 7. Validasi Penulis (sama seperti nama)
        public bool ValidatePenulis(string penulis)
        {
            if (!Regex.IsMatch(penulis, @"^[A-Za-z\s]+$"))
            {
                MessageBox.Show("Penulis hanya boleh huruf dan spasi!");
                return false;
            }

            return true;
        }


        // 8. Validasi Penerbit (max 50 huruf saja)
        public bool ValidatePenerbit(string penerbit)
        {
            if (string.IsNullOrWhiteSpace(penerbit))
            {
                MessageBox.Show("Penerbit tidak boleh kosong!");
                return false;
            }

            if (penerbit.Length > 50)
            {
                MessageBox.Show("Penerbit maksimal 50 huruf!");
                return false;
            }

            if (!Regex.IsMatch(penerbit, @"^[A-Za-z\s]+$"))
            {
                MessageBox.Show("Penerbit hanya boleh berisi huruf dan spasi!");
                return false;
            }

            return true;
        }


        // 9. Validasi Tahun Terbit (4 angka)
        public bool ValidateTahun(string tahun)
        {
            if (!Regex.IsMatch(tahun, @"^\d{4}$"))
            {
                MessageBox.Show("Tahun terbit harus 4 angka!");
                return false;
            }

            return true;
        }


        // 10. Validasi Jumlah Buku (angka saja)
        public bool ValidateJumlah(string jumlah)
        {
            if (!Regex.IsMatch(jumlah, @"^\d+$"))
            {
                MessageBox.Show("Jumlah hanya boleh angka!");
                return false;
            }

            return true;
        }
    }
}
