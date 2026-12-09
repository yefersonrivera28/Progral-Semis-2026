using System;
using System.Linq;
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
            radioButton1.Checked = true;
            textBox1.Focus();
        }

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

            if (radioButton4.Checked && segundoValor == 0)
            {
                MessageBox.Show(
                    "No se puede dividir entre cero.",
                    "Error matemático",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                textBox2.Focus();
                return;
            }

            double resultado = ResolverOperacion(primerValor, segundoValor);
            ActualizarEtiquetaResultado($"El resultado es: {resultado:N2}");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            radioButton1.Checked = true;
            ActualizarEtiquetaResultado("El resultado es:");
            textBox1.Focus();
        }

        private void ActualizarEtiquetaResultado(string texto)
        {
            // Busca el Label inferior que contiene "El resultado es:" (evitando el de junto a los RadioButton)
            Label etiquetaResultado = this.Controls
                .OfType<Label>()
                .Where(lbl => lbl.Text.StartsWith("El resultado es:"))
                .OrderByDescending(lbl => lbl.Top)
                .FirstOrDefault();

            if (etiquetaResultado != null)
            {
                etiquetaResultado.AutoSize = true;
                etiquetaResultado.Text = texto;
            }
            else
            {
                MessageBox.Show(texto, "Resultado");
            }
        }

        private double ResolverOperacion(double a, double b)
        {
            if (radioButton2.Checked)
                return a - b;

            if (radioButton3.Checked)
                return a * b;

            if (radioButton4.Checked)
                return a / b;

            return a + b;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}