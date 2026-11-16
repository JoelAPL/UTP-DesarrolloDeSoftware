namespace _1GS221_Alvarez_1396_Proy2
{
    partial class Presentacion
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
            this.lbl_titulo = new System.Windows.Forms.Label();
            this.lbl_universidad = new System.Windows.Forms.Label();
            this.lbl_facultad = new System.Windows.Forms.Label();
            this.lbl_carrera = new System.Windows.Forms.Label();
            this.lbl_asignatura = new System.Windows.Forms.Label();
            this.lbl_profesor = new System.Windows.Forms.Label();
            this.lbl_estudiante = new System.Windows.Forms.Label();
            this.lbl_cedula = new System.Windows.Forms.Label();
            this.lbl_grupo = new System.Windows.Forms.Label();
            this.lbl_fecha = new System.Windows.Forms.Label();
            this.btn_cerrar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbl_titulo.Location = new System.Drawing.Point(28, 18);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Text = "Proyecto 2 - Rescate Marino";
            // 
            // lbl_universidad
            // 
            this.lbl_universidad.AutoSize = true;
            this.lbl_universidad.Location = new System.Drawing.Point(30, 70);
            this.lbl_universidad.Name = "lbl_universidad";
            this.lbl_universidad.Text = "Universidad Tecnológica de Panamá";
            // 
            // lbl_facultad
            // 
            this.lbl_facultad.AutoSize = true;
            this.lbl_facultad.Location = new System.Drawing.Point(30, 102);
            this.lbl_facultad.Name = "lbl_facultad";
            this.lbl_facultad.Text = "Facultad de Ingeniería en Sistemas Computacionales";
            // 
            // lbl_carrera
            // 
            this.lbl_carrera.AutoSize = true;
            this.lbl_carrera.Location = new System.Drawing.Point(30, 134);
            this.lbl_carrera.Name = "lbl_carrera";
            this.lbl_carrera.Text = "Lic. en Desarrollo de Software";
            // 
            // lbl_asignatura
            // 
            this.lbl_asignatura.AutoSize = true;
            this.lbl_asignatura.Location = new System.Drawing.Point(30, 166);
            this.lbl_asignatura.Name = "lbl_asignatura";
            this.lbl_asignatura.Text = "Desarrollo de Software IV";
            // 
            // lbl_profesor
            // 
            this.lbl_profesor.AutoSize = true;
            this.lbl_profesor.Location = new System.Drawing.Point(30, 198);
            this.lbl_profesor.Name = "lbl_profesor";
            this.lbl_profesor.Text = "Profesor: Ricardo Chan";
            // 
            // lbl_estudiante
            // 
            this.lbl_estudiante.AutoSize = true;
            this.lbl_estudiante.Location = new System.Drawing.Point(30, 230);
            this.lbl_estudiante.Name = "lbl_estudiante";
            this.lbl_estudiante.Text = "Estudiante: Joel Álvarez";
            // 
            // lbl_cedula
            // 
            this.lbl_cedula.AutoSize = true;
            this.lbl_cedula.Location = new System.Drawing.Point(30, 262);
            this.lbl_cedula.Name = "lbl_cedula";
            this.lbl_cedula.Text = "Cédula: 8-10-141396";
            // 
            // lbl_grupo
            // 
            this.lbl_grupo.AutoSize = true;
            this.lbl_grupo.Location = new System.Drawing.Point(30, 294);
            this.lbl_grupo.Name = "lbl_grupo";
            this.lbl_grupo.Text = "Grupo: 1GS221";
            // 
            // lbl_fecha
            // 
            this.lbl_fecha.AutoSize = true;
            this.lbl_fecha.Location = new System.Drawing.Point(30, 326);
            this.lbl_fecha.Name = "lbl_fecha";
            this.lbl_fecha.Text = "Fecha: 15/11/2026";
            // 
            // btn_cerrar
            // 
            this.btn_cerrar.Location = new System.Drawing.Point(30, 368);
            this.btn_cerrar.Name = "btn_cerrar";
            this.btn_cerrar.Size = new System.Drawing.Size(90, 30);
            this.btn_cerrar.Text = "Cerrar";
            this.btn_cerrar.UseVisualStyleBackColor = true;
            this.btn_cerrar.Click += new System.EventHandler(this.btn_cerrar_Click);
            // 
            // Presentacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 420);
            this.Controls.Add(this.lbl_titulo);
            this.Controls.Add(this.lbl_universidad);
            this.Controls.Add(this.lbl_facultad);
            this.Controls.Add(this.lbl_carrera);
            this.Controls.Add(this.lbl_asignatura);
            this.Controls.Add(this.lbl_profesor);
            this.Controls.Add(this.lbl_estudiante);
            this.Controls.Add(this.lbl_cedula);
            this.Controls.Add(this.lbl_grupo);
            this.Controls.Add(this.lbl_fecha);
            this.Controls.Add(this.btn_cerrar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Presentacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Información del integrante";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lbl_titulo;
        private Label lbl_universidad;
        private Label lbl_facultad;
        private Label lbl_carrera;
        private Label lbl_asignatura;
        private Label lbl_profesor;
        private Label lbl_estudiante;
        private Label lbl_cedula;
        private Label lbl_grupo;
        private Label lbl_fecha;
        private Button btn_cerrar;
    }
}
