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
            btn_Validar.Enabled = true;
            btn_Inicio.Enabled = false;
            txt_Usuario.Text = "";
            txt_Mensaje.Text = "";
            txt_Intentos.Text = "0";
        }

        private void btn_Validar_Click(object sender, EventArgs e)
        {
            txt_Mensaje.Text = "";
            txt_Compare.Text = (txt_Usuario.Text.CompareTo(txt_Computadora.Text)).ToString();
            /*
            if (txt_Usuario.Text.CompareTo(txt_Computadora.Text) > 0)
                txt_Mensaje.Text = "Muy alto";
            else if (txt_Usuario.Text.CompareTo(txt_Computadora.Text) < 0)
                txt_Mensaje.Text = "Muy bajo";
            else
                txt_Mensaje.Text = "Correcto";
            */
            if (int.Parse(txt_Usuario.Text) > int.Parse(txt_Computadora.Text))
                txt_Mensaje.Text = "Muy Alto";
            else if (int.Parse(txt_Usuario.Text) < int.Parse(txt_Computadora.Text))
                txt_Mensaje.Text = "Muy Bajo";
            else
            { 
                txt_Mensaje.Text = "Correcto";
                btn_Validar.Enabled = false;
                btn_Inicio.Enabled = true;
                 }

            txt_Intentos.Text = (int.Parse(txt_Intentos.Text) + 1).ToString();
        }
    }
}