namespace Formulario
{
    partial class frmLista
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstAlumnos = new ListBox();
            btnModificar = new Button();
            lblTitulo = new Label();
            mySqlCommand1 = new MySql.Data.MySqlClient.MySqlCommand();
            btnEliminar = new Button();
            SuspendLayout();
            // 
            // lstAlumnos
            // 
            lstAlumnos.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstAlumnos.FormattingEnabled = true;
            lstAlumnos.Location = new Point(21, 64);
            lstAlumnos.Name = "lstAlumnos";
            lstAlumnos.Size = new Size(623, 364);
            lstAlumnos.TabIndex = 0;
            // 
            // btnModificar
            // 
            btnModificar.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnModificar.Location = new Point(659, 64);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(129, 64);
            btnModificar.TabIndex = 1;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(206, 32);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Lista de alumnos";
            // 
            // mySqlCommand1
            // 
            mySqlCommand1.CacheAge = 0;
            mySqlCommand1.Connection = null;
            mySqlCommand1.EnableCaching = false;
            mySqlCommand1.Transaction = null;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(659, 171);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(129, 64);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // frmLista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEliminar);
            Controls.Add(lblTitulo);
            Controls.Add(btnModificar);
            Controls.Add(lstAlumnos);
            Name = "frmLista";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmLista";
            Load += frmLista_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstAlumnos;
        private Button btnModificar;
        private Label lblTitulo;
        private MySql.Data.MySqlClient.MySqlCommand mySqlCommand1;
        private Button btnEliminar;
    }
}