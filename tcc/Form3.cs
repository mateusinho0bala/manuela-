using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace tcc
{

    public partial class Form3 : Form
    {

        public Form3()
        {
            InitializeComponent();
            this.Load += Form3_Load_2;
        }

        private void Form3_Load_2(object sender, EventArgs e)
        {
            CarregarJogadores();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
   
            this.Close();
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void CarregarJogadores()
        {
            string data_source = "server=localhost;user id=root;password=;database=logins;port=3306";

            try
            {
                using (MySqlConnection conexoes = new MySqlConnection(data_source))
                {
                    conexoes.Open();

                    string sql = "SELECT id, nome_jogador FROM jogadores";

                    using (MySqlCommand cmds = new MySqlCommand(sql, conexoes))
                    {
                        using (MySqlDataReader reader = cmds.ExecuteReader())
                        {
                            int posY = 100; 
                            int posX = 36; 

                            while (reader.Read())
                            {
                                string nomeJogador = reader["nome_jogador"].ToString();
                                string idJogador = reader["id"].ToString();

                                Button btn = new Button();
                                btn.Text = nomeJogador;
                                btn.Name = "btnJogador_" + idJogador;
                                btn.Size = new System.Drawing.Size(371, 68);
                                btn.Location = new System.Drawing.Point(posX, posY);
                                btn.Font = new System.Drawing.Font("Rockwell", 20.25F);
                                btn.BackColor = System.Drawing.Color.Transparent;
                                btn.Size = new System.Drawing.Size(371, 68);
                                btn.UseVisualStyleBackColor = false;

                                btn.Click += (s, e) =>
                                {
                                    Form4 form4 = new Form4(idJogador, nomeJogador); 
                                    form4.Show();
                                    this.Hide();
                                };

                                this.Controls.Add(btn);
                                posY += 80; 
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar jogadores: " + ex.Message);
            }
        }
    }
}