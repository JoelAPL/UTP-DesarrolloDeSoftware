namespace _1GS221_Alvarez_1396_Proy3
{
    partial class ReporteEstudiante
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
            this.pnl_opciones = new System.Windows.Forms.Panel();
            this.lbl_titulo = new System.Windows.Forms.Label();
            this.btn_cedula = new System.Windows.Forms.Button();
            this.btn_apellido = new System.Windows.Forms.Button();
            this.btn_indice = new System.Windows.Forms.Button();
            this.rpv_reporte = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnl_opciones.SuspendLayout();
            this.SuspendLayout();
            //
            // pnl_opciones
            //
            this.pnl_opciones.Controls.Add(this.lbl_titulo);
            this.pnl_opciones.Controls.Add(this.btn_cedula);
            this.pnl_opciones.Controls.Add(this.btn_apellido);
            this.pnl_opciones.Controls.Add(this.btn_indice);
            this.pnl_opciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_opciones.Location = new System.Drawing.Point(0, 0);
            this.pnl_opciones.Name = "pnl_opciones";
            this.pnl_opciones.Size = new System.Drawing.Size(1060, 56);
            //
            // lbl_titulo
            //
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbl_titulo.Location = new System.Drawing.Point(16, 12);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Text = "Reporte de Estudiantes";
            //
            // btn_cedula
            //
            this.btn_cedula.Location = new System.Drawing.Point(330, 12);
            this.btn_cedula.Name = "btn_cedula";
            this.btn_cedula.Size = new System.Drawing.Size(140, 32);
            this.btn_cedula.Text = "Ordenar por cédula";
            this.btn_cedula.UseVisualStyleBackColor = true;
            this.btn_cedula.Click += new System.EventHandler(this.btn_cedula_Click);
            //
            // btn_apellido
            //
            this.btn_apellido.Location = new System.Drawing.Point(480, 12);
            this.btn_apellido.Name = "btn_apellido";
            this.btn_apellido.Size = new System.Drawing.Size(140, 32);
            this.btn_apellido.Text = "Ordenar por apellido";
            this.btn_apellido.UseVisualStyleBackColor = true;
            this.btn_apellido.Click += new System.EventHandler(this.btn_apellido_Click);
            //
            // btn_indice
            //
            this.btn_indice.Location = new System.Drawing.Point(630, 12);
            this.btn_indice.Name = "btn_indice";
            this.btn_indice.Size = new System.Drawing.Size(140, 32);
            this.btn_indice.Text = "Ordenar por índice";
            this.btn_indice.UseVisualStyleBackColor = true;
            this.btn_indice.Click += new System.EventHandler(this.btn_indice_Click);
            //
            // rpv_reporte
            //
            this.rpv_reporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rpv_reporte.Location = new System.Drawing.Point(0, 56);
            this.rpv_reporte.Name = "rpv_reporte";
            this.rpv_reporte.Size = new System.Drawing.Size(1060, 559);
            //
            // ReporteEstudiante
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 615);
            this.Controls.Add(this.rpv_reporte);
            this.Controls.Add(this.pnl_opciones);
            this.Name = "ReporteEstudiante";
            this.Text = "Reporte de Estudiantes";
            this.pnl_opciones.ResumeLayout(false);
            this.pnl_opciones.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel pnl_opciones;
        private Label lbl_titulo;
        private Button btn_cedula;
        private Button btn_apellido;
        private Button btn_indice;
        private Microsoft.Reporting.WinForms.ReportViewer rpv_reporte;
    }
}
