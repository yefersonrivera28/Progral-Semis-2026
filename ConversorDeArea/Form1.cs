using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ConversorDeArea
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, double> _factoresAMetrosCuadrados = new Dictionary<string, double>
        {
            { "Metro cuadrado (m²)", 1.0 },
            { "Vara cuadrada (v²)", 0.698737 },
            { "Pie cuadrado (ft²)", 0.09290304 },
            { "Yarda cuadrada (yd²)", 0.83612736 },
            { "Tarea", 437.5 },
            { "Manzana (mz)", 7000.0 },
            { "Hectárea (ha)", 10000.0 }
        };

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            button1.Click += BtnConvertir_Click;
            button2.Click += BtnLimpiar_Click;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            // Requerido por Form1.Designer.cs
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarUnidades();
            textBox1.Focus();
        }

        private void CargarUnidades()
        {
            string[] unidades = _factoresAMetrosCuadrados.Keys.ToArray();

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox1.Items.Clear();
            comboBox2.Items.Clear();

            comboBox1.Items.AddRange(unidades);
            comboBox2.Items.AddRange(unidades);

            if (unidades.Length > 1)
            {
                comboBox1.SelectedIndex = 0;
                comboBox2.SelectedIndex = 1;
            }
        }

        private void BtnConvertir_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out double valor) || valor < 0)
            {
                MessageBox.Show(
                    "Ingresa un valor numérico válido (mayor o igual a 0).",
                    "Dato inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                textBox1.Focus();
                return;
            }

            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
            {
                MessageBox.Show(
                    "Selecciona la unidad de origen y la unidad de destino.",
                    "Unidades requeridas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            string unidadOrigen = comboBox1.SelectedItem.ToString();
            string unidadDestino = comboBox2.SelectedItem.ToString();

            double areaEnMetrosCuadrados = valor * _factoresAMetrosCuadrados[unidadOrigen];
            double resultado = areaEnMetrosCuadrados / _factoresAMetrosCuadrados[unidadDestino];

            label4.AutoSize = true;
            label4.Text = $"El Resultado es: {FormatearNumero(resultado)}";
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            textBox1.Clear();

            if (comboBox1.Items.Count > 1)
            {
                comboBox1.SelectedIndex = 0;
                comboBox2.SelectedIndex = 1;
            }

            label4.AutoSize = true;
            label4.Text = "El Resultado es:";
            textBox1.Focus();
        }

        private string FormatearNumero(double valor)
        {
            return valor.ToString("0.######", CultureInfo.CurrentCulture);
        }
    }
}