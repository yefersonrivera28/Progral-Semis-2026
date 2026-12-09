using System;
using System.Globalization;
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
            CargarOperaciones();
            textBox1.Focus();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Mantiene compatibilidad si sigue suscrito en Form1.Designer.cs
        }

        private void CargarOperaciones()
        {
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[]
            {
                "Suma",
                "Resta",
                "Multiplicacion",
                "Division"
            });
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out double valor1))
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

            if (!double.TryParse(textBox2.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out double segundoValor))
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

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show(
                    "Selecciona una operación.",
                    "Operación requerida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                comboBox1.Focus();
                return;
            }

            string operacion = comboBox1.SelectedItem.ToString();

            if (operacion == "Division" && segundoValor == 0)
            {
                MessageBox.Show(
                    "No es posible dividir entre cero.",
                    "Error matemático",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                textBox2.Focus();
                return;
            }

            double resultado = EjecutarCalculo(operacion, valor1, segundoValor);
            string textoNumero = FormatearSinCerosExtra(resultado);
            MostrarSalida($"El resultado es: {textoNumero}");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }

            MostrarSalida("El resultado es:");
            textBox1.Focus();
        }

        private string FormatearSinCerosExtra(double numero)
        {
            // Evita notación científica inesperada y quita ceros decimales innecesarios
            return numero.ToString("0.######", CultureInfo.CurrentCulture);
        }

        private double EjecutarCalculo(string operacion, double a, double b)
        {
            switch (operacion)
            {
                case "Resta":
                    return a - b;
                case "Multiplicacion":
                    return a * b;
                case "Division":
                    return a / b;
                default:
                    return a + b;
            }
        }

        private void MostrarSalida(string texto)
        {
            Label lblSalida = this.Controls
                .OfType<Label>()
                .FirstOrDefault(lbl => lbl.Text.StartsWith("El resultado es:") || lbl.Name == "lblResultado");

            if (lblSalida != null)
            {
                lblSalida.AutoSize = true;
                lblSalida.Text = texto;
            }
            else if (texto != "El resultado es:")
            {
                MessageBox.Show(texto, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}