namespace _1GS221_Alvarez_1396_Proy2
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
            this.pnl_superior = new System.Windows.Forms.Panel();
            this.lbl_tiempo = new System.Windows.Forms.Label();
            this.lbl_puntaje = new System.Windows.Forms.Label();
            this.lbl_nivel = new System.Windows.Forms.Label();
            this.lbl_vidas = new System.Windows.Forms.Label();
            this.lbl_rescatados = new System.Windows.Forms.Label();
            this.lbl_gasolina = new System.Windows.Forms.Label();
            this.pgb_gasolina = new System.Windows.Forms.ProgressBar();
            this.lbl_carga = new System.Windows.Forms.Label();
            this.lbl_velocidad = new System.Windows.Forms.Label();
            this.lbl_mensaje = new System.Windows.Forms.Label();
            this.btn_iniciar = new System.Windows.Forms.Button();
            this.btn_pausa = new System.Windows.Forms.Button();
            this.btn_integrante = new System.Windows.Forms.Button();
            this.pnl_mar = new System.Windows.Forms.Panel();
            this.tmr_juego = new System.Windows.Forms.Timer(this.components);
            this.tmr_sobreviviente = new System.Windows.Forms.Timer(this.components);
            this.tmr_reloj = new System.Windows.Forms.Timer(this.components);
            this.pnl_superior.SuspendLayout();
            this.SuspendLayout();
            //
            // pnl_superior
            //
            this.pnl_superior.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(70)))));
            this.pnl_superior.Controls.Add(this.lbl_tiempo);
            this.pnl_superior.Controls.Add(this.lbl_puntaje);
            this.pnl_superior.Controls.Add(this.lbl_nivel);
            this.pnl_superior.Controls.Add(this.lbl_vidas);
            this.pnl_superior.Controls.Add(this.lbl_rescatados);
            this.pnl_superior.Controls.Add(this.lbl_gasolina);
            this.pnl_superior.Controls.Add(this.pgb_gasolina);
            this.pnl_superior.Controls.Add(this.lbl_carga);
            this.pnl_superior.Controls.Add(this.lbl_velocidad);
            this.pnl_superior.Controls.Add(this.lbl_mensaje);
            this.pnl_superior.Controls.Add(this.btn_iniciar);
            this.pnl_superior.Controls.Add(this.btn_pausa);
            this.pnl_superior.Controls.Add(this.btn_integrante);
            this.pnl_superior.ForeColor = System.Drawing.Color.White;
            this.pnl_superior.Location = new System.Drawing.Point(0, 0);
            this.pnl_superior.Name = "pnl_superior";
            this.pnl_superior.Size = new System.Drawing.Size(1000, 70);
            //
            // lbl_tiempo
            //
            this.lbl_tiempo.AutoSize = true;
            this.lbl_tiempo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbl_tiempo.Location = new System.Drawing.Point(12, 8);
            this.lbl_tiempo.Name = "lbl_tiempo";
            this.lbl_tiempo.Text = "Tiempo: 00:00";
            //
            // lbl_puntaje
            //
            this.lbl_puntaje.AutoSize = true;
            this.lbl_puntaje.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbl_puntaje.Location = new System.Drawing.Point(150, 8);
            this.lbl_puntaje.Name = "lbl_puntaje";
            this.lbl_puntaje.Text = "Puntaje: 0";
            //
            // lbl_nivel
            //
            this.lbl_nivel.AutoSize = true;
            this.lbl_nivel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbl_nivel.Location = new System.Drawing.Point(280, 8);
            this.lbl_nivel.Name = "lbl_nivel";
            this.lbl_nivel.Text = "Nivel: 1";
            //
            // lbl_vidas
            //
            this.lbl_vidas.AutoSize = true;
            this.lbl_vidas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbl_vidas.Location = new System.Drawing.Point(370, 8);
            this.lbl_vidas.Name = "lbl_vidas";
            this.lbl_vidas.Text = "Vidas: 5";
            //
            // lbl_rescatados
            //
            this.lbl_rescatados.AutoSize = true;
            this.lbl_rescatados.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbl_rescatados.Location = new System.Drawing.Point(460, 8);
            this.lbl_rescatados.Name = "lbl_rescatados";
            this.lbl_rescatados.Text = "Rescatados: 0";
            //
            // lbl_gasolina
            //
            this.lbl_gasolina.AutoSize = true;
            this.lbl_gasolina.Location = new System.Drawing.Point(12, 42);
            this.lbl_gasolina.Name = "lbl_gasolina";
            this.lbl_gasolina.Text = "Gasolina: 60 s";
            //
            // pgb_gasolina
            //
            this.pgb_gasolina.Location = new System.Drawing.Point(110, 42);
            this.pgb_gasolina.Maximum = 60;
            this.pgb_gasolina.Name = "pgb_gasolina";
            this.pgb_gasolina.Size = new System.Drawing.Size(150, 16);
            this.pgb_gasolina.Value = 60;
            //
            // lbl_carga
            //
            this.lbl_carga.AutoSize = true;
            this.lbl_carga.Location = new System.Drawing.Point(280, 42);
            this.lbl_carga.Name = "lbl_carga";
            this.lbl_carga.Text = "En la lancha: 0/3";
            //
            // lbl_velocidad
            //
            this.lbl_velocidad.AutoSize = true;
            this.lbl_velocidad.Location = new System.Drawing.Point(400, 42);
            this.lbl_velocidad.Name = "lbl_velocidad";
            this.lbl_velocidad.Text = "Velocidad: 0 px/s";
            //
            // lbl_mensaje
            //
            this.lbl_mensaje.AutoSize = true;
            this.lbl_mensaje.ForeColor = System.Drawing.Color.Gold;
            this.lbl_mensaje.Location = new System.Drawing.Point(530, 42);
            this.lbl_mensaje.Name = "lbl_mensaje";
            this.lbl_mensaje.Text = "";
            //
            // btn_iniciar
            //
            this.btn_iniciar.ForeColor = System.Drawing.Color.Black;
            this.btn_iniciar.Location = new System.Drawing.Point(700, 18);
            this.btn_iniciar.Name = "btn_iniciar";
            this.btn_iniciar.Size = new System.Drawing.Size(90, 32);
            this.btn_iniciar.TabStop = false;
            this.btn_iniciar.Text = "Iniciar";
            this.btn_iniciar.UseVisualStyleBackColor = true;
            this.btn_iniciar.Click += new System.EventHandler(this.btn_iniciar_Click);
            //
            // btn_pausa
            //
            this.btn_pausa.Enabled = false;
            this.btn_pausa.ForeColor = System.Drawing.Color.Black;
            this.btn_pausa.Location = new System.Drawing.Point(796, 18);
            this.btn_pausa.Name = "btn_pausa";
            this.btn_pausa.Size = new System.Drawing.Size(90, 32);
            this.btn_pausa.TabStop = false;
            this.btn_pausa.Text = "Pausa";
            this.btn_pausa.UseVisualStyleBackColor = true;
            this.btn_pausa.Click += new System.EventHandler(this.btn_pausa_Click);
            //
            // btn_integrante
            //
            this.btn_integrante.ForeColor = System.Drawing.Color.Black;
            this.btn_integrante.Location = new System.Drawing.Point(892, 18);
            this.btn_integrante.Name = "btn_integrante";
            this.btn_integrante.Size = new System.Drawing.Size(96, 32);
            this.btn_integrante.TabStop = false;
            this.btn_integrante.Text = "Integrante";
            this.btn_integrante.UseVisualStyleBackColor = true;
            this.btn_integrante.Click += new System.EventHandler(this.btn_integrante_Click);
            //
            // pnl_mar
            //
            this.pnl_mar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(110)))), ((int)(((byte)(170)))));
            this.pnl_mar.Location = new System.Drawing.Point(0, 70);
            this.pnl_mar.Name = "pnl_mar";
            this.pnl_mar.Size = new System.Drawing.Size(1000, 550);
            //
            // tmr_juego
            //
            this.tmr_juego.Interval = 50;
            this.tmr_juego.Tick += new System.EventHandler(this.tmr_juego_Tick);
            //
            // tmr_sobreviviente
            //
            this.tmr_sobreviviente.Interval = 5000;
            this.tmr_sobreviviente.Tick += new System.EventHandler(this.tmr_sobreviviente_Tick);
            //
            // tmr_reloj
            //
            this.tmr_reloj.Interval = 1000;
            this.tmr_reloj.Tick += new System.EventHandler(this.tmr_reloj_Tick);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.pnl_mar);
            this.Controls.Add(this.pnl_superior);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rescate Marino";
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            this.pnl_superior.ResumeLayout(false);
            this.pnl_superior.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel pnl_superior;
        private Label lbl_tiempo;
        private Label lbl_puntaje;
        private Label lbl_nivel;
        private Label lbl_vidas;
        private Label lbl_rescatados;
        private Label lbl_gasolina;
        private ProgressBar pgb_gasolina;
        private Label lbl_carga;
        private Label lbl_velocidad;
        private Label lbl_mensaje;
        private Button btn_iniciar;
        private Button btn_pausa;
        private Button btn_integrante;
        private Panel pnl_mar;
        private System.Windows.Forms.Timer tmr_juego;
        private System.Windows.Forms.Timer tmr_sobreviviente;
        private System.Windows.Forms.Timer tmr_reloj;
    }
}
