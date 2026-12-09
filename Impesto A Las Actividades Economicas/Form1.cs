using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Impesto_A_Las_Actividades_Economicas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            button1.Click += BtnCalcular_Click;
            button2.Click += BtnLimpiar_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            radioButton1.Checked = true; // Persona Natural por defecto
            textBox1.Focus();
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out double ingresos) || ingresos < 0)
            {
                MessageBox.Show(
                    "Ingresa un monto válido (mayor o igual a 0) en Ingresos Bruto Mensuales.",
                    "Dato inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                textBox1.Focus();
                return;
            }

            double deducciones = 0;
            if (!string.IsNullOrWhiteSpace(textBox2.Text))
            {
                if (!double.TryParse(textBox2.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out deducciones) || deducciones < 0)
                {
                    MessageBox.Show(
                        "Ingresa un monto válido en Deducciones de Perdidas.",
                        "Dato inválido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    textBox2.Focus();
                    return;
                }
            }

            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show(
                    "Selecciona Persona Natural o Persona Juridica.",
                    "Selección requerida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            double baseImponible = Math.Max(0, ingresos - deducciones);
            bool esPersonaJuridica = radioButton2.Checked;
            double tasa = ObtenerTasaAplicable(baseImponible, esPersonaJuridica);
            double totalImpuesto = baseImponible * tasa;

            ActualizarEtiqueta("Base Imponible:", $"Base Imponible: ${FormatearNumero(baseImponible)}");
            ActualizarEtiqueta("Tasa Aplicable:", $"Tasa Aplicable: {FormatearNumero(tasa * 100)}%");
            ActualizarEtiqueta("TOTAL DEL IMPUESTO A PAGAR:", $"TOTAL DEL IMPUESTO A PAGAR: ${FormatearNumero(totalImpuesto)}");
        }

        private double ObtenerTasaAplicable(double baseImponible, bool esPersonaJuridica)
        {
            if (baseImponible <= 0)
                return 0.0;

            if (esPersonaJuridica)
            {
                return baseImponible <= 5000 ? 0.015 : 0.025;
            }

            if (baseImponible <= 500)
                return 0.0;

            return baseImponible <= 5000 ? 0.01 : 0.02;
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            radioButton1.Checked = true;

            ActualizarEtiqueta("Base Imponible:", "Base Imponible:");
            ActualizarEtiqueta("Tasa Aplicable:", "Tasa Aplicable:");
            ActualizarEtiqueta("TOTAL DEL IMPUESTO A PAGAR:", "TOTAL DEL IMPUESTO A PAGAR:");

            textBox1.Focus();
        }

        private void ActualizarEtiqueta(string prefijo, string nuevoTexto)
        {
            Label etiqueta = ObtenerTodosLosControles(this)
                .OfType<Label>()
                .FirstOrDefault(lbl => lbl.Text.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase));

            if (etiqueta != null)
            {
                etiqueta.AutoSize = true;
                etiqueta.Text = nuevoTexto;
            }
        }

        private IEnumerable<Control> ObtenerTodosLosControles(Control contenedor)
        {
            foreach (Control ctrl in contenedor.Controls)
            {
                yield return ctrl;
                foreach (Control hijo in ObtenerTodosLosControles(ctrl))
                {
                    yield return hijo;
                }
            }
        }

        private string FormatearNumero(double valor)
        {
            return valor.ToString("0.##", CultureInfo.CurrentCulture);
        }
    }
}
