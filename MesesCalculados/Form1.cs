using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MesesCalculados
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGridView();
            button1.Click += button1_Click;
            button2.Click += button2_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (numericUpDown1.Minimum < 1)
            {
                numericUpDown1.Minimum = 1;
            }

            // Cambia "textBox2" por el nombre real de tu TextBox del total
            textBox2.ReadOnly = true;
            textBox2.Text = "$0.00";
        }

        private void ConfigurarDataGridView()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.Columns.Add("colMes", "Mes");
            dataGridView1.Columns.Add("colValorMes", "Valor del Mes ($)");
            dataGridView1.Columns.Add("colAcumulado", "Acumulado Hasta el Mes ($)");

            dataGridView1.Columns["colMes"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["colValorMes"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["colAcumulado"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string entrada = textBox1.Text.Trim().Replace(',', '.');

            if (!decimal.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal aporteMensual) || aporteMensual <= 0)
            {
                MessageBox.Show("Ingrese un aporte mensual válido mayor a 0.",
                                "Atención",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            int cantidadMeses = (int)numericUpDown1.Value;
            dataGridView1.Rows.Clear();

            decimal acumulado = 0m;

            for (int mes = 1; mes <= cantidadMeses; mes++)
            {
                acumulado += aporteMensual;
                dataGridView1.Rows.Add(mes, $"${aporteMensual:N2}", $"${acumulado:N2}");
            }

            // Cambia "textBox2" por el nombre real de tu TextBox del total
            textBox2.Text = $"${acumulado:N2}";

            // Si tienes estos Label en el formulario, descomenta y pon sus nombres exactos:
            // labelTotalTitulo.Text = $"Total acumulado final ({cantidadMeses} meses):";
            // labelEstado.Text = $"Listo. {cantidadMeses} registros generados correctamente.";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                LimpiarFormulario();
                return;
            }

            DialogResult opcion = MessageBox.Show(
                "¿Deseas exportar la tabla a CSV antes de limpiar?\n\nSí: Exportar CSV y limpiar\nNo: Solo limpiar\nCancelar: Volver",
                "Exportar / Limpiar",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (opcion == DialogResult.Cancel)
            {
                return;
            }

            if (opcion == DialogResult.Yes)
            {
                ExportarCsv();
            }

            LimpiarFormulario();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evento enlazado desde el diseñador
        }

        private void ExportarCsv()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo CSV (*.csv)|*.csv";
                sfd.FileName = "Tabla_Meses_Acumulados.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Mes,Valor del Mes ($),Acumulado Hasta el Mes ($)");

                    foreach (DataGridViewRow fila in dataGridView1.Rows)
                    {
                        if (!fila.IsNewRow)
                        {
                            string mes = fila.Cells[0].Value?.ToString() ?? "";
                            string valorMes = (fila.Cells[1].Value?.ToString() ?? "").Replace(",", "");
                            string acumulado = (fila.Cells[2].Value?.ToString() ?? "").Replace(",", "");
                            sb.AppendLine($"{mes},{valorMes},{acumulado}");
                        }
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                }
            }
        }

        private void LimpiarFormulario()
        {
            textBox1.Clear();
            numericUpDown1.Value = numericUpDown1.Minimum;
            dataGridView1.Rows.Clear();

            // Cambia "textBox2" por el nombre real de tu TextBox del total
            textBox2.Text = "$0.00";

            textBox1.Focus();

            // Si usas esos Label, descomenta y pon sus nombres exactos:
            // labelTotalTitulo.Text = "Total acumulado final (0 meses):";
            // labelEstado.Text = "Listo.";
        }
    }
}