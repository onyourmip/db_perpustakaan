using MySqlConnector;

namespace db_perpustakaan.Model
{
    internal class Connection
    {
        private string connString =
            "server=localhost;user=root;password=;database=db_perpustakaan";

        public MySqlConnection GetConn()
        {
            return new MySqlConnection(connString);
        }
    }
}
