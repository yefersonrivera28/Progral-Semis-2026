using System;
using System.Windows.Forms;

namespace MiPrimeraAplicacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Focus();
        }

        // Evento del botón "calcular" (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text.Trim(), out double primerValor))
            {
                MessageBox.Show(
                    "Ingresa un número válido en el primer valor.",
                    "Dato inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                textBox1.Focus();
                return;
            }

            if (!double.TryParse(textBox2.Text.Trim(), out double segundoValor))
            {
                MessageBox.Show(
                    "Ingresa un número válido en el segundo valor.",
                    "Dato inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                textBox2.Focus();
                return;
            }

            double resultado = SumarValores(primerValor, segundoValor);
            label3.Text = $"El resultado es: {resultado:N2}";
        }

        // Evento del botón "Limpiar" (button2)
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            label3.Text = "El resultado es:";
            textBox1.Focus();
        }

        private double SumarValores(double valorA, double valorB)
        {
            return valorA + valorB;
        }
    }
}