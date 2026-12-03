namespace _1GS221_Alvarez_1396_Proy3
{
    partial class ReporteProfesor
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
            this.btn_codigo = new System.Windows.Forms.Button();
            this.btn_cedula = new System.Windows.Forms.Button();
            this.btn_apellido = new System.Windows.Forms.Button();
            this.btn_salario = new System.Windows.Forms.Button();
            this.rpv_reporte = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnl_opciones.SuspendLayout();
            this.SuspendLayout();
            //
            // pnl_opciones
            //
            this.pnl_opciones.Controls.Add(this.lbl_titulo);
            this.pnl_opciones.Controls.Add(this.btn_codigo);
            this.pnl_opciones.Controls.Add(this.btn_cedula);
            this.pnl_opciones.Controls.Add(this.btn_apellido);
            this.pnl_opciones.Controls.Add(this.btn_salario);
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
            this.lbl_titulo.Text = "Reporte de Profesores";
            //
            // btn_codigo
            //
            this.btn_codigo.Location = new System.Drawing.Point(330, 12);
            this.btn_codigo.Name = "btn_codigo";
            this.btn_codigo.Size = new System.Drawing.Size(140, 32);
            this.btn_codigo.Text = "Ordenar por código";
            this.btn_codigo.UseVisualStyleBackColor = true;
            this.btn_codigo.Click += new System.EventHandler(this.btn_codigo_Click);
            //
            // btn_cedula
            //
            this.btn_cedula.Location = new System.Drawing.Point(480, 12);
            this.btn_cedula.Name = "btn_cedula";
            this.btn_cedula.Size = new System.Drawing.Size(140, 32);
            this.btn_cedula.Text = "Ordenar por cédula";
            this.btn_cedula.UseVisualStyleBackColor = true;
            this.btn_cedula.Click += new System.EventHandler(this.btn_cedula_Click);
            //
            // btn_apellido
            //
            this.btn_apellido.Location = new System.Drawing.Point(630, 12);
            this.btn_apellido.Name = "btn_apellido";
            this.btn_apellido.Size = new System.Drawing.Size(140, 32);
            this.btn_apellido.Text = "Ordenar por apellido";
            this.btn_apellido.UseVisualStyleBackColor = true;
            this.btn_apellido.Click += new System.EventHandler(this.btn_apellido_Click);
            //
            // btn_salario
            //
            this.btn_salario.Location = new System.Drawing.Point(780, 12);
            this.btn_salario.Name = "btn_salario";
            this.btn_salario.Size = new System.Drawing.Size(140, 32);
            this.btn_salario.Text = "Ordenar por salario";
            this.btn_salario.UseVisualStyleBackColor = true;
            this.btn_salario.Click += new System.EventHandler(this.btn_salario_Click);
            //
            // rpv_reporte
            //
            this.rpv_reporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rpv_reporte.Location = new System.Drawing.Point(0, 56);
            this.rpv_reporte.Name = "rpv_reporte";
            this.rpv_reporte.Size = new System.Drawing.Size(1060, 559);
            //
            // ReporteProfesor
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 615);
            this.Controls.Add(this.rpv_reporte);
            this.Controls.Add(this.pnl_opciones);
            this.Name = "ReporteProfesor";
            this.Text = "Reporte de Profesores";
            this.pnl_opciones.ResumeLayout(false);
            this.pnl_opciones.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel pnl_opciones;
        private Label lbl_titulo;
        private Button btn_codigo;
        private Button btn_cedula;
        private Button btn_apellido;
        private Button btn_salario;
        private Microsoft.Reporting.WinForms.ReportViewer rpv_reporte;
    }
}
