namespace frmPrincipal
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            mnuPrincipal = new MenuStrip();
            mnuAlumnos = new ToolStripMenuItem();
            mnuCargarAlumno = new ToolStripMenuItem();
            mnuListarAlumnos = new ToolStripMenuItem();
            mnuArchivo = new ToolStripMenuItem();
            mnuGuardarListado = new ToolStripMenuItem();
            mnuRecuperarListado = new ToolStripMenuItem();
            dgvListaDeAlumnos = new DataGridView();
            btnModificar = new Button();
            btnEliminar = new Button();
            mnuPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListaDeAlumnos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Enabled = false;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.WindowText;
            lblTitulo.Location = new Point(0, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(210, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Lista de Alumnos";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Visible = false;
            // 
            // mnuPrincipal
            // 
            mnuPrincipal.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mnuPrincipal.Items.AddRange(new ToolStripItem[] { mnuAlumnos, mnuArchivo });
            mnuPrincipal.Location = new Point(0, 0);
            mnuPrincipal.Name = "mnuPrincipal";
            mnuPrincipal.Size = new Size(800, 25);
            mnuPrincipal.TabIndex = 1;
            mnuPrincipal.Text = "menuStrip1";
            // 
            // mnuAlumnos
            // 
            mnuAlumnos.DropDownItems.AddRange(new ToolStripItem[] { mnuCargarAlumno, mnuListarAlumnos });
            mnuAlumnos.Name = "mnuAlumnos";
            mnuAlumnos.Size = new Size(70, 21);
            mnuAlumnos.Text = "Alumnos";
            // 
            // mnuCargarAlumno
            // 
            mnuCargarAlumno.Name = "mnuCargarAlumno";
            mnuCargarAlumno.Size = new Size(163, 22);
            mnuCargarAlumno.Text = "Cargar alumno";
            mnuCargarAlumno.Click += mnuCargarAlumno_Click;
            // 
            // mnuListarAlumnos
            // 
            mnuListarAlumnos.Name = "mnuListarAlumnos";
            mnuListarAlumnos.Size = new Size(163, 22);
            mnuListarAlumnos.Text = "Listar Alumnos";
            mnuListarAlumnos.Click += mnuListarAlumnos_Click;
            // 
            // mnuArchivo
            // 
            mnuArchivo.DropDownItems.AddRange(new ToolStripItem[] { mnuGuardarListado, mnuRecuperarListado });
            mnuArchivo.Name = "mnuArchivo";
            mnuArchivo.Size = new Size(63, 21);
            mnuArchivo.Text = "Archivo";
            // 
            // mnuGuardarListado
            // 
            mnuGuardarListado.Name = "mnuGuardarListado";
            mnuGuardarListado.Size = new Size(180, 22);
            mnuGuardarListado.Text = "Guardar listado";
            mnuGuardarListado.Click += mnuGuardarListado_Click;
            // 
            // mnuRecuperarListado
            // 
            mnuRecuperarListado.Name = "mnuRecuperarListado";
            mnuRecuperarListado.Size = new Size(180, 22);
            mnuRecuperarListado.Text = "Recuperar listado";
            mnuRecuperarListado.Click += mnuRecuperarListado_Click;
            // 
            // dgvListaDeAlumnos
            // 
            dgvListaDeAlumnos.AllowUserToAddRows = false;
            dgvListaDeAlumnos.AllowUserToDeleteRows = false;
            dgvListaDeAlumnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListaDeAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListaDeAlumnos.Enabled = false;
            dgvListaDeAlumnos.Location = new Point(12, 78);
            dgvListaDeAlumnos.MultiSelect = false;
            dgvListaDeAlumnos.Name = "dgvListaDeAlumnos";
            dgvListaDeAlumnos.ReadOnly = true;
            dgvListaDeAlumnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvListaDeAlumnos.Size = new Size(657, 338);
            dgvListaDeAlumnos.TabIndex = 2;
            dgvListaDeAlumnos.Visible = false;
            // 
            // btnModificar
            // 
            btnModificar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnModificar.Enabled = false;
            btnModificar.Location = new Point(675, 78);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(120, 40);
            btnModificar.TabIndex = 3;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Visible = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEliminar.Enabled = false;
            btnEliminar.Location = new Point(675, 141);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 40);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Visible = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(dgvListaDeAlumnos);
            Controls.Add(lblTitulo);
            Controls.Add(mnuPrincipal);
            MainMenuStrip = mnuPrincipal;
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Gestion de Alumnos";
            mnuPrincipal.ResumeLayout(false);
            mnuPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListaDeAlumnos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private MenuStrip mnuPrincipal;
        private ToolStripMenuItem mnuAlumnos;
        private ToolStripMenuItem mnuCargarAlumno;
        private ToolStripMenuItem mnuArchivo;
        private ToolStripMenuItem mnuListarAlumnos;
        private ToolStripMenuItem mnuGuardarListado;
        private ToolStripMenuItem mnuRecuperarListado;
        private DataGridView dgvListaDeAlumnos;
        private Button btnModificar;
        private Button btnEliminar;
    }
}
