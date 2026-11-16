namespace _20260921_Crear_Botones
{
    public partial class Form1 : Form
    {
        Button btn_boton;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Crear_Click(object sender, EventArgs e)
        {
            btn_boton = new Button();
            btn_boton.Size = new Size(100, 20);
            btn_boton.Location = new Point(160, 180);
            btn_boton.Text = "Creado";
            btn_boton.Click += btn_boton_Click;
            this.Controls.Add(btn_boton);

        }

        private void btn_boton_Click(object sender, EventArgs e)
        {
            txt_Mensaje.Text = "Funciono!!!";
        }
    }
}