namespace _20261007_CrearImagen
{
    public partial class Form1 : Form
    {

        PictureBox pct_tigre;
        Tigre tigre = new Tigre();
        int dirx=0, diry=0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_crear_Click(object sender, EventArgs e)
        {
            pct_tigre = new PictureBox();
            pct_tigre.Size = new Size(80, 80);
            pct_tigre.Location = new Point(200,200);
            pct_tigre.Image = Image.FromFile("imagen\\tigre.jpg");
            pct_tigre.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(pct_tigre);
            tmr_tigre.Enabled = true;
        }

        private void btn_crear2_Click(object sender, EventArgs e)
        {
            this.Controls.Add(tigre.imagen());
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch(keyData)
            {
                case Keys.Up:
                    diry--;
                    tigre.arriba();
                    break;
                case Keys.Down:
                    diry++;
                    tigre.abajo();
                    break;
                        
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void tmr_tigre_Tick(object sender, EventArgs e)
        {
            int x, y;
            x = pct_tigre.Location.X;
            y = pct_tigre.Location.Y;
            pct_tigre.Location = new Point(x + dirx, y + diry);

            tigre.actualizar();
        }
    }
}