using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
using System.Windows.Forms;

namespace db_perpustakaan.Controller
{
    internal class DataBukuController : Model.Connection
    {
        public DataTable GetAllBuku()
        {
            DataTable data = new DataTable();
            MySqlConnection conn = GetConn();

            try
            {
                string query = "SELECT * FROM buku";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(data);
            }
            finally
            {
                conn.Close();
            }

            return data;
        }

        public bool AddBuku(int id, string judul, string penulis, string penerbit,
                    int tahun, int jumlah, byte[] cover)
        {
            MySqlConnection conn = GetConn();
            try
            {
                conn.Open(); 

                string query = @"INSERT INTO buku 
        (buku_id, judul, penulis, penerbit, tahun_terbit, jumlah, cover)
        VALUES (@id, @j, @p, @pe, @t, @jm, @c)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@j", judul);
                cmd.Parameters.AddWithValue("@p", penulis);
                cmd.Parameters.AddWithValue("@pe", penerbit);
                cmd.Parameters.AddWithValue("@t", tahun);
                cmd.Parameters.AddWithValue("@jm", jumlah);
                cmd.Parameters.AddWithValue("@c", cover);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally
            {
                conn.Close();
            }
        }


        public bool UpdateBuku(int id, string judul, string penulis, string penerbit,
                       int tahun, int jumlah, byte[] cover)
        {
            MySqlConnection conn = GetConn();
            try
            {
                conn.Open(); 

                string query = @"UPDATE buku SET 
        judul=@j, penulis=@p, penerbit=@pe, 
        tahun_terbit=@t, jumlah=@jm, cover=@c
        WHERE buku_id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@j", judul);
                cmd.Parameters.AddWithValue("@p", penulis);
                cmd.Parameters.AddWithValue("@pe", penerbit);
                cmd.Parameters.AddWithValue("@t", tahun);
                cmd.Parameters.AddWithValue("@jm", jumlah);
                cmd.Parameters.AddWithValue("@c", cover);

                cmd.ExecuteNonQuery();
                return true;
            }
            finally
            {
                conn.Close();
            }
        }


        public bool DeleteBuku(int id)
        {
            using (MySqlConnection conn = GetConn())
            {
                try
                {
                    conn.Open();

                    string query = "DELETE FROM buku WHERE buku_id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return false;
                }
            }
        }

        public DataTable Search(string keyword)
        {
            DataTable data = new DataTable();
            MySqlConnection conn = GetConn();

            try
            {
                string query = @"SELECT * FROM buku 
                WHERE CAST(buku_id AS CHAR) LIKE @key
                OR judul LIKE @key 
                OR penulis LIKE @key 
                OR penerbit LIKE @key";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(data);
            }
            finally
            {
                conn.Close();
            }

            return data;
        }

    }
}
