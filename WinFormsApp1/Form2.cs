using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Sistema.Database;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            CarregarLivros();
        }

        public Form2(DataTable tabela)
        {
            InitializeComponent();
            dataGridViewLivros.DataSource = tabela;
        }


        private void CarregarLivros()
        {
            try
            {
                using (var conexao = Conexao.ObterConexao())
                {
                    string sql = "SELECT id, titulo, autor, numero FROM Livro";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conexao);
                    DataTable tabela = new DataTable();
                    adapter.Fill(tabela);

                    dataGridViewLivros.DataSource = tabela;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar livros: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        private void dataGridViewLivros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
