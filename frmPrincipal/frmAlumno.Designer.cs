namespace Formulario
{
    partial class frmAlumno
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
            components = new System.ComponentModel.Container();
            lblLejago = new Label();
            lblNombre = new Label();
            lblApellido = new Label();
            lblNota = new Label();
            txtLegajo = new TextBox();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtNota = new TextBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblLejago
            // 
            lblLejago.AutoSize = true;
            lblLejago.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLejago.Location = new Point(25, 28);
            lblLejago.Name = "lblLejago";
            lblLejago.Size = new Size(47, 17);
            lblLejago.TabIndex = 0;
            lblLejago.Text = "Legajo";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(25, 68);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 17);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre: ";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApellido.Location = new Point(25, 108);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(59, 17);
            lblApellido.TabIndex = 2;
            lblApellido.Text = "Apellido:";
            // 
            // lblNota
            // 
            lblNota.AutoSize = true;
            lblNota.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNota.Location = new Point(25, 148);
            lblNota.Name = "lblNota";
            lblNota.Size = new Size(44, 17);
            lblNota.TabIndex = 3;
            lblNota.Text = "Nota: ";
            // 
            // txtLegajo
            // 
            txtLegajo.Enabled = false;
            txtLegajo.Location = new Point(105, 25);
            txtLegajo.Name = "txtLegajo";
            txtLegajo.ReadOnly = true;
            txtLegajo.Size = new Size(100, 23);
            txtLegajo.TabIndex = 0;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(105, 65);
            txtNombre.MaxLength = 50;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(215, 23);
            txtNombre.TabIndex = 1;
            txtNombre.Validating += txtNombre_Validating;
            txtNombre.Validated += txtNombre_Validated;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(105, 105);
            txtApellido.MaxLength = 50;
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(215, 23);
            txtApellido.TabIndex = 2;
            txtApellido.Validating += txtApellido_Validating;
            txtApellido.Validated += txtApellido_Validated;
            // 
            // txtNota
            // 
            txtNota.Location = new Point(105, 145);
            txtNota.MaxLength = 5;
            txtNota.Name = "txtNota";
            txtNota.Size = new Size(100, 23);
            txtNota.TabIndex = 3;
            txtNota.Validating += txtNota_Validating;
            txtNota.Validated += txtNota_Validated;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(135, 198);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(85, 30);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.CausesValidation = false;
            btnCancelar.Location = new Point(230, 198);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(85, 30);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmAlumno
            // 
            AcceptButton = btnAceptar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(344, 221);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(txtNota);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtLegajo);
            Controls.Add(lblNota);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(lblLejago);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "frmAlumno";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmAlumno";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLejago;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblNota;
        private TextBox txtLegajo;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtNota;
        private Button btnAceptar;
        private Button btnCancelar;
        private ErrorProvider errorProvider1;
    }
}