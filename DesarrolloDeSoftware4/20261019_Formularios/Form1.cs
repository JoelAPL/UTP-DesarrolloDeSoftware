namespace _20261019_Formularios
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_presentacion_Click(object sender, EventArgs e)
        {
            Presentnacion presentacion = new Presentnacion();
            presentacion.Show();


        }

        private void btn_factura_Click(object sender, EventArgs e)
        {
            Facturacion facturacion = new Facturacion();
            facturacion.Show();
        }
    }
}