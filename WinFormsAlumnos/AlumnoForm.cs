using System;
using System.Windows.Forms;
using WinFormsAlumnos.Models;

namespace WinFormsAlumnos
{
    internal partial class AlumnoForm : Form
    {
        internal AlumnoModels Alumno { get; private set; }

        internal AlumnoForm()
        {
            InitializeComponent();
            Alumno = new AlumnoModels();
        }

        internal AlumnoForm(AlumnoModels alumno) : this()
        {
            if (alumno == null) throw new ArgumentNullException(nameof(alumno));
            Alumno = new AlumnoModels
            {
                Matricula = alumno.Matricula,
                Nombre = alumno.Nombre,
                Apellido = alumno.Apellido,
                Edad = alumno.Edad
            };

            txtMatricula.Text = Alumno.Matricula.ToString();
            txtNombre.Text = Alumno.Nombre;
            txtApellido.Text = Alumno.Apellido;
            txtEdad.Text = Alumno.Edad.ToString();
            txtMatricula.Enabled = false; // no editar PK on update
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMatricula.Text.Trim(), out var mat) || mat <= 0)
            {
                MessageBox.Show("Matricula inválida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Nombre y Apellido son requeridos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtEdad.Text.Trim(), out var edad) || edad <= 0)
            {
                MessageBox.Show("Edad inválida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Alumno.Matricula = mat;
            Alumno.Nombre = txtNombre.Text.Trim();
            Alumno.Apellido = txtApellido.Text.Trim();
            Alumno.Edad = edad;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
