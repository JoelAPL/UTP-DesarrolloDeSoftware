namespace _209260824_Temperatura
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
            this.lbl_titulo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_C = new System.Windows.Forms.TextBox();
            this.lbl_F = new System.Windows.Forms.Label();
            this.txt_F = new System.Windows.Forms.TextBox();
            this.btn_CF = new System.Windows.Forms.Button();
            this.btn_FC = new System.Windows.Forms.Button();
            this.rb_CF = new System.Windows.Forms.RadioButton();
            this.rb_fc = new System.Windows.Forms.RadioButton();
            this.btn_Calcular = new System.Windows.Forms.Button();
            this.hsb_valor = new System.Windows.Forms.HScrollBar();
            this.vsb_valor = new System.Windows.Forms.VScrollBar();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbl_titulo.Location = new System.Drawing.Point(278, 40);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Size = new System.Drawing.Size(281, 37);
            this.lbl_titulo.TabIndex = 0;
            this.lbl_titulo.Text = "Convertir Temperatura";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(194, 116);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "°C";
            // 
            // txt_C
            // 
            this.txt_C.Location = new System.Drawing.Point(261, 112);
            this.txt_C.Name = "txt_C";
            this.txt_C.Size = new System.Drawing.Size(100, 23);
            this.txt_C.TabIndex = 2;
            this.txt_C.TextChanged += new System.EventHandler(this.txt_C_TextChanged);
            // 
            // lbl_F
            // 
            this.lbl_F.AutoSize = true;
            this.lbl_F.Location = new System.Drawing.Point(194, 167);
            this.lbl_F.Name = "lbl_F";
            this.lbl_F.Size = new System.Drawing.Size(18, 15);
            this.lbl_F.TabIndex = 3;
            this.lbl_F.Text = "°F";
            // 
            // txt_F
            // 
            this.txt_F.Location = new System.Drawing.Point(261, 159);
            this.txt_F.Name = "txt_F";
            this.txt_F.Size = new System.Drawing.Size(100, 23);
            this.txt_F.TabIndex = 4;
            // 
            // btn_CF
            // 
            this.btn_CF.Location = new System.Drawing.Point(427, 111);
            this.btn_CF.Name = "btn_CF";
            this.btn_CF.Size = new System.Drawing.Size(75, 23);
            this.btn_CF.TabIndex = 5;
            this.btn_CF.Text = "°C -> °F";
            this.btn_CF.UseVisualStyleBackColor = true;
            this.btn_CF.Click += new System.EventHandler(this.btn_CF_Click);
            // 
            // btn_FC
            // 
            this.btn_FC.Location = new System.Drawing.Point(427, 159);
            this.btn_FC.Name = "btn_FC";
            this.btn_FC.Size = new System.Drawing.Size(75, 23);
            this.btn_FC.TabIndex = 6;
            this.btn_FC.Text = "°F -> °C";
            this.btn_FC.UseVisualStyleBackColor = true;
            this.btn_FC.Click += new System.EventHandler(this.btn_FC_Click);
            // 
            // rb_CF
            // 
            this.rb_CF.AutoSize = true;
            this.rb_CF.Location = new System.Drawing.Point(85, 112);
            this.rb_CF.Name = "rb_CF";
            this.rb_CF.Size = new System.Drawing.Size(54, 19);
            this.rb_CF.TabIndex = 7;
            this.rb_CF.TabStop = true;
            this.rb_CF.Text = "°C-°F";
            this.rb_CF.UseVisualStyleBackColor = true;
            // 
            // rb_fc
            // 
            this.rb_fc.AutoSize = true;
            this.rb_fc.Location = new System.Drawing.Point(88, 164);
            this.rb_fc.Name = "rb_fc";
            this.rb_fc.Size = new System.Drawing.Size(54, 19);
            this.rb_fc.TabIndex = 8;
            this.rb_fc.TabStop = true;
            this.rb_fc.Text = "°F-°C";
            this.rb_fc.UseVisualStyleBackColor = true;
            // 
            // btn_Calcular
            // 
            this.btn_Calcular.Location = new System.Drawing.Point(90, 217);
            this.btn_Calcular.Name = "btn_Calcular";
            this.btn_Calcular.Size = new System.Drawing.Size(75, 23);
            this.btn_Calcular.TabIndex = 9;
            this.btn_Calcular.Text = "Calcular";
            this.btn_Calcular.UseVisualStyleBackColor = true;
            this.btn_Calcular.Click += new System.EventHandler(this.btn_Calcular_Click);
            // 
            // hsb_valor
            // 
            this.hsb_valor.LargeChange = 1;
            this.hsb_valor.Location = new System.Drawing.Point(118, 299);
            this.hsb_valor.Name = "hsb_valor";
            this.hsb_valor.Size = new System.Drawing.Size(480, 32);
            this.hsb_valor.TabIndex = 10;
            this.hsb_valor.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hsb_valor_Scroll);
            // 
            // vsb_valor
            // 
            this.vsb_valor.LargeChange = 1;
            this.vsb_valor.Location = new System.Drawing.Point(646, 77);
            this.vsb_valor.Name = "vsb_valor";
            this.vsb_valor.Size = new System.Drawing.Size(41, 251);
            this.vsb_valor.TabIndex = 11;
            this.vsb_valor.Value = 100;
            this.vsb_valor.Scroll += new System.Windows.Forms.ScrollEventHandler(this.vScrollBar1_Scroll);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(704, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(25, 15);
            this.label2.TabIndex = 12;
            this.label2.Text = "100";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(701, 313);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(13, 15);
            this.label3.TabIndex = 13;
            this.label3.Text = "0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.vsb_valor);
            this.Controls.Add(this.hsb_valor);
            this.Controls.Add(this.btn_Calcular);
            this.Controls.Add(this.rb_fc);
            this.Controls.Add(this.rb_CF);
            this.Controls.Add(this.btn_FC);
            this.Controls.Add(this.btn_CF);
            this.Controls.Add(this.txt_F);
            this.Controls.Add(this.lbl_F);
            this.Controls.Add(this.txt_C);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_titulo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lbl_titulo;
        private Label label1;
        private TextBox txt_C;
        private Label lbl_F;
        private TextBox txt_F;
        private Button btn_CF;
        private Button btn_FC;
        private RadioButton rb_CF;
        private RadioButton rb_fc;
        private Button btn_Calcular;
        private HScrollBar hsb_valor;
        private VScrollBar vsb_valor;
        private Label label2;
        private Label label3;
    }
}