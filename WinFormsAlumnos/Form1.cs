using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsAlumnos.Controller;
using WinFormsAlumnos.Models;
using System.ComponentModel;

namespace WinFormsAlumnos
{
    public partial class Form1 : Form
    {
        private readonly APIController _api = new();

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnMostrar_Click(object sender, EventArgs e)
        {
            await LoadAlumnosAsync();
        }

        private async Task LoadAlumnosAsync()
        {
            btnMostrar.Enabled = false;
            try
            {
                var url = "https://localhost:7079/api/Alumno";
                var alumnos = await _api.GetAlumnosAsync(url);

                // Ensure grid is reset before rebinding
                dgDatos.DataSource = null;

                if (alumnos == null || alumnos.Count == 0)
                {
                    MessageBox.Show("No se obtuvieron alumnos o la lista está vacía.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Use BindingList so grid can work with change notifications if needed
                    var bindList = new BindingList<AlumnoModels>(alumnos);
                    var bs = new BindingSource { DataSource = bindList };

                    dgDatos.AutoGenerateColumns = true;
                    dgDatos.DataSource = bs;

                    // Force the grid to repaint / re-evaluate bindings
                    bs.ResetBindings(false);
                    dgDatos.Refresh();
                    dgDatos.AutoResizeColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error llamando a la API:\n{ex.GetType().Name}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnMostrar.Enabled = true;
            }
        }

        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            using var form = new AlumnoForm();
            if (form.ShowDialog(this) != DialogResult.OK) return;

            var alumno = form.Alumno;                   
            try
            {
                var ok = await _api.AddAlumnoAsync(alumno);
                MessageBox.Show(ok ? "Alumno agregado correctamente." : "Error al agregar alumno.", "Resultado", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (ok) await LoadAlumnosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar alumno:\n{ex.GetType().Name}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgDatos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un alumno para actualizar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgDatos.CurrentRow.DataBoundItem is not AlumnoModels alumno) return;

            using var form = new AlumnoForm(alumno);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            var updated = form.Alumno;
            try
            {
                var ok = await _api.UpdateAlumnoAsync(updated);
                MessageBox.Show(ok ? "Alumno actualizado correctamente." : "Error al actualizar alumno.", "Resultado", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (ok) await LoadAlumnosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar alumno:\n{ex.GetType().Name}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgDatos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un alumno para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgDatos.CurrentRow.DataBoundItem is not AlumnoModels alumno) return;

            var resp = MessageBox.Show($"¿Eliminar al alumno {alumno.Nombre} {alumno.Apellido} (Matricula: {alumno.Matricula})?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp != DialogResult.Yes) return;

            try
            {
                var ok = await _api.DeleteAlumnoAsync(alumno.Matricula);
                MessageBox.Show(ok ? "Alumno eliminado correctamente." : "Error al eliminar alumno.", "Resultado", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (ok) await LoadAlumnosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar alumno:\n{ex.GetType().Name}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
