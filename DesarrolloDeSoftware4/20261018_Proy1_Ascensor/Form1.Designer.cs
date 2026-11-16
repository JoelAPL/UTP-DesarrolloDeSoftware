namespace _20261018_Proy1_Ascensor
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.lbl_universidad = new System.Windows.Forms.Label();
            this.lbl_facultad = new System.Windows.Forms.Label();
            this.lbl_carrera = new System.Windows.Forms.Label();
            this.lbl_asignatura = new System.Windows.Forms.Label();
            this.lbl_profesor = new System.Windows.Forms.Label();
            this.lbl_estudiante = new System.Windows.Forms.Label();
            this.lbl_cedula = new System.Windows.Forms.Label();
            this.lbl_grupo = new System.Windows.Forms.Label();
            this.lbl_fecha = new System.Windows.Forms.Label();
            this.lbl_titulo = new System.Windows.Forms.Label();
            this.lbl_direccion = new System.Windows.Forms.Label();
            this.btn_ascensor = new System.Windows.Forms.Button();
            this.grp_rango = new System.Windows.Forms.GroupBox();
            this.lbl_desde = new System.Windows.Forms.Label();
            this.cmb_desde = new System.Windows.Forms.ComboBox();
            this.lbl_hasta = new System.Windows.Forms.Label();
            this.cmb_hasta = new System.Windows.Forms.ComboBox();
            this.grp_pisos = new System.Windows.Forms.GroupBox();
            this.rbt_pares = new System.Windows.Forms.RadioButton();
            this.rbt_impares = new System.Windows.Forms.RadioButton();
            this.rbt_todos = new System.Windows.Forms.RadioButton();
            this.grp_estado = new System.Windows.Forms.GroupBox();
            this.rbt_encendido = new System.Windows.Forms.RadioButton();
            this.rbt_mantenimiento = new System.Windows.Forms.RadioButton();
            this.rbt_apagado = new System.Windows.Forms.RadioButton();
            this.tmr_ascensor = new System.Windows.Forms.Timer(this.components);
            this.tmr_espera = new System.Windows.Forms.Timer(this.components);
            this.grp_rango.SuspendLayout();
            this.grp_pisos.SuspendLayout();
            this.grp_estado.SuspendLayout();
            this.SuspendLayout();
            //
            // lbl_universidad
            //
            this.lbl_universidad.AutoSize = true;
            this.lbl_universidad.Location = new System.Drawing.Point(20, 70);
            this.lbl_universidad.Name = "lbl_universidad";
            this.lbl_universidad.Text = "Universidad Tecnológica de Panamá";
            //
            // lbl_facultad
            //
            this.lbl_facultad.AutoSize = true;
            this.lbl_facultad.Location = new System.Drawing.Point(20, 110);
            this.lbl_facultad.Name = "lbl_facultad";
            this.lbl_facultad.Text = "Fac. de Ing. en Sistemas Computacionales";
            //
            // lbl_carrera
            //
            this.lbl_carrera.AutoSize = true;
            this.lbl_carrera.Location = new System.Drawing.Point(20, 150);
            this.lbl_carrera.Name = "lbl_carrera";
            this.lbl_carrera.Text = "Lic. en Desarrollo de Software";
            //
            // lbl_asignatura
            //
            this.lbl_asignatura.AutoSize = true;
            this.lbl_asignatura.Location = new System.Drawing.Point(20, 190);
            this.lbl_asignatura.Name = "lbl_asignatura";
            this.lbl_asignatura.Text = "Desarrollo de Software IV";
            //
            // lbl_profesor
            //
            this.lbl_profesor.AutoSize = true;
            this.lbl_profesor.Location = new System.Drawing.Point(20, 230);
            this.lbl_profesor.Name = "lbl_profesor";
            this.lbl_profesor.Text = "Prof: Ricardo Chan";
            //
            // lbl_estudiante
            //
            this.lbl_estudiante.AutoSize = true;
            this.lbl_estudiante.Location = new System.Drawing.Point(20, 270);
            this.lbl_estudiante.Name = "lbl_estudiante";
            this.lbl_estudiante.Text = "Est: Joel Álvarez";
            //
            // lbl_cedula
            //
            this.lbl_cedula.AutoSize = true;
            this.lbl_cedula.Location = new System.Drawing.Point(20, 310);
            this.lbl_cedula.Name = "lbl_cedula";
            this.lbl_cedula.Text = "Cédula: 8-10-141396";
            //
            // lbl_grupo
            //
            this.lbl_grupo.AutoSize = true;
            this.lbl_grupo.Location = new System.Drawing.Point(20, 350);
            this.lbl_grupo.Name = "lbl_grupo";
            this.lbl_grupo.Text = "Grupo: 1GS221";
            //
            // lbl_fecha
            //
            this.lbl_fecha.AutoSize = true;
            this.lbl_fecha.Location = new System.Drawing.Point(20, 390);
            this.lbl_fecha.Name = "lbl_fecha";
            this.lbl_fecha.Text = "Fecha: 18/10/2026";
            //
            // lbl_titulo
            //
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbl_titulo.Location = new System.Drawing.Point(250, 12);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Text = "Sistema de Llamada del Ascensor";
            //
            // lbl_direccion
            //
            this.lbl_direccion.AutoSize = true;
            this.lbl_direccion.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbl_direccion.Location = new System.Drawing.Point(620, 70);
            this.lbl_direccion.Name = "lbl_direccion";
            this.lbl_direccion.Text = "Detenido";
            //
            // btn_ascensor
            //
            this.btn_ascensor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btn_ascensor.Location = new System.Drawing.Point(330, 460);
            this.btn_ascensor.Name = "btn_ascensor";
            this.btn_ascensor.Size = new System.Drawing.Size(50, 30);
            this.btn_ascensor.TabStop = false;
            this.btn_ascensor.Text = "0";
            //
            // grp_rango
            //
            this.grp_rango.Controls.Add(this.lbl_desde);
            this.grp_rango.Controls.Add(this.cmb_desde);
            this.grp_rango.Controls.Add(this.lbl_hasta);
            this.grp_rango.Controls.Add(this.cmb_hasta);
            this.grp_rango.Location = new System.Drawing.Point(230, 515);
            this.grp_rango.Name = "grp_rango";
            this.grp_rango.Size = new System.Drawing.Size(140, 95);
            this.grp_rango.Text = "Rango";
            //
            // lbl_desde
            //
            this.lbl_desde.AutoSize = true;
            this.lbl_desde.Location = new System.Drawing.Point(10, 28);
            this.lbl_desde.Name = "lbl_desde";
            this.lbl_desde.Text = "Desde";
            //
            // cmb_desde
            //
            this.cmb_desde.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_desde.Location = new System.Drawing.Point(65, 25);
            this.cmb_desde.Name = "cmb_desde";
            this.cmb_desde.Size = new System.Drawing.Size(55, 23);
            this.cmb_desde.SelectedIndexChanged += new System.EventHandler(this.cmb_rango_SelectedIndexChanged);
            //
            // lbl_hasta
            //
            this.lbl_hasta.AutoSize = true;
            this.lbl_hasta.Location = new System.Drawing.Point(10, 61);
            this.lbl_hasta.Name = "lbl_hasta";
            this.lbl_hasta.Text = "Hasta";
            //
            // cmb_hasta
            //
            this.cmb_hasta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_hasta.Location = new System.Drawing.Point(65, 58);
            this.cmb_hasta.Name = "cmb_hasta";
            this.cmb_hasta.Size = new System.Drawing.Size(55, 23);
            this.cmb_hasta.SelectedIndexChanged += new System.EventHandler(this.cmb_rango_SelectedIndexChanged);
            //
            // grp_pisos
            //
            this.grp_pisos.Controls.Add(this.rbt_pares);
            this.grp_pisos.Controls.Add(this.rbt_impares);
            this.grp_pisos.Controls.Add(this.rbt_todos);
            this.grp_pisos.Location = new System.Drawing.Point(390, 515);
            this.grp_pisos.Name = "grp_pisos";
            this.grp_pisos.Size = new System.Drawing.Size(150, 95);
            this.grp_pisos.Text = "Pisos que atiende";
            //
            // rbt_pares
            //
            this.rbt_pares.AutoSize = true;
            this.rbt_pares.Location = new System.Drawing.Point(10, 20);
            this.rbt_pares.Name = "rbt_pares";
            this.rbt_pares.Text = "Pisos Pares";
            //
            // rbt_impares
            //
            this.rbt_impares.AutoSize = true;
            this.rbt_impares.Location = new System.Drawing.Point(10, 44);
            this.rbt_impares.Name = "rbt_impares";
            this.rbt_impares.Text = "Pisos Impares";
            //
            // rbt_todos
            //
            this.rbt_todos.AutoSize = true;
            this.rbt_todos.Checked = true;
            this.rbt_todos.Location = new System.Drawing.Point(10, 68);
            this.rbt_todos.Name = "rbt_todos";
            this.rbt_todos.TabStop = true;
            this.rbt_todos.Text = "Todos los pisos";
            //
            // grp_estado
            //
            this.grp_estado.Controls.Add(this.rbt_encendido);
            this.grp_estado.Controls.Add(this.rbt_mantenimiento);
            this.grp_estado.Controls.Add(this.rbt_apagado);
            this.grp_estado.Location = new System.Drawing.Point(560, 515);
            this.grp_estado.Name = "grp_estado";
            this.grp_estado.Size = new System.Drawing.Size(150, 95);
            this.grp_estado.Text = "Estado";
            //
            // rbt_encendido
            //
            this.rbt_encendido.AutoSize = true;
            this.rbt_encendido.Checked = true;
            this.rbt_encendido.Location = new System.Drawing.Point(10, 20);
            this.rbt_encendido.Name = "rbt_encendido";
            this.rbt_encendido.TabStop = true;
            this.rbt_encendido.Text = "Encendido";
            this.rbt_encendido.CheckedChanged += new System.EventHandler(this.rbt_estado_CheckedChanged);
            //
            // rbt_mantenimiento
            //
            this.rbt_mantenimiento.AutoSize = true;
            this.rbt_mantenimiento.Location = new System.Drawing.Point(10, 44);
            this.rbt_mantenimiento.Name = "rbt_mantenimiento";
            this.rbt_mantenimiento.Text = "Mantenimiento";
            this.rbt_mantenimiento.CheckedChanged += new System.EventHandler(this.rbt_estado_CheckedChanged);
            //
            // rbt_apagado
            //
            this.rbt_apagado.AutoSize = true;
            this.rbt_apagado.Location = new System.Drawing.Point(10, 68);
            this.rbt_apagado.Name = "rbt_apagado";
            this.rbt_apagado.Text = "Apagado";
            this.rbt_apagado.CheckedChanged += new System.EventHandler(this.rbt_estado_CheckedChanged);
            //
            // tmr_ascensor
            //
            this.tmr_ascensor.Interval = 25;
            this.tmr_ascensor.Tick += new System.EventHandler(this.tmr_ascensor_Tick);
            //
            // tmr_espera
            //
            this.tmr_espera.Interval = 3000;
            this.tmr_espera.Tick += new System.EventHandler(this.tmr_espera_Tick);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 630);
            this.Controls.Add(this.grp_estado);
            this.Controls.Add(this.grp_pisos);
            this.Controls.Add(this.grp_rango);
            this.Controls.Add(this.btn_ascensor);
            this.Controls.Add(this.lbl_direccion);
            this.Controls.Add(this.lbl_titulo);
            this.Controls.Add(this.lbl_fecha);
            this.Controls.Add(this.lbl_grupo);
            this.Controls.Add(this.lbl_cedula);
            this.Controls.Add(this.lbl_estudiante);
            this.Controls.Add(this.lbl_profesor);
            this.Controls.Add(this.lbl_asignatura);
            this.Controls.Add(this.lbl_carrera);
            this.Controls.Add(this.lbl_facultad);
            this.Controls.Add(this.lbl_universidad);
            this.Name = "Form1";
            this.Text = "Proyecto 1 - Ascensor";
            this.grp_rango.ResumeLayout(false);
            this.grp_rango.PerformLayout();
            this.grp_pisos.ResumeLayout(false);
            this.grp_pisos.PerformLayout();
            this.grp_estado.ResumeLayout(false);
            this.grp_estado.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lbl_universidad;
        private Label lbl_facultad;
        private Label lbl_carrera;
        private Label lbl_asignatura;
        private Label lbl_profesor;
        private Label lbl_estudiante;
        private Label lbl_cedula;
        private Label lbl_grupo;
        private Label lbl_fecha;
        private Label lbl_titulo;
        private Label lbl_direccion;
        private Button btn_ascensor;
        private GroupBox grp_rango;
        private Label lbl_desde;
        private ComboBox cmb_desde;
        private Label lbl_hasta;
        private ComboBox cmb_hasta;
        private GroupBox grp_pisos;
        private RadioButton rbt_pares;
        private RadioButton rbt_impares;
        private RadioButton rbt_todos;
        private GroupBox grp_estado;
        private RadioButton rbt_encendido;
        private RadioButton rbt_mantenimiento;
        private RadioButton rbt_apagado;
        private System.Windows.Forms.Timer tmr_ascensor;
        private System.Windows.Forms.Timer tmr_espera;
    }
}
