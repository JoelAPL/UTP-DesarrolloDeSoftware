namespace _20260826_Usuario_Adivina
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
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Computadora = new System.Windows.Forms.Label();
            this.txt_Computadora = new System.Windows.Forms.TextBox();
            this.lbl_Usuario = new System.Windows.Forms.Label();
            this.txt_Usuario = new System.Windows.Forms.TextBox();
            this.lbl_Mensaje = new System.Windows.Forms.Label();
            this.txt_Mensaje = new System.Windows.Forms.TextBox();
            this.lbl_intentos = new System.Windows.Forms.Label();
            this.txt_Intentos = new System.Windows.Forms.TextBox();
            this.btn_Inicio = new System.Windows.Forms.Button();
            this.btn_Validar = new System.Windows.Forms.Button();
            this.txt_Compare = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(252, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(235, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Advina un número";
            // 
            // lbl_Computadora
            // 
            this.lbl_Computadora.AutoSize = true;
            this.lbl_Computadora.Location = new System.Drawing.Point(124, 110);
            this.lbl_Computadora.Name = "lbl_Computadora";
            this.lbl_Computadora.Size = new System.Drawing.Size(81, 15);
            this.lbl_Computadora.TabIndex = 1;
            this.lbl_Computadora.Text = "Computadora";
            // 
            // txt_Computadora
            // 
            this.txt_Computadora.Location = new System.Drawing.Point(253, 108);
            this.txt_Computadora.Name = "txt_Computadora";
            this.txt_Computadora.Size = new System.Drawing.Size(100, 23);
            this.txt_Computadora.TabIndex = 2;
            // 
            // lbl_Usuario
            // 
            this.lbl_Usuario.AutoSize = true;
            this.lbl_Usuario.Location = new System.Drawing.Point(125, 151);
            this.lbl_Usuario.Name = "lbl_Usuario";
            this.lbl_Usuario.Size = new System.Drawing.Size(47, 15);
            this.lbl_Usuario.TabIndex = 3;
            this.lbl_Usuario.Text = "Usuario";
            // 
            // txt_Usuario
            // 
            this.txt_Usuario.Location = new System.Drawing.Point(252, 148);
            this.txt_Usuario.Name = "txt_Usuario";
            this.txt_Usuario.Size = new System.Drawing.Size(100, 23);
            this.txt_Usuario.TabIndex = 4;
            // 
            // lbl_Mensaje
            // 
            this.lbl_Mensaje.AutoSize = true;
            this.lbl_Mensaje.Location = new System.Drawing.Point(125, 191);
            this.lbl_Mensaje.Name = "lbl_Mensaje";
            this.lbl_Mensaje.Size = new System.Drawing.Size(51, 15);
            this.lbl_Mensaje.TabIndex = 5;
            this.lbl_Mensaje.Text = "Mensaje";
            this.lbl_Mensaje.Click += new System.EventHandler(this.lbl_Mensaje_Click);
            // 
            // txt_Mensaje
            // 
            this.txt_Mensaje.Location = new System.Drawing.Point(253, 191);
            this.txt_Mensaje.Name = "txt_Mensaje";
            this.txt_Mensaje.Size = new System.Drawing.Size(100, 23);
            this.txt_Mensaje.TabIndex = 6;
            // 
            // lbl_intentos
            // 
            this.lbl_intentos.AutoSize = true;
            this.lbl_intentos.Location = new System.Drawing.Point(125, 237);
            this.lbl_intentos.Name = "lbl_intentos";
            this.lbl_intentos.Size = new System.Drawing.Size(50, 15);
            this.lbl_intentos.TabIndex = 7;
            this.lbl_intentos.Text = "Intentos";
            // 
            // txt_Intentos
            // 
            this.txt_Intentos.Location = new System.Drawing.Point(253, 234);
            this.txt_Intentos.Name = "txt_Intentos";
            this.txt_Intentos.Size = new System.Drawing.Size(100, 23);
            this.txt_Intentos.TabIndex = 8;
            this.txt_Intentos.Text = "0";
            // 
            // btn_Inicio
            // 
            this.btn_Inicio.Location = new System.Drawing.Point(396, 110);
            this.btn_Inicio.Name = "btn_Inicio";
            this.btn_Inicio.Size = new System.Drawing.Size(75, 23);
            this.btn_Inicio.TabIndex = 9;
            this.btn_Inicio.Text = "Inicio";
            this.btn_Inicio.UseVisualStyleBackColor = true;
            this.btn_Inicio.Click += new System.EventHandler(this.btn_Inicio_Click);
            // 
            // btn_Validar
            // 
            this.btn_Validar.Enabled = false;
            this.btn_Validar.Location = new System.Drawing.Point(399, 150);
            this.btn_Validar.Name = "btn_Validar";
            this.btn_Validar.Size = new System.Drawing.Size(75, 23);
            this.btn_Validar.TabIndex = 10;
            this.btn_Validar.Text = "Validar";
            this.btn_Validar.UseVisualStyleBackColor = true;
            this.btn_Validar.Click += new System.EventHandler(this.btn_Validar_Click);
            // 
            // txt_Compare
            // 
            this.txt_Compare.Location = new System.Drawing.Point(257, 280);
            this.txt_Compare.Name = "txt_Compare";
            this.txt_Compare.Size = new System.Drawing.Size(100, 23);
            this.txt_Compare.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txt_Compare);
            this.Controls.Add(this.btn_Validar);
            this.Controls.Add(this.btn_Inicio);
            this.Controls.Add(this.txt_Intentos);
            this.Controls.Add(this.lbl_intentos);
            this.Controls.Add(this.txt_Mensaje);
            this.Controls.Add(this.lbl_Mensaje);
            this.Controls.Add(this.txt_Usuario);
            this.Controls.Add(this.lbl_Usuario);
            this.Controls.Add(this.txt_Computadora);
            this.Controls.Add(this.lbl_Computadora);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Label lbl_Computadora;
        private TextBox txt_Computadora;
        private Label lbl_Usuario;
        private TextBox txt_Usuario;
        private Label lbl_Mensaje;
        private TextBox txt_Mensaje;
        private Label lbl_intentos;
        private TextBox txt_Intentos;
        private Button btn_Inicio;
        private Button btn_Validar;
        private TextBox txt_Compare;
    }
}