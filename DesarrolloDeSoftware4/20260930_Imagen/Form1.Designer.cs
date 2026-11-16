namespace _20260930_Imagen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lbl_imagen = new System.Windows.Forms.Label();
            this.pct_tigre = new System.Windows.Forms.PictureBox();
            this.tmr_tigre = new System.Windows.Forms.Timer(this.components);
            this.pct_lechuga = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pct_tigre)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_lechuga)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_imagen
            // 
            this.lbl_imagen.AutoSize = true;
            this.lbl_imagen.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbl_imagen.Location = new System.Drawing.Point(320, 20);
            this.lbl_imagen.Name = "lbl_imagen";
            this.lbl_imagen.Size = new System.Drawing.Size(106, 37);
            this.lbl_imagen.TabIndex = 0;
            this.lbl_imagen.Text = "Imagen";
            // 
            // pct_tigre
            // 
            this.pct_tigre.Image = ((System.Drawing.Image)(resources.GetObject("pct_tigre.Image")));
            this.pct_tigre.Location = new System.Drawing.Point(236, 106);
            this.pct_tigre.Name = "pct_tigre";
            this.pct_tigre.Size = new System.Drawing.Size(66, 62);
            this.pct_tigre.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_tigre.TabIndex = 1;
            this.pct_tigre.TabStop = false;
            // 
            // tmr_tigre
            // 
            this.tmr_tigre.Enabled = true;
            this.tmr_tigre.Tick += new System.EventHandler(this.tmr_tigre_Tick);
            // 
            // pct_lechuga
            // 
            this.pct_lechuga.Image = ((System.Drawing.Image)(resources.GetObject("pct_lechuga.Image")));
            this.pct_lechuga.Location = new System.Drawing.Point(531, 231);
            this.pct_lechuga.Name = "pct_lechuga";
            this.pct_lechuga.Size = new System.Drawing.Size(74, 67);
            this.pct_lechuga.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_lechuga.TabIndex = 2;
            this.pct_lechuga.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pct_lechuga);
            this.Controls.Add(this.pct_tigre);
            this.Controls.Add(this.lbl_imagen);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pct_tigre)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_lechuga)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lbl_imagen;
        private PictureBox pct_tigre;
        private System.Windows.Forms.Timer tmr_tigre;
        private PictureBox pct_lechuga;
    }
}