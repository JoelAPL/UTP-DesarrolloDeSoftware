namespace _1GS221_Alvarez_1396_Proy3
{
    partial class Principal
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
            this.mns_menu = new System.Windows.Forms.MenuStrip();
            this.mnu_inicio = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_presentacion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_salir = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_mantenimiento = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_mant_estudiante = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_mant_profesor = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_reporte = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_rep_estudiante = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_rep_profesor = new System.Windows.Forms.ToolStripMenuItem();
            this.mns_menu.SuspendLayout();
            this.SuspendLayout();
            //
            // mns_menu
            //
            this.mns_menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnu_inicio, this.mnu_mantenimiento, this.mnu_reporte });
            this.mns_menu.Location = new System.Drawing.Point(0, 0);
            this.mns_menu.Name = "mns_menu";
            this.mns_menu.Size = new System.Drawing.Size(1060, 24);
            //
            // mnu_inicio
            //
            this.mnu_inicio.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnu_presentacion, this.mnu_salir });
            this.mnu_inicio.Name = "mnu_inicio";
            this.mnu_inicio.Text = "Inicio";
            //
            // mnu_presentacion
            //
            this.mnu_presentacion.Name = "mnu_presentacion";
            this.mnu_presentacion.Text = "Presentación";
            this.mnu_presentacion.Click += new System.EventHandler(this.mnu_presentacion_Click);
            //
            // mnu_salir
            //
            this.mnu_salir.Name = "mnu_salir";
            this.mnu_salir.Text = "Salir";
            this.mnu_salir.Click += new System.EventHandler(this.mnu_salir_Click);
            //
            // mnu_mantenimiento
            //
            this.mnu_mantenimiento.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnu_mant_estudiante, this.mnu_mant_profesor });
            this.mnu_mantenimiento.Name = "mnu_mantenimiento";
            this.mnu_mantenimiento.Text = "Mantenimiento";
            //
            // mnu_mant_estudiante
            //
            this.mnu_mant_estudiante.Name = "mnu_mant_estudiante";
            this.mnu_mant_estudiante.Text = "Estudiante";
            this.mnu_mant_estudiante.Click += new System.EventHandler(this.mnu_mant_estudiante_Click);
            //
            // mnu_mant_profesor
            //
            this.mnu_mant_profesor.Name = "mnu_mant_profesor";
            this.mnu_mant_profesor.Text = "Profesor";
            this.mnu_mant_profesor.Click += new System.EventHandler(this.mnu_mant_profesor_Click);
            //
            // mnu_reporte
            //
            this.mnu_reporte.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnu_rep_estudiante, this.mnu_rep_profesor });
            this.mnu_reporte.Name = "mnu_reporte";
            this.mnu_reporte.Text = "Reporte";
            //
            // mnu_rep_estudiante
            //
            this.mnu_rep_estudiante.Name = "mnu_rep_estudiante";
            this.mnu_rep_estudiante.Text = "Estudiante";
            this.mnu_rep_estudiante.Click += new System.EventHandler(this.mnu_rep_estudiante_Click);
            //
            // mnu_rep_profesor
            //
            this.mnu_rep_profesor.Name = "mnu_rep_profesor";
            this.mnu_rep_profesor.Text = "Profesor";
            this.mnu_rep_profesor.Click += new System.EventHandler(this.mnu_rep_profesor_Click);
            //
            // Principal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 620);
            this.Controls.Add(this.mns_menu);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.mns_menu;
            this.Name = "Principal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UTP - Administración de Estudiantes y Profesores";
            this.Load += new System.EventHandler(this.Principal_Load);
            this.mns_menu.ResumeLayout(false);
            this.mns_menu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MenuStrip mns_menu;
        private ToolStripMenuItem mnu_inicio;
        private ToolStripMenuItem mnu_presentacion;
        private ToolStripMenuItem mnu_salir;
        private ToolStripMenuItem mnu_mantenimiento;
        private ToolStripMenuItem mnu_mant_estudiante;
        private ToolStripMenuItem mnu_mant_profesor;
        private ToolStripMenuItem mnu_reporte;
        private ToolStripMenuItem mnu_rep_estudiante;
        private ToolStripMenuItem mnu_rep_profesor;
    }
}
