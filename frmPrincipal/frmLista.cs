using System;
using System.Windows.Forms;
using Clases;

namespace Formulario
{
    public partial class frmLista : Form
    {
        public frmLista()
        {
            InitializeComponent();
        }

        private void frmLista_Load(object sender, EventArgs e)
        {
            ActualizarLista();
        }

        private void ActualizarLista()
        {
            try
            {
                DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");
                lstAlumnos.DataSource = null;
                lstAlumnos.DataSource = dataAlumno.SeleccionarAlumnos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista de alumnos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (lstAlumnos.SelectedItem != null)
            {
                Alumno alumnoSeleccionado = (Alumno)lstAlumnos.SelectedItem;

                frmAlumno formAlumno = new frmAlumno(alumnoSeleccionado);
                if (formAlumno.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");
                        dataAlumno.ModificarAlumno(formAlumno.Alumno);
                        ActualizarLista();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al modificar el alumno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccioná un alumno de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstAlumnos.SelectedItem != null)
            {
                Alumno alumnoSeleccionado = (Alumno)lstAlumnos.SelectedItem;

                DialogResult respuesta = MessageBox.Show(
                    $"¿Estás seguro de que querés eliminar a {alumnoSeleccionado.Nombre} {alumnoSeleccionado.Apellido} (Legajo: {alumnoSeleccionado.Legajo})?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (respuesta == DialogResult.Yes)
                {
                    try
                    {
                        DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");
                        dataAlumno.EliminarAlumno(alumnoSeleccionado.Legajo);
                        ActualizarLista();

                        MessageBox.Show("Alumno eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar el alumno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccioná un alumno de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}