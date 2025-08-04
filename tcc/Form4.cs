using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Linq;

namespace tcc
{
    public partial class Form4 : Form
    {
        private string jogadorId;
        public string nomeJogador;

        public Form4(string id, string nomeJogador)
        {
            InitializeComponent();
            jogadorId = id;
            label1.Text = $"Jogador selecionado: {nomeJogador}";

            CarregarTreinosAsync();
            this.nomeJogador = nomeJogador;
        }

        private async void CarregarTreinosAsync()
        {
            try
            {
                string url = $"https://api-1uad.onrender.com/treinos/{jogadorId}";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();

                    string responseBody = await response.Content.ReadAsStringAsync();
                    List<Treino> treinos = JsonConvert.DeserializeObject<List<Treino>>(responseBody);
                    var treinosAgrupados = treinos
                        .GroupBy(t => DateTime.Parse(t.diatreino).ToString("dd/MM/yyyy"))
                        .ToList();

                    if (treinos == null || treinos.Count == 0)
                    {
                        MessageBox.Show("Nenhum treino disponível para este jogador.");
                        this.Close();
                        Form3 form3 = new Form3();
                        form3.Show();
                    }

                    int posY = 100;
                    int posX = 36;

                    foreach (var grupo in treinosAgrupados)
                    {
                        string dataFormatada = grupo.Key;

                        Button btn = new Button();
                        btn.Text = dataFormatada;
                        btn.Name = "btnData_" + dataFormatada.Replace("/", "_"); 
                        btn.Size = new System.Drawing.Size(371, 68);
                        btn.Location = new System.Drawing.Point(posX, posY);
                        btn.Font = new System.Drawing.Font("Rockwell", 20.25F);
                        btn.BackColor = System.Drawing.Color.Transparent;
                        btn.UseVisualStyleBackColor = false;

                        btn.Click += (s, e) =>
                        {
         
                            this.Close();
                            Form5 form5 = new Form5(nomeJogador, jogadorId, grupo.Key);
                            form5.Show();
                        };

                        this.Controls.Add(btn);
                        posY += 80;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar treinos: {ex.Message}");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void button4_Click(object sender, EventArgs e) { }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}
