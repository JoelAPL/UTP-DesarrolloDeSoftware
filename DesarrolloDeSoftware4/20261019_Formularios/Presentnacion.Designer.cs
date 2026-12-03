namespace _20261019_Formularios
{
    partial class Presentnacion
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
            this.lbl_numero = new System.Windows.Forms.Label();
            this.txt_numero = new System.Windows.Forms.TextBox();
            this.lbl_res = new System.Windows.Forms.Label();
            this.txt_Res = new System.Windows.Forms.TextBox();
            this.btn_doble = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbl_titulo.Location = new System.Drawing.Point(322, 48);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Size = new System.Drawing.Size(168, 37);
            this.lbl_titulo.TabIndex = 0;
            this.lbl_titulo.Text = "Presentacion";
            // 
            // lbl_numero
            // 
            this.lbl_numero.AutoSize = true;
            this.lbl_numero.Location = new System.Drawing.Point(186, 157);
            this.lbl_numero.Name = "lbl_numero";
            this.lbl_numero.Size = new System.Drawing.Size(51, 15);
            this.lbl_numero.TabIndex = 1;
            this.lbl_numero.Text = "Numero";
            // 
            // txt_numero
            // 
            this.txt_numero.Location = new System.Drawing.Point(304, 149);
            this.txt_numero.Name = "txt_numero";
            this.txt_numero.Size = new System.Drawing.Size(100, 23);
            this.txt_numero.TabIndex = 2;
            // 
            // lbl_res
            // 
            this.lbl_res.AutoSize = true;
            this.lbl_res.Location = new System.Drawing.Point(185, 197);
            this.lbl_res.Name = "lbl_res";
            this.lbl_res.Size = new System.Drawing.Size(25, 15);
            this.lbl_res.TabIndex = 3;
            this.lbl_res.Text = "Res";
            // 
            // txt_Res
            // 
            this.txt_Res.Location = new System.Drawing.Point(306, 191);
            this.txt_Res.Name = "txt_Res";
            this.txt_Res.Size = new System.Drawing.Size(100, 23);
            this.txt_Res.TabIndex = 4;
            // 
            // btn_doble
            // 
            this.btn_doble.Location = new System.Drawing.Point(300, 247);
            this.btn_doble.Name = "btn_doble";
            this.btn_doble.Size = new System.Drawing.Size(75, 23);
            this.btn_doble.TabIndex = 5;
            this.btn_doble.Text = "Doble";
            this.btn_doble.UseVisualStyleBackColor = true;
            this.btn_doble.Click += new System.EventHandler(this.btn_doble_Click);
            // 
            // Presentnacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_doble);
            this.Controls.Add(this.txt_Res);
            this.Controls.Add(this.lbl_res);
            this.Controls.Add(this.txt_numero);
            this.Controls.Add(this.lbl_numero);
            this.Controls.Add(this.lbl_titulo);
            this.Name = "Presentnacion";
            this.Text = "Presentnacion";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lbl_titulo;
        private Label lbl_numero;
        private TextBox txt_numero;
        private Label lbl_res;
        private TextBox txt_Res;
        private Button btn_doble;
    }
}