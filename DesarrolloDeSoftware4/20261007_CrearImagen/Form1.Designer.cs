namespace _20261007_CrearImagen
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
            this.lbl_titulo = new System.Windows.Forms.Label();
            this.btn_crear = new System.Windows.Forms.Button();
            this.btn_crear2 = new System.Windows.Forms.Button();
            this.tmr_tigre = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbl_titulo.Location = new System.Drawing.Point(327, 24);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Size = new System.Drawing.Size(176, 37);
            this.lbl_titulo.TabIndex = 0;
            this.lbl_titulo.Text = "Crear Imagen";
            // 
            // btn_crear
            // 
            this.btn_crear.Location = new System.Drawing.Point(126, 82);
            this.btn_crear.Name = "btn_crear";
            this.btn_crear.Size = new System.Drawing.Size(75, 23);
            this.btn_crear.TabIndex = 1;
            this.btn_crear.Text = "Crear";
            this.btn_crear.UseVisualStyleBackColor = true;
            this.btn_crear.Click += new System.EventHandler(this.btn_crear_Click);
            // 
            // btn_crear2
            // 
            this.btn_crear2.Location = new System.Drawing.Point(128, 124);
            this.btn_crear2.Name = "btn_crear2";
            this.btn_crear2.Size = new System.Drawing.Size(75, 23);
            this.btn_crear2.TabIndex = 2;
            this.btn_crear2.Text = "Crear2";
            this.btn_crear2.UseVisualStyleBackColor = true;
            this.btn_crear2.Click += new System.EventHandler(this.btn_crear2_Click);
            // 
            // tmr_tigre
            // 
            this.tmr_tigre.Tick += new System.EventHandler(this.tmr_tigre_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_crear2);
            this.Controls.Add(this.btn_crear);
            this.Controls.Add(this.lbl_titulo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lbl_titulo;
        private Button btn_crear;
        private Button btn_crear2;
        private System.Windows.Forms.Timer tmr_tigre;
    }
}