using MySql.Data.MySqlClient;

namespace Sistema.Database
{
    public class Conexao
    {
        private const string connectionString = "server=mysql-weslleyweslleyalex123.alwaysdata.net;port=3306;database=weslleyweslleyalex123_123;user=425365;password=Ben10123@;";

        public static MySqlConnection ObterConexao()
        {
            var conexao = new MySqlConnection(connectionString);
            conexao.Open();
            return conexao;
        }
    }
}