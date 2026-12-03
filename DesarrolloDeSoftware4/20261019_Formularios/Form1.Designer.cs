namespace _20261019_Formularios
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
            this.btn_presentacion = new System.Windows.Forms.Button();
            this.btn_factura = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbl_titulo.Location = new System.Drawing.Point(320, 43);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Size = new System.Drawing.Size(157, 37);
            this.lbl_titulo.TabIndex = 0;
            this.lbl_titulo.Text = "Formularios";
            // 
            // btn_presentacion
            // 
            this.btn_presentacion.Location = new System.Drawing.Point(326, 158);
            this.btn_presentacion.Name = "btn_presentacion";
            this.btn_presentacion.Size = new System.Drawing.Size(75, 23);
            this.btn_presentacion.TabIndex = 1;
            this.btn_presentacion.Text = "Presentacioin";
            this.btn_presentacion.UseVisualStyleBackColor = true;
            this.btn_presentacion.Click += new System.EventHandler(this.btn_presentacion_Click);
            // 
            // btn_factura
            // 
            this.btn_factura.Location = new System.Drawing.Point(328, 204);
            this.btn_factura.Name = "btn_factura";
            this.btn_factura.Size = new System.Drawing.Size(75, 23);
            this.btn_factura.TabIndex = 2;
            this.btn_factura.Text = "Facturacion";
            this.btn_factura.UseVisualStyleBackColor = true;
            this.btn_factura.Click += new System.EventHandler(this.btn_factura_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_factura);
            this.Controls.Add(this.btn_presentacion);
            this.Controls.Add(this.lbl_titulo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lbl_titulo;
        private Button btn_presentacion;
        private Button btn_factura;
    }
}