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
            mnuPrincipal = new MenuStrip();
            mnuAlumnos = new ToolStripMenuItem();
            mnuCargarAlumno = new ToolStripMenuItem();
            mnuListarAlumnos = new ToolStripMenuItem();
            mnuArchivo = new ToolStripMenuItem();
            mnuGuardarListado = new ToolStripMenuItem();
            mnuRecuperarListado = new ToolStripMenuItem();
            mnuPrincipal.SuspendLayout();
            SuspendLayout();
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
            mnuCargarAlumno.Size = new Size(180, 22);
            mnuCargarAlumno.Text = "Cargar alumno";
            mnuCargarAlumno.Click += mnuCargarAlumno_Click;
            // 
            // mnuListarAlumnos
            // 
            mnuListarAlumnos.Name = "mnuListarAlumnos";
            mnuListarAlumnos.Size = new Size(180, 22);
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
            mnuGuardarListado.Size = new Size(179, 22);
            mnuGuardarListado.Text = "Guardar listado";
            // 
            // mnuRecuperarListado
            // 
            mnuRecuperarListado.Name = "mnuRecuperarListado";
            mnuRecuperarListado.Size = new Size(179, 22);
            mnuRecuperarListado.Text = "Recuperar listado";
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(mnuPrincipal);
            MainMenuStrip = mnuPrincipal;
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Gestion de Alumnos";
            mnuPrincipal.ResumeLayout(false);
            mnuPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip mnuPrincipal;
        private ToolStripMenuItem mnuAlumnos;
        private ToolStripMenuItem mnuCargarAlumno;
        private ToolStripMenuItem mnuArchivo;
        private ToolStripMenuItem mnuListarAlumnos;
        private ToolStripMenuItem mnuGuardarListado;
        private ToolStripMenuItem mnuRecuperarListado;
    }
}
