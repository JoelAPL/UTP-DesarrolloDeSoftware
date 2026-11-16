namespace _20260826_Usuario_Adivina
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lbl_Mensaje_Click(object sender, EventArgs e)
        {

        }

        private void btn_Inicio_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            txt_Computadora.Text = rnd.Next(1,101).ToString();
        }

        private void btn_Validar_Click(object sender, EventArgs e)
        {
            txt_Mensaje.Text = "";
            if (txt_Usuario.Text.CompareTo(txt_Computadora.Text) > 0)
                txt_Mensaje.Text = "Muy alto";
            else if (txt_Usuario.Text.CompareTo(txt_Computadora.Text) < 0)
                txt_Mensaje.Text = "Muy bajo";
            else
                txt_Mensaje.Text = "Correcto";
        }
    }
}