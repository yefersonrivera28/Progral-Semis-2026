using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeducionesDeLey
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button1.Click += button1_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string entrada = textBox1.Text.Trim().Replace(',', '.');

            if (!double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double sueldoBruto) || sueldoBruto <= 0)
            {
                MessageBox.Show("Ingrese un sueldo mensual válido mayor a 0.",
                                "Atención",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            // 1. ISSS: 3% con tope máximo de $30.00
            double isss = sueldoBruto * 0.03;
            if (isss > 30.00)
            {
                isss = 30.00;
            }

            // 2. AFP: 7.25% sobre sueldo bruto
            double afp = sueldoBruto * 0.0725;

            // 3. Renta Imponible
            double rentaImponible = sueldoBruto - isss - afp;

            // 4. ISR mensual según tramos
            double isr = CalcularISR(rentaImponible);

            // 5. Totales y neto
            double totalDeducciones = isss + afp + isr;
            double sueldoNeto = sueldoBruto - totalDeducciones;

            // Salida en label2 a label8 (label1 permanece como "Sueldo Mensual ($):")
            label2.Text = $"Sueldo Bruto: ${sueldoBruto:F2}";
            label3.Text = $"ISSS (3%): ${isss:F2}";
            label4.Text = $"AFP (7.25%): ${afp:F2}";
            label5.Text = $"Renta Imponible: ${rentaImponible:F2}";
            label6.Text = $"Retención ISR: ${isr:F2}";
            label7.Text = $"Total Deducciones: ${totalDeducciones:F2}";
            label8.Text = $"Sueldo Neto a Pagar: ${sueldoNeto:F2}";
        }

        private double CalcularISR(double rentaImponible)
        {
            if (rentaImponible <= 472.00)
            {
                return 0.0;
            }
            else if (rentaImponible <= 895.24)
            {
                return ((rentaImponible - 472.00) * 0.10) + 17.67;
            }
            else if (rentaImponible <= 2038.10)
            {
                return ((rentaImponible - 895.24) * 0.20) + 60.00;
            }
            else
            {
                return ((rentaImponible - 2038.10) * 0.30) + 288.57;
            }
        }
    }
}
