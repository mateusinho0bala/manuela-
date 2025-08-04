using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tcc
{
    public partial class Form5 : Form
    {

        private string nomeJogador;
        private string jogadorId;
        private string data;
        public Form5(string nomeJogador, string id, string data)
        {
            InitializeComponent();
            this.nomeJogador = nomeJogador;
            this.jogadorId = id;
            this.data = data;
            CarregarTreinosAsync();
            label1.Text = nomeJogador; 
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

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
                    var treinosAgrupados = treinos.ToList();

                    if (treinos == null || treinos.Count == 0)
                    {
                        MessageBox.Show("Nenhum treino disponível para este jogador.");
                        this.Close();
                        Form3 form3 = new Form3();
                        form3.Show();
                    }

                    button1.Text = treinosAgrupados[0].id;
                    button4.Text = DateTime.Parse(treinosAgrupados[0].diatreino).ToString("dd/MM/yyyy");
                    button5.Text = treinosAgrupados[0].tipotreino;
                    button2.Text = treinosAgrupados[0].velocidademed;
                    button3.Text = treinosAgrupados[0].distpercorrida;
                    button6.Text = treinosAgrupados[0].jogador_id;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar treinos: {ex.Message}");
            }
        }
    }
}
