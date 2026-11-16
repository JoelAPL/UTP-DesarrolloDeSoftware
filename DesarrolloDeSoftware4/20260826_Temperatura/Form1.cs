namespace _209260824_Temperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_CF_Click(object sender, EventArgs e)
        {
            double c, f;
            c = double.Parse(txt_C.Text);
            f = c * 9 / 5 + 32;
            txt_F.Text = f.ToString();
        }

        private void btn_FC_Click(object sender, EventArgs e)
        {
            double c, f;
            f = double.Parse(txt_F.Text);
            c = (f - 32) * 5 / 9;
            txt_C.Text = c.ToString();
        }

        private void btn_Calcular_Click(object sender, EventArgs e)
        {
            if (rb_CF.Checked)
                calcular_cf();
            else if (rb_fc.Checked)
                calcular_fc();

        }

        private void calcular_cf()
        {
            double c, f;
            c = double.Parse(txt_C.Text);
            f = c * 9 / 5 + 32;
            txt_F.Text = f.ToString();
        }

        private void calcular_fc()
        {
            double c, f;
            f = double.Parse(txt_F.Text);
            c = (f - 32) * 5 / 9;
            txt_C.Text = c.ToString();
        }

        private void txt_C_TextChanged(object sender, EventArgs e)
        {
            calcular_cf();
        }

        private void hsb_valor_Scroll(object sender, ScrollEventArgs e)
        {
            if (rb_CF.Checked)
                txt_C.Text = hsb_valor.Value.ToString();
            else
                txt_F.Text = hsb_valor.Value.ToString();
        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            if (rb_CF.Checked)
                txt_C.Text = (100-vsb_valor.Value).ToString();
            else
                txt_F.Text = (100-vsb_valor.Value).ToString();
        }
    }
}