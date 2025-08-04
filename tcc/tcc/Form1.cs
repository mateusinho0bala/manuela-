using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace tcc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        MySqlConnection conexao;
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string data_source = "datasource = tcc; username = root; password = '' ;database = logins";
                conexao = new MySqlConnection(data_source);
                string sql = "INSERT INTO funcionarios Nome, Email) values ('" + nome_login + "," + senha_login + "')";
                MySqlCommand comando = new MySqlCommand(sql, conexao);
                conexao.Open();
                comando.ExecuteReader();

            }
            catch (Exception exs)
            {

                MessageBox.Show(exs.Message);
            }

            finally
            {
                conexao.Close();
            }
        }
    }
    }
}
