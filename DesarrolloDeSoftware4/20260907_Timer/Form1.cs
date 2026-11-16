namespace _20260907_Timer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_incrementar_Click(object sender, EventArgs e)
        {
            txt_numero.Text = (int.Parse(txt_numero.Text) + 1).ToString();
        }

        private void tmr_incremento_Tick(object sender, EventArgs e)
        {
            txt_numero.Text = (int.Parse(txt_numero.Text) + 1).ToString();
        }

        private void btn_iniciar_Click(object sender, EventArgs e)
        {
            tmr_incremento.Start(); 
        }

        private void btn_parar_Click(object sender, EventArgs e)
        {
            tmr_incremento.Stop();
        }
    }
}