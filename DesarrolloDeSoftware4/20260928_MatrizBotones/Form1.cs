namespace _20260928_MatrizBotones
{
    public partial class Form1 : Form
    {
        Button btn_boton, btn_tmp;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Crear_Click(object sender, EventArgs e)
        {
            
            for (int i=0;i<9;i++)
            {
                btn_boton = new Button();
                btn_boton.Text = i.ToString();
                btn_boton.Tag = "Tag " + (i + 10);
                btn_boton.Size = new Size(40, 30);
                btn_boton.Location = new Point(100 + 45 * (i % 3), 100 + 35 * (i / 3));
                btn_boton.Click += btn_boton_Click;
                this.Controls.Add(btn_boton);
            }
        }

        private void btn_boton_Click(object sender, EventArgs e)
        {
            btn_tmp = (Button)sender;
            txt_boton.Text = btn_tmp.Text;
            txt_tag.Text = btn_tmp.Tag.ToString();
        }
    }
}