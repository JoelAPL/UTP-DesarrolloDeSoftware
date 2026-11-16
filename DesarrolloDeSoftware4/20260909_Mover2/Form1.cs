namespace _20260909_Mover1
{
    public partial class Form1 : Form
    {
        private int dirx=0, diry=0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_bajar_Click(object sender, EventArgs e)
        {
            diry++;  
        }

        private void btn_subir_Click(object sender, EventArgs e)
        {
            diry--;
        }

        private void btn_izquierda_Click(object sender, EventArgs e)
        {
            int x, y;
            x = btn_boton.Location.X;
            y = btn_boton.Location.Y;
            btn_boton.Location = new Point(x-1, y);
        }

        private void btn_derecha_Click(object sender, EventArgs e)
        {
            int x, y;
            x = btn_boton.Location.X;
            y = btn_boton.Location.Y;
            btn_boton.Location = new Point(x + 1, y);
        }

        private void btn_subir2_Click(object sender, EventArgs e)
        {
            btn_boton.Top = btn_boton.Top - 1;
        }

        private void btn_bajar2_Click(object sender, EventArgs e)
        {
            btn_boton.Top = btn_boton.Top + 1;
        }

        private void btn_izquierda2_Click(object sender, EventArgs e)
        {
            btn_boton.Left = btn_boton.Left - 1;
        }

        private void tmr_boton_Tick(object sender, EventArgs e)
        {
            int x, y;
            x = btn_boton.Location.X;
            y = btn_boton.Location.Y;
            btn_boton.Location = new Point(x + dirx, y + diry);

        }

        private void btn_derecha2_Click(object sender, EventArgs e)
        {
            btn_boton.Left = btn_boton.Left + 1;
        }
    }
}