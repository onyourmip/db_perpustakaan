using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using db_perpustakaan.Model;
using MySqlConnector;
using System.Windows.Forms;

namespace db_perpustakaan.Controller
{
    internal class UserController : Model.Connection
    {
        public bool CekNIM(string nim)
        {
            try
            {
                using (var conn = GetConn())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM users WHERE nim=@nim";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nim", nim);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }


        public bool Login(string nim, string password)
        {
            using (var conn = GetConn())
            {
                conn.Open();
                string query = "SELECT * FROM users WHERE nim=@nim AND password=@password";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nim", nim);
                    cmd.Parameters.AddWithValue("@password", password);

                    var dr = cmd.ExecuteReader();
                    return dr.HasRows;
                }
            }
        }


        public void InsertUser(string nim, string nama, string fakultas,
                               string prodi, string alamat, string password)
        {
            using (var conn = GetConn())
            {
                conn.Open();

                string query = @"INSERT INTO users 
        (nim, nama, fakultas, prodi, alamat, password)
        VALUES (@nim, @nama, @fakultas, @prodi, @alamat, @password)";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nim", nim);
                    cmd.Parameters.AddWithValue("@nama", nama);
                    cmd.Parameters.AddWithValue("@fakultas", fakultas);
                    cmd.Parameters.AddWithValue("@prodi", prodi);
                    cmd.Parameters.AddWithValue("@alamat", alamat);
                    cmd.Parameters.AddWithValue("@password", password);

                    cmd.ExecuteNonQuery();
                }
            }
        }


        public string GetNamaByNIM(string nim)
        {
            try
            {
                using (var conn = GetConn())
                {
                    conn.Open();
                    string query = "SELECT nama FROM users WHERE nim=@nim LIMIT 1";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nim", nim);
                        var result = cmd.ExecuteScalar();
                        return result?.ToString() ?? "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error mengambil nama: " + ex.Message);
                return "";
            }
        }




    }
}
