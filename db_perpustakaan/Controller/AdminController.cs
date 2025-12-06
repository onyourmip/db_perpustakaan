using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using db_perpustakaan.Model;
using MySqlConnector;

namespace db_perpustakaan.Controller
{
    internal class AdminController : Model.Connection
    {
        public bool LoginAdmin(string username, string password)
        {
            MySqlConnection koneksi = GetConn();

            try
            {
                string query = "SELECT * FROM admin WHERE username=@usr AND password=@pass";

                MySqlCommand cmd = new MySqlCommand(query, koneksi);
                cmd.Parameters.AddWithValue("@usr", username);
                cmd.Parameters.AddWithValue("@pass", password);

                MySqlDataReader dr = cmd.ExecuteReader();

                bool hasil = dr.Read();    

                koneksi.Close();           

                return hasil;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Login: " + ex.Message);
                koneksi.Close();
                return false;
            }
        }
    }
}
