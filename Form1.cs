using System.Runtime.InteropServices;
using Microsoft.VisualBasic.ApplicationServices;

namespace WinFormsApp12
{
    public partial class Form1 : Form
    {
        public static string nomeArquivo = "";
        public static string nome = "";
        public static string data = "";
        public static float saldo = 0;
        public static float credito = 0;
        public static float debito = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox3.Text == "" || textBox2.Text == "" || maskedTextBox1.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Insira todos os campos");
                return;
            }
            nomeArquivo = textBox4.Text;
            nome = textBox3.Text;
            data = maskedTextBox1.Text;

            if (!float.TryParse(textBox1.Text, out credito) || !float.TryParse(textBox2.Text, out debito))
            {
                MessageBox.Show("Digte um valor valido");
                return;
            }
            credito = float.Parse(textBox1.Text);
            debito = float.Parse(textBox2.Text);

            saldo = credito - debito;

            try
            {
                StreamWriter sw = new StreamWriter($"C:\\Users\\Aluno\\Desktop\\TesteEBD\\{nomeArquivo}.txt");
                sw.Write(
                    $"Nome: {nome}\n" +
                    $"Data: {data}\n" +
                    $"Crédito: {credito}\n" +
                    $"Débito: {debito}\n" +
                    $"Saldo: {saldo:F2}\n"
                );
                sw.Close();

                MessageBox.Show("Arquivo gerado com sucesso");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não gerou o arquivo" + ex.Message);
                throw;
            }         
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
