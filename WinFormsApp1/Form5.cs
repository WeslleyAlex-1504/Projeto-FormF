using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Sistema.Database;

namespace WinFormsApp1
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(textBox1.Text.Trim(), out id))
            {
                DeletarLivro(id);
            }
            else
            {
                MessageBox.Show("ID inválido!");
            }
        }

        private void DeletarLivro(int id)
        {
            try
            {
                using (var conexao = Conexao.ObterConexao())
                {
                    string sql = "DELETE FROM Livro WHERE id = @id";

                    MySqlCommand cmd = new MySqlCommand(sql, conexao);
                    cmd.Parameters.AddWithValue("@id", id);

                    int linhasAfetadas = cmd.ExecuteNonQuery();

                    if (linhasAfetadas > 0)
                        MessageBox.Show("Livro deletado com sucesso!");
                    else
                        MessageBox.Show("Nenhum livro encontrado com esse ID.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao deletar livro: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }
    }
}
