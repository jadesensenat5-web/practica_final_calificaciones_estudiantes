using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace calificaciones_estudiantes
{
    public partial class Form1 : Form
    {
        BindingList<Estudiantes> listaAlumnos = new BindingList<Estudiantes>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Estudiantes nuevo = new Estudiantes
                {
                    Matricula = txtMatricula.Text,
                    Nombre = txtNombre.Text,
                    Materia = txtMateria.Text,
                    C1 = double.Parse(txtC1.Text),
                    C2 = double.Parse(txtC2.Text),
                    C3 = double.Parse(txtC3.Text),
                    C4 = double.Parse(txtC4.Text),
                    Examen = double.Parse(txtExamen.Text)
                };
                double notaFinal = ((nuevo.C1 + nuevo.C2 + nuevo.C3 + nuevo.C4) / 4 * 0.70) + (nuevo.Examen * 0.30);
                string resultado = notaFinal >= 70 ? "Aprobado" : "Reprobado";
                listaAlumnos.Add(nuevo);
                LimpiarCampos();
                MessageBox.Show("¡Estudiante agregado con éxito!");
            }
            catch (Exception)
            {
                MessageBox.Show("Error: Asegúrate de que las notas sean números.");
            }
        }
        

        private void btnExportar_Click(object sender, EventArgs e)
        {
            try
            {
                string ruta = "ReporteEstudiantes.csv";
                using (StreamWriter sw = new StreamWriter(ruta))
                {
                    sw.WriteLine("Matricula,Nombre,Materia,NotaFinal,Estado");
                    foreach (var est in listaAlumnos)
                    {
                        sw.WriteLine($"{est.Matricula},{est.Nombre},{est.Materia},{est.NotaFinal},{est.Estado}");
                    }
                }
                MessageBox.Show("Archivo CSV guardado en la carpeta del proyecto.");
            }
            catch (Exception ex) { MessageBox.Show("Error al exportar: " + ex.Message); }
        }

        private void ActualizarTabla()
        {
            dgvEstudiantes.DataSource = null;
            dgvEstudiantes.DataSource = listaAlumnos;
        }

        private void LimpiarCampos()
        {
            txtMatricula.Clear(); txtNombre.Clear(); txtMateria.Clear();
            txtC1.Clear(); txtC2.Clear(); txtC3.Clear(); txtC4.Clear(); txtExamen.Clear();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEstudiantes.CurrentRow != null)
            {
                listaAlumnos.RemoveAt(dgvEstudiantes.CurrentRow.Index);
                ActualizarTabla();
                MessageBox.Show("Estudiante esta eliminado correctamente");
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtMateria.Clear();
            txtC1.Clear();
            txtC2.Clear();
            txtC3.Clear();
            txtC4.Clear();
            txtExamen.Clear();

            txtMatricula.Focus();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            var estudiante = listaAlumnos.FirstOrDefault(x => x.Matricula == txtMatricula.Text);
            if (estudiante != null)
            {
                estudiante.Nombre = txtNombre.Text;
                estudiante.Materia = txtMateria.Text;
                estudiante.C1 = double.Parse(txtC1.Text);
                estudiante.C2 = double.Parse(txtC2.Text);
                estudiante.C3 = double.Parse(txtC3.Text);
                estudiante.C4 = double.Parse(txtC4.Text);
                estudiante.Examen = double.Parse(txtExamen.Text);
                double promedioC = (estudiante.C1 + estudiante.C2 + estudiante.C3 + estudiante.C4) / 4;
                double notaFinal = (promedioC * 0.70) + (estudiante.Examen * 0.30);
                ActualizarTabla();
                MessageBox.Show("Datos actualizados correctamente.");
            }

            else
            {
                MessageBox.Show("No se encontró ningún estudiante con esa matrícula.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvEstudiantes.DataSource = listaAlumnos;
        }

        private void dgvEstudiantes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvEstudiantes.Columns[e.ColumnIndex].Name == "Estado" && e.Value != null)
            {
                string valor = e.Value.ToString();
                if (valor == "Aprobado")
                {
                    e.CellStyle.ForeColor = Color.Green;
                    e.CellStyle.SelectionForeColor = Color.Green; 
                }
                else if (valor == "Reprobado")
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.SelectionForeColor = Color.Red;
                }
            }
        }
    }
}

        

