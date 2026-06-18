namespace SistemaEstudiantes.Presentacion
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblMatricula = new System.Windows.Forms.Label();
            txtMatricula = new System.Windows.Forms.TextBox();
            lblNombre = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();
            lblEdad = new System.Windows.Forms.Label();
            txtEdad = new System.Windows.Forms.TextBox();
            btnAgregarEstudiante = new System.Windows.Forms.Button();
            btnMostrarEstudiantes = new System.Windows.Forms.Button();
            lstEstudiantes = new System.Windows.Forms.ListBox();
            SuspendLayout();
            //
            // lblMatricula
            //
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new System.Drawing.Point(30, 30);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new System.Drawing.Size(70, 20);
            lblMatricula.TabIndex = 0;
            lblMatricula.Text = "Matricula:";
            //
            // txtMatricula
            //
            txtMatricula.Location = new System.Drawing.Point(130, 27);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new System.Drawing.Size(180, 27);
            txtMatricula.TabIndex = 1;
            //
            // lblNombre
            //
            lblNombre.AutoSize = true;
            lblNombre.Location = new System.Drawing.Point(30, 70);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new System.Drawing.Size(64, 20);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            //
            // txtNombre
            //
            txtNombre.Location = new System.Drawing.Point(130, 67);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new System.Drawing.Size(220, 27);
            txtNombre.TabIndex = 3;
            //
            // lblEdad
            //
            lblEdad.AutoSize = true;
            lblEdad.Location = new System.Drawing.Point(30, 110);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new System.Drawing.Size(45, 20);
            lblEdad.TabIndex = 4;
            lblEdad.Text = "Edad:";
            //
            // txtEdad
            //
            txtEdad.Location = new System.Drawing.Point(130, 107);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new System.Drawing.Size(100, 27);
            txtEdad.TabIndex = 5;
            //
            // btnAgregarEstudiante
            //
            btnAgregarEstudiante.Location = new System.Drawing.Point(30, 160);
            btnAgregarEstudiante.Name = "btnAgregarEstudiante";
            btnAgregarEstudiante.Size = new System.Drawing.Size(180, 40);
            btnAgregarEstudiante.TabIndex = 6;
            btnAgregarEstudiante.Text = "Agregar Estudiante";
            btnAgregarEstudiante.UseVisualStyleBackColor = true;
            btnAgregarEstudiante.Click += btnAgregarEstudiante_Click;
            //
            // btnMostrarEstudiantes
            //
            btnMostrarEstudiantes.Location = new System.Drawing.Point(220, 160);
            btnMostrarEstudiantes.Name = "btnMostrarEstudiantes";
            btnMostrarEstudiantes.Size = new System.Drawing.Size(180, 40);
            btnMostrarEstudiantes.TabIndex = 7;
            btnMostrarEstudiantes.Text = "Mostrar Estudiantes";
            btnMostrarEstudiantes.UseVisualStyleBackColor = true;
            btnMostrarEstudiantes.Click += btnMostrarEstudiantes_Click;
            //
            // lstEstudiantes
            //
            lstEstudiantes.FormattingEnabled = true;
            lstEstudiantes.Location = new System.Drawing.Point(30, 220);
            lstEstudiantes.Name = "lstEstudiantes";
            lstEstudiantes.Size = new System.Drawing.Size(400, 200);
            lstEstudiantes.TabIndex = 8;
            //
            // Form1
            //
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(460, 460);
            Controls.Add(lblMatricula);
            Controls.Add(txtMatricula);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblEdad);
            Controls.Add(txtEdad);
            Controls.Add(btnAgregarEstudiante);
            Controls.Add(btnMostrarEstudiantes);
            Controls.Add(lstEstudiantes);
            Name = "Form1";
            Text = "Sistema de Gestion de Estudiantes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.TextBox txtMatricula;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.Button btnAgregarEstudiante;
        private System.Windows.Forms.Button btnMostrarEstudiantes;
        private System.Windows.Forms.ListBox lstEstudiantes;
    }
}