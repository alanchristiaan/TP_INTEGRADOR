using Clases;
using Formulario;


namespace frmPrincipal
    {
        public partial class frmPrincipal : Form
        {
            public frmPrincipal()
            {
                InitializeComponent();
            }

            private void mnuListarAlumnos_Click(object sender, EventArgs e)
            {
                frmLista formListar = new frmLista();
                formListar.ShowDialog();
            }

            private void mnuCargarAlumno_Click(object sender, EventArgs e)
            {
                frmAlumno formAlumno = new frmAlumno();
                if (formAlumno.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");
                        dataAlumno.InsertarAlumno(formAlumno.Alumno);

                        MessageBox.Show("Alumno cargado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al guardar el alumno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            private void mnuGuardarListado_Click(object sender, EventArgs e)
            {
                try
                {
                    DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");
                    List<Alumno> listaAlumnos = dataAlumno.SeleccionarAlumnos();

                    using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                    {
                        saveFileDialog.Title = "Guardar listado de alumnos en XML";
                        saveFileDialog.Filter = "Archivos XML (*.xml)|*.xml";
                        saveFileDialog.DefaultExt = "xml";
                        saveFileDialog.FileName = "alumnos.xml";

                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            Serializadora serializadora = new Serializadora();
                            serializadora.EscribirXML(listaAlumnos, saveFileDialog.FileName);

                            MessageBox.Show("Listado guardado en XML correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el archivo XML: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void mnuRecuperarListado_Click(object sender, EventArgs e)
            {
                try
                {
                    using (OpenFileDialog openFileDialog = new OpenFileDialog())
                    {
                        openFileDialog.Title = "Recuperar listado de alumnos desde XML";
                        openFileDialog.Filter = "Archivos XML (*.xml)|*.xml";
                        openFileDialog.DefaultExt = "xml";

                        if (openFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            Serializadora serializadora = new Serializadora();
                            List<Alumno> alumnosDesdeXml = serializadora.LeerXML(openFileDialog.FileName);

                            DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");
                            List<Alumno> alumnosActuales = dataAlumno.SeleccionarAlumnos();

                            int agregados = 0;

                            foreach (Alumno item in alumnosDesdeXml)
                            {
                                bool yaExiste = alumnosActuales.Exists(a =>
                                    string.Equals(a.Nombre?.Trim(), item.Nombre?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                    string.Equals(a.Apellido?.Trim(), item.Apellido?.Trim(), StringComparison.OrdinalIgnoreCase));

                                if (!yaExiste)
                                {
                                    Alumno nuevo = new Alumno(item.Nombre.Trim(), item.Apellido.Trim(), item.Nota);
                                    dataAlumno.InsertarAlumno(nuevo);
                                    agregados++;
                                }
                            }

                            MessageBox.Show($"Recuperación lista. Alumnos nuevos agregados: {agregados}.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al recuperar el archivo XML: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
    //    try
    //    {
    //        DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");
    //        dgvListaDeAlumnos.DataSource = null;
    //        dgvListaDeAlumnos.DataSource = dataAlumno.SeleccionarAlumnos();

    //        // Habilitamos y mostramos el título, la grilla y los botones
    //        lblTitulo.Visible = true;
    //        lblTitulo.Enabled = true;

    //        dgvListaDeAlumnos.Visible = true;
    //        dgvListaDeAlumnos.Enabled = true;

    //        btnModificar.Visible = true;
    //        btnModificar.Enabled = true;

    //        btnEliminar.Visible = true;
    //        btnEliminar.Enabled = true;
    //    }
    //    catch (Exception ex)
    //    {
    //        MessageBox.Show("Error al cargar la lista de alumnos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //    }
    //}

    //private void mnuCargarAlumno_Click(object sender, EventArgs e)
    //{
    //    frmAlumno formAlumno = new frmAlumno();
    //    formAlumno.ShowDialog();
    //}

    //private void btnModificar_Click(object sender, EventArgs e)
    //{
    //    if (dgvListaDeAlumnos.CurrentRow != null)
    //    {
    //        Alumno alumnoSeleccionado = (Alumno)dgvListaDeAlumnos.CurrentRow.DataBoundItem;

    //        frmAlumno formAlumno = new frmAlumno(alumnoSeleccionado);
    //        if (formAlumno.ShowDialog() == DialogResult.OK)
    //        {
    //            DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");

    //            dgvListaDeAlumnos.DataSource = null;
    //            dgvListaDeAlumnos.DataSource = dataAlumno.SeleccionarAlumnos();
    //        }

    //    }
    //    else
    //    {
    //        MessageBox.Show("Por favor, seleccioná un alumno de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    //    }
    //}

    //private void btnEliminar_Click(object sender, EventArgs e)
    //{
    //    if (dgvListaDeAlumnos.CurrentRow != null)
    //    {
    //        Alumno alumnoSeleccionado = (Alumno)dgvListaDeAlumnos.CurrentRow.DataBoundItem;

    //        DialogResult respuesta = MessageBox.Show(
    //            $"¿Estás seguro de que querés eliminar a {alumnoSeleccionado.Nombre} {alumnoSeleccionado.Apellido} (Legajo: {alumnoSeleccionado.Legajo})?",
    //            "Confirmar eliminación",
    //            MessageBoxButtons.YesNo,
    //            MessageBoxIcon.Question
    //        );

    //        if (respuesta == DialogResult.Yes)
    //        {
    //            try
    //            {
    //                DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");

    //                dataAlumno.EliminarAlumno(alumnoSeleccionado.Legajo);

    //                dgvListaDeAlumnos.DataSource = null;
    //                dgvListaDeAlumnos.DataSource = dataAlumno.SeleccionarAlumnos();

    //                MessageBox.Show("Alumno eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
    //            }
    //            catch (Exception ex)
    //            {
    //                MessageBox.Show("Error al eliminar el alumno: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //            }
    //        }
    //    }
    //    else
    //    {
    //        MessageBox.Show("Por favor, seleccioná un alumno de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    //    }
    //}

    //private void mnuGuardarListado_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");
    //        List<Alumno> listaAlumnos = dataAlumno.SeleccionarAlumnos();

    //        using (SaveFileDialog saveFileDialog = new SaveFileDialog())
    //        {
    //            saveFileDialog.Title = "Guardar listado de alumnos en XML";
    //            saveFileDialog.Filter = "Archivos XML (*.xml)|*.xml";
    //            saveFileDialog.DefaultExt = "xml";
    //            saveFileDialog.FileName = "alumnos.xml";

    //            if (saveFileDialog.ShowDialog() == DialogResult.OK)
    //            {
    //                Serializadora serializadora = new Serializadora();
    //                serializadora.EscribirXML(listaAlumnos, saveFileDialog.FileName);

    //                MessageBox.Show("Listado guardado en XML correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        MessageBox.Show("Error al guardar el archivo XML: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //    }
    //}

    //private void mnuRecuperarListado_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        using (OpenFileDialog openFileDialog = new OpenFileDialog())
    //        {
    //            openFileDialog.Title = "Recuperar listado de alumnos desde XML";
    //            openFileDialog.Filter = "Archivos XML (*.xml)|*.xml";
    //            openFileDialog.DefaultExt = "xml";

    //            if (openFileDialog.ShowDialog() == DialogResult.OK)
    //            {
    //                Serializadora serializadora = new Serializadora();
    //                List<Alumno> alumnosDesdeXml = serializadora.LeerXML(openFileDialog.FileName);

    //                DataAlumno dataAlumno = new DataAlumno("localhost", "escuela_tp_integrador");
    //                List<Alumno> alumnosActuales = dataAlumno.SeleccionarAlumnos();

    //                int agregados = 0;

    //                foreach (Alumno item in alumnosDesdeXml)
    //                {
    //                    bool yaExiste = alumnosActuales.Exists(a =>
    //                        string.Equals(a.Nombre?.Trim(), item.Nombre?.Trim(), StringComparison.OrdinalIgnoreCase) &&
    //                        string.Equals(a.Apellido?.Trim(), item.Apellido?.Trim(), StringComparison.OrdinalIgnoreCase));

    //                    if (!yaExiste)
    //                    {
    //                        Alumno nuevo = new Alumno(item.Nombre.Trim(), item.Apellido.Trim(), item.Nota);
    //                        dataAlumno.InsertarAlumno(nuevo);
    //                        agregados++;
    //                    }
    //                }

    //                dgvListaDeAlumnos.DataSource = null;
    //                dgvListaDeAlumnos.DataSource = dataAlumno.SeleccionarAlumnos();

    //                MessageBox.Show($"Recuperación lista. Alumnos nuevos agregados: {agregados}.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        MessageBox.Show("Error al recuperar el archivo XML: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //    }

 
