namespace _20260930_Imagen
{
    public partial class Form1 : Form
    {
        int dirx=0, diry=0;
        Random rnd =new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void tmr_tigre_Tick(object sender, EventArgs e)
        {
            int x, y;
            x = pct_tigre.Location.X;
            y = pct_tigre.Location.Y;

            if (x <= 0)
                dirx = -dirx;
            if (y <= 0)
                diry = -diry;



            pct_tigre.Location = new Point(x+dirx, y+diry);

            if (pct_tigre.Bounds.IntersectsWith(pct_lechuga.Bounds))
                pct_lechuga.Location = new Point(rnd.Next(0, this.Width), rnd.Next(0,this.Height));
                //pct_lechuga.Visible = false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch(keyData)
            {
                case Keys.Up:
                    diry--;
                    break;
                case Keys.Down:
                    diry++;
                    break;
                case Keys.Left:
                    dirx--;
                    break;
                case Keys.Right:
                    dirx++;
                    break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}