//=================================================================================================================================================================================

using System;
using System.IO.Ports;
using MySql.Data.MySqlClient;

//=================================================================================================================================================================================

namespace tcc
{
    internal class ConexaoBT
    {
        private SerialPort serialPort;

        public void Iniciar(string portaCOM = "COM5", int baudRate = 9600)
        {
            serialPort = new SerialPort(portaCOM, baudRate);
            serialPort.DataReceived += new SerialDataReceivedEventHandler(DadosRecebidos);

            try
            {
                serialPort.Open();
                Console.WriteLine($"Conectado à {portaCOM} com baud {baudRate}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao abrir porta serial: " + ex.Message);
            }
        }

//=================================================================================================================================================================================
        private void DadosRecebidos(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string linha = serialPort.ReadLine().Trim(); 
                Console.WriteLine("Recebido: " + linha);

                string[] partes = linha.Split(',');
                if (partes.Length == 3 &&
                    int.TryParse(partes[0], out int ax) &&
                    int.TryParse(partes[1], out int ay) &&
                    int.TryParse(partes[2], out int az))
                {
                    InserirNoBanco(ax, ay, az);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao ler dados da serial: " + ex.Message);
            }
        }

 //=================================================================================================================================================================================
        private void InserirNoBanco(int ax, int ay, int az)
        {
            string conexaoStr = "server=localhost;user=root;database=tcc;port=3306;password=SUASENHA";

            using (MySqlConnection conexao = new MySqlConnection(conexaoStr))
            {
                try
                {
                    conexao.Open();
                    string sql = "INSERT INTO sensores (ax, ay, az) VALUES (@ax, @ay, @az)";
                    MySqlCommand cmd = new MySqlCommand(sql, conexao);
                    cmd.Parameters.AddWithValue("@ax", ax);
                    cmd.Parameters.AddWithValue("@ay", ay);
                    cmd.Parameters.AddWithValue("@az", az);
                    cmd.ExecuteNonQuery();

                    Console.WriteLine("Dados inseridos com sucesso.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erro ao inserir no banco: " + ex.Message);
                }
            }
        }

 //=================================================================================================================================================================================
        public void Parar()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
                Console.WriteLine("Conexão serial encerrada.");
            }
        }
    }
}
//=================================================================================================================================================================================