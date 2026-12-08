using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GestionEnLosEstablecimientosDeSalud
{
    public partial class Form1 : Form
    {
        private class Paciente
        {
            public string Nombre { get; set; }
            public int Edad { get; set; }
            public string Motivo { get; set; }
            public DateTime HoraIngreso { get; set; }
            public int Prioridad { get; set; } // 1 = Rojo (button3), 2 = Amarilla (button4), 3 = Verde (button5)
            public long OrdenLlegada { get; set; }
        }

        private readonly List<Paciente> colaPacientes = new List<Paciente>();
        private int prioridadSeleccionada = 0; // 0 = ninguna seleccionada
        private long contadorLlegada = 0;

        public Form1()
        {
            InitializeComponent();
            ConectarEventos();
            ConfigurarControlesIniciales();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void ConectarEventos()
        {
            button1.Click += Registrar_Click;          // Registrar
            button2.Click += AtenderSiguiente_Click;  // Atender al siguiente
            button3.Click += PrioridadRojo_Click;     // Prioridad I - Rojo
            button4.Click += PrioridadAmarilla_Click; // Prioridad II - Amarilla
            button5.Click += PrioridadVerde_Click;    // Prioridad III - Verde
        }

        // Hora oficial de El Salvador (CST / UTC-6, sin horario de verano)
        private DateTime ObtenerHoraElSalvador()
        {
            DateTime utcNow = DateTime.UtcNow;
            try
            {
                TimeZoneInfo zonaSv = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");
                return TimeZoneInfo.ConvertTimeFromUtc(utcNow, zonaSv);
            }
            catch
            {
                return utcNow.AddHours(-6);
            }
        }

        private void ConfigurarControlesIniciales()
        {
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            if (comboBox1.Items.Count == 0)
            {
                comboBox1.Items.AddRange(new object[]
                {
                    "Consulta general",
                    "Fiebre o infección",
                    "Dolor agudo",
                    "Control médico",
                    "Emergencia / Trauma"
                });
            }

            // Solo crea las 5 columnas si el DataGridView está vacío
            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Add("ColNombre", "Nombre");
                dataGridView1.Columns.Add("ColEdad", "Edad");
                dataGridView1.Columns.Add("ColMotivo", "Motivo");
                dataGridView1.Columns.Add("ColHora", "Hora de ingreso");
                dataGridView1.Columns.Add("ColPrioridad", "Prioridad");
            }

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            EncenderBotonesPrioridad(0);
        }

        // button3 -> Prioridad I - Rojo
        private void PrioridadRojo_Click(object sender, EventArgs e)
        {
            prioridadSeleccionada = 1;
            EncenderBotonesPrioridad(1);
        }

        // button4 -> Prioridad II - Amarilla
        private void PrioridadAmarilla_Click(object sender, EventArgs e)
        {
            prioridadSeleccionada = 2;
            EncenderBotonesPrioridad(2);
        }

        // button5 -> Prioridad III - Verde
        private void PrioridadVerde_Click(object sender, EventArgs e)
        {
            prioridadSeleccionada = 3;
            EncenderBotonesPrioridad(3);
        }

        private void EncenderBotonesPrioridad(int activa)
        {
            button3.BackColor = Color.LightCoral;
            button4.BackColor = Color.Khaki;
            button5.BackColor = Color.LightGreen;

            button3.Font = new Font(button3.Font, activa == 1 ? FontStyle.Bold : FontStyle.Regular);
            button4.Font = new Font(button4.Font, activa == 2 ? FontStyle.Bold : FontStyle.Regular);
            button5.Font = new Font(button5.Font, activa == 3 ? FontStyle.Bold : FontStyle.Regular);
        }

        // button1 -> Registrar
        private void Registrar_Click(object sender, EventArgs e)
        {
            string nombre = textBox1.Text.Trim();
            string motivo = comboBox1.SelectedItem != null ? comboBox1.SelectedItem.ToString() : string.Empty;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Por favor, ingresa el nombre del paciente.", "Dato faltante",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            int edad;
            if (!int.TryParse(textBox2.Text.Trim(), out edad) || edad < 0 || edad > 130)
            {
                MessageBox.Show("Ingresa una edad válida (entre 0 y 130 años).", "Edad inválida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(motivo))
            {
                MessageBox.Show("Selecciona un motivo de consulta.", "Dato faltante",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return;
            }

            if (prioridadSeleccionada < 1 || prioridadSeleccionada > 3)
            {
                MessageBox.Show("Debes seleccionar una prioridad (Roja, Amarilla o Verde) antes de registrar.",
                    "Prioridad requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            contadorLlegada++;

            colaPacientes.Add(new Paciente
            {
                Nombre = nombre,
                Edad = edad,
                Motivo = motivo,
                HoraIngreso = ObtenerHoraElSalvador(),
                Prioridad = prioridadSeleccionada,
                OrdenLlegada = contadorLlegada
            });

            ActualizarTabla();
            LimpiarCampos();
        }

        // button2 -> Atender al siguiente
        private void AtenderSiguiente_Click(object sender, EventArgs e)
        {
            if (colaPacientes.Count == 0)
            {
                MessageBox.Show("No hay pacientes en espera.", "Fila vacía",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Paciente siguiente = colaPacientes
                .OrderBy(p => p.Prioridad)
                .ThenBy(p => p.OrdenLlegada)
                .First();

            TimeSpan espera = ObtenerHoraElSalvador() - siguiente.HoraIngreso;
            int minutosEspera = Math.Max(0, (int)espera.TotalMinutes);

            MessageBox.Show(
                "Atendiendo a:\n\n" +
                "• Nombre: " + siguiente.Nombre + "\n" +
                "• Edad: " + siguiente.Edad + " años\n" +
                "• Motivo: " + siguiente.Motivo + "\n" +
                "• Prioridad: " + TextoPrioridad(siguiente.Prioridad) + "\n" +
                "• Hora de ingreso (SV): " + siguiente.HoraIngreso.ToString("hh:mm:ss tt") + "\n" +
                "• Tiempo de espera: " + minutosEspera + " min",
                "Siguiente paciente",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            colaPacientes.Remove(siguiente);
            ActualizarTabla();
        }

        private void ActualizarTabla()
        {
            var ordenados = colaPacientes
                .OrderBy(p => p.Prioridad)
                .ThenBy(p => p.OrdenLlegada)
                .ToList();

            dataGridView1.Rows.Clear();

            string horaFormateada;
            foreach (var p in ordenados)
            {
                horaFormateada = p.HoraIngreso.ToString("hh:mm:ss tt");

                // Rellena las 5 columnas: Nombre, Edad, Motivo, Hora de ingreso, Prioridad
                int rowIndex = dataGridView1.Rows.Add(
                    p.Nombre,
                    p.Edad,
                    p.Motivo,
                    horaFormateada,
                    TextoPrioridad(p.Prioridad)
                );

                Color colorFila;
                switch (p.Prioridad)
                {
                    case 1:
                        colorFila = Color.MistyRose;
                        break;
                    case 2:
                        colorFila = Color.LemonChiffon;
                        break;
                    default:
                        colorFila = Color.Honeydew;
                        break;
                }

                dataGridView1.Rows[rowIndex].DefaultCellStyle.BackColor = colorFila;
            }
        }

        private string TextoPrioridad(int prioridad)
        {
            switch (prioridad)
            {
                case 1:
                    return "Prioridad I - Rojo";
                case 2:
                    return "Prioridad II - Amarilla";
                default:
                    return "Prioridad III - Verde";
            }
        }

        private void LimpiarCampos()
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            prioridadSeleccionada = 0;
            EncenderBotonesPrioridad(0);
            textBox1.Focus();
        }
    }
}