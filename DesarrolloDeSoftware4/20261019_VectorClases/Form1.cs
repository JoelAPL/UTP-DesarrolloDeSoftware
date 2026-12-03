namespace _20261019_VectorClases
{
    public partial class Form1 : Form
    {
        Tigre tigre = new Tigre();
        Lechuga lechuga = new Lechuga();
        public Form1()
        {
            InitializeComponent();
            this.Controls.Add(tigre.Imagen());
            this.Controls.Add(lechuga.Imagen());
        }

        private void tmr_tigre_Tick(object sender, EventArgs e)
        {
            tigre.mover(this);
            lechuga.mover(this);
            if (tigre.comer(lechuga.Imagen()))
                lechuga.desaparecer();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch(keyData)
            {
                case Keys.Up:
                    tigre.arriba();
                    break;
                case Keys.Down:
                    tigre.abajo();
                    break;
                case Keys.Left:
                    tigre.izquierda();
                    break;
                case Keys.Right:
                    tigre.derecha();
                    break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}