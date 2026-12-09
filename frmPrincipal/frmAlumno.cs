using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Clases;

namespace Formulario
{
    public partial class frmAlumno : Form
    {
        private bool esModificacion = false;
        public frmAlumno()
        {
            InitializeComponent();
        }

        public frmAlumno(Alumno alumnoEditar)
        {
            InitializeComponent();
            esModificacion = true;

            txtLegajo.Text = alumnoEditar.Legajo.ToString();
            txtNombre.Text = alumnoEditar.Nombre;
            txtApellido.Text = alumnoEditar.Apellido;
            txtNota.Text = alumnoEditar.Nota.ToString();


            txtLegajo.Enabled = false;
        }


        private void btnAceptar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "Ingresá el nombre.");
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                errorProvider1.SetError(txtApellido, "Ingresá el apellido.");
                txtApellido.Focus();
                return;
            }

            if (!float.TryParse(txtNota.Text, out float nota) || nota < 0f || nota > 10f)
            {
                errorProvider1.SetError(txtNota, "Ingresá una nota válida entre 0 y 10.");
                txtNota.Focus();
                return;
            }

            try
            {
                DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");

                if (esModificacion)
                {
                    Alumno alumnoEditado = new Alumno(int.Parse(txtLegajo.Text), txtNombre.Text.Trim(), txtApellido.Text.Trim(), nota);
                    dataAlumno.ModificarAlumno(alumnoEditado);
                }
                else
                {
                    Alumno nuevoAlumno = new Alumno(txtNombre.Text.Trim(), txtApellido.Text.Trim(), nota);
                    dataAlumno.InsertarAlumno(nuevoAlumno);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el alumno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
