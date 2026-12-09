using System;
using System.Globalization;
using System.Windows.Forms;

namespace ConsumoDeAguaPotable
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button1.Click += button1_Click;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string entrada = textBox1.Text.Trim().Replace(',', '.');

            if (!double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double metros) || metros < 0)
            {
                MessageBox.Show("Ingrese una cantidad válida de metros cúbicos (0 o mayor).",
                                "Atención",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            double tarifaBase = 3.50;
            double limiteBase = 10.0;
            double precioMetroExceso = 0.80;
            double alcantarillado = 1.85;

            double metrosExcedentes = metros > limiteBase ? metros - limiteBase : 0.0;
            double cargoExceso = metrosExcedentes * precioMetroExceso;
            double totalPagar = tarifaBase + cargoExceso + alcantarillado;

            string detalleExceso = metrosExcedentes > 0
                ? $"${cargoExceso:F2} ({metrosExcedentes:0.##} m³ excedente x ${precioMetroExceso:F2})"
                : "$0.00 (Sin excedente)";

            label2.Text = $"Metros consumidos: {metros:F2} m³";
            label3.Text = $"Tarifa Base /Tramo: ${tarifaBase:F2}";
            label4.Text = $"Cargos por exceso m³: {detalleExceso}";
            label5.Text = $"Alcantarillado: ${alcantarillado:F2}";
            label6.Text = $"Total a Pagar: ${totalPagar:F2}";
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}