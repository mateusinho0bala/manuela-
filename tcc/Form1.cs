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

        MySqlConnection conexoes;
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                
                string data_source = "server=localhost;user id=root;password=;database=logins;port=3306";
                using (MySqlConnection conexoes = new MySqlConnection(data_source))
                { conexoes.Open(); 
                    
                string sql = "SELECT * FROM funcionarios WHERE nome_usuario = @nome_usuario AND senha = @senha AND id = @id";
                    using (MySqlCommand cmds = new MySqlCommand(sql, conexoes))
                    {
                        cmds.Parameters.AddWithValue("@nome_usuario", nome_usuario.Text.Trim());
                        cmds.Parameters.AddWithValue("@senha", senha.Text.Trim());
                        cmds.Parameters.AddWithValue("@id", id.Text.Trim());

                        using (MySqlDataReader reader = cmds.ExecuteReader())
                        {

                            if (reader.HasRows)
                            {
                                string nomeUsuario = nome_usuario.Text;
                                MessageBox.Show($"Parabéns, {nomeUsuario}, bem vindo ao Guepardz!");
                                Form2 form2 = new Form2();
                                form2.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Erro ao inserir seus dados. Tente novamente.");
                            }
                        }
                    }
                }
            }
            catch (Exception exs)
            {

                MessageBox.Show(exs.Message);
            }
        }

        private void nome_usuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void senha_TextChanged(object sender, EventArgs e)
        {
            senha.PasswordChar = (char)0x2022;
        }
    }
}
 

