namespace _20260909_Mover1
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
            this.btn_boton = new System.Windows.Forms.Button();
            this.btn_bajar = new System.Windows.Forms.Button();
            this.btn_subir = new System.Windows.Forms.Button();
            this.btn_izquierda = new System.Windows.Forms.Button();
            this.btn_derecha = new System.Windows.Forms.Button();
            this.btn_subir2 = new System.Windows.Forms.Button();
            this.btn_bajar2 = new System.Windows.Forms.Button();
            this.btn_izquierda2 = new System.Windows.Forms.Button();
            this.btn_derecha2 = new System.Windows.Forms.Button();
            this.tmr_boton = new System.Windows.Forms.Timer(this.components);
            this.lbl_y = new System.Windows.Forms.Label();
            this.txt_y = new System.Windows.Forms.TextBox();
            this.lbl_thisheight = new System.Windows.Forms.Label();
            this.txt_thisheight = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btn_boton
            // 
            this.btn_boton.Location = new System.Drawing.Point(175, 155);
            this.btn_boton.Name = "btn_boton";
            this.btn_boton.Size = new System.Drawing.Size(75, 23);
            this.btn_boton.TabIndex = 0;
            this.btn_boton.Text = "Boton";
            this.btn_boton.UseVisualStyleBackColor = true;
            // 
            // btn_bajar
            // 
            this.btn_bajar.Location = new System.Drawing.Point(609, 84);
            this.btn_bajar.Name = "btn_bajar";
            this.btn_bajar.Size = new System.Drawing.Size(75, 23);
            this.btn_bajar.TabIndex = 1;
            this.btn_bajar.Text = "Bajar";
            this.btn_bajar.UseVisualStyleBackColor = true;
            this.btn_bajar.Click += new System.EventHandler(this.btn_bajar_Click);
            // 
            // btn_subir
            // 
            this.btn_subir.Location = new System.Drawing.Point(609, 37);
            this.btn_subir.Name = "btn_subir";
            this.btn_subir.Size = new System.Drawing.Size(75, 23);
            this.btn_subir.TabIndex = 2;
            this.btn_subir.Text = "Subir";
            this.btn_subir.UseVisualStyleBackColor = true;
            this.btn_subir.Click += new System.EventHandler(this.btn_subir_Click);
            // 
            // btn_izquierda
            // 
            this.btn_izquierda.Location = new System.Drawing.Point(528, 64);
            this.btn_izquierda.Name = "btn_izquierda";
            this.btn_izquierda.Size = new System.Drawing.Size(75, 23);
            this.btn_izquierda.TabIndex = 3;
            this.btn_izquierda.Text = "Izquierda";
            this.btn_izquierda.UseVisualStyleBackColor = true;
            this.btn_izquierda.Click += new System.EventHandler(this.btn_izquierda_Click);
            // 
            // btn_derecha
            // 
            this.btn_derecha.Location = new System.Drawing.Point(690, 64);
            this.btn_derecha.Name = "btn_derecha";
            this.btn_derecha.Size = new System.Drawing.Size(75, 23);
            this.btn_derecha.TabIndex = 4;
            this.btn_derecha.Text = "Derecha";
            this.btn_derecha.UseVisualStyleBackColor = true;
            this.btn_derecha.Click += new System.EventHandler(this.btn_derecha_Click);
            // 
            // btn_subir2
            // 
            this.btn_subir2.Location = new System.Drawing.Point(609, 155);
            this.btn_subir2.Name = "btn_subir2";
            this.btn_subir2.Size = new System.Drawing.Size(75, 23);
            this.btn_subir2.TabIndex = 5;
            this.btn_subir2.Text = "Subir";
            this.btn_subir2.UseVisualStyleBackColor = true;
            this.btn_subir2.Click += new System.EventHandler(this.btn_subir2_Click);
            // 
            // btn_bajar2
            // 
            this.btn_bajar2.Location = new System.Drawing.Point(609, 204);
            this.btn_bajar2.Name = "btn_bajar2";
            this.btn_bajar2.Size = new System.Drawing.Size(75, 23);
            this.btn_bajar2.TabIndex = 6;
            this.btn_bajar2.Text = "Bajar";
            this.btn_bajar2.UseVisualStyleBackColor = true;
            this.btn_bajar2.Click += new System.EventHandler(this.btn_bajar2_Click);
            // 
            // btn_izquierda2
            // 
            this.btn_izquierda2.Location = new System.Drawing.Point(528, 182);
            this.btn_izquierda2.Name = "btn_izquierda2";
            this.btn_izquierda2.Size = new System.Drawing.Size(75, 23);
            this.btn_izquierda2.TabIndex = 7;
            this.btn_izquierda2.Text = "Izquierda";
            this.btn_izquierda2.UseVisualStyleBackColor = true;
            this.btn_izquierda2.Click += new System.EventHandler(this.btn_izquierda2_Click);
            // 
            // btn_derecha2
            // 
            this.btn_derecha2.Location = new System.Drawing.Point(690, 182);
            this.btn_derecha2.Name = "btn_derecha2";
            this.btn_derecha2.Size = new System.Drawing.Size(75, 23);
            this.btn_derecha2.TabIndex = 8;
            this.btn_derecha2.Text = "Derecha";
            this.btn_derecha2.UseVisualStyleBackColor = true;
            this.btn_derecha2.Click += new System.EventHandler(this.btn_derecha2_Click);
            // 
            // tmr_boton
            // 
            this.tmr_boton.Enabled = true;
            this.tmr_boton.Interval = 300;
            this.tmr_boton.Tick += new System.EventHandler(this.tmr_boton_Tick);
            // 
            // lbl_y
            // 
            this.lbl_y.AutoSize = true;
            this.lbl_y.Location = new System.Drawing.Point(522, 244);
            this.lbl_y.Name = "lbl_y";
            this.lbl_y.Size = new System.Drawing.Size(13, 15);
            this.lbl_y.TabIndex = 9;
            this.lbl_y.Text = "y";
            // 
            // txt_y
            // 
            this.txt_y.Location = new System.Drawing.Point(574, 241);
            this.txt_y.Name = "txt_y";
            this.txt_y.Size = new System.Drawing.Size(100, 23);
            this.txt_y.TabIndex = 10;
            // 
            // lbl_thisheight
            // 
            this.lbl_thisheight.AutoSize = true;
            this.lbl_thisheight.Location = new System.Drawing.Point(522, 289);
            this.lbl_thisheight.Name = "lbl_thisheight";
            this.lbl_thisheight.Size = new System.Drawing.Size(63, 15);
            this.lbl_thisheight.TabIndex = 11;
            this.lbl_thisheight.Text = "this.height";
            // 
            // txt_thisheight
            // 
            this.txt_thisheight.Location = new System.Drawing.Point(609, 281);
            this.txt_thisheight.Name = "txt_thisheight";
            this.txt_thisheight.Size = new System.Drawing.Size(100, 23);
            this.txt_thisheight.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txt_thisheight);
            this.Controls.Add(this.lbl_thisheight);
            this.Controls.Add(this.txt_y);
            this.Controls.Add(this.lbl_y);
            this.Controls.Add(this.btn_derecha2);
            this.Controls.Add(this.btn_izquierda2);
            this.Controls.Add(this.btn_bajar2);
            this.Controls.Add(this.btn_subir2);
            this.Controls.Add(this.btn_derecha);
            this.Controls.Add(this.btn_izquierda);
            this.Controls.Add(this.btn_subir);
            this.Controls.Add(this.btn_bajar);
            this.Controls.Add(this.btn_boton);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button btn_boton;
        private Button btn_bajar;
        private Button btn_subir;
        private Button btn_izquierda;
        private Button btn_derecha;
        private Button btn_subir2;
        private Button btn_bajar2;
        private Button btn_izquierda2;
        private Button btn_derecha2;
        private System.Windows.Forms.Timer tmr_boton;
        private Label lbl_y;
        private TextBox txt_y;
        private Label lbl_thisheight;
        private TextBox txt_thisheight;
    }
}