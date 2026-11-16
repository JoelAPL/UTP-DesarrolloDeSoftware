namespace _20260916_Vector
{
    public partial class Form1 : Form
    {
        private TextBox[] vtxt_Num = new TextBox[5];
        private TextBox[] vtxt_Num2 = new TextBox[5];
        private TextBox[] vtxt_Num3;
        public Form1()
        {
            InitializeComponent();
            vtxt_Num2[0] = txt_Num0;
            vtxt_Num2[1] = txt_num1;
            vtxt_Num2[2] = txt_Num2;
            vtxt_Num2[3] = txt_num3;
            vtxt_Num2[4] = txt_Num4;

            vtxt_Num3 = new TextBox[] { txt_Num0, txt_num1, txt_Num2, txt_num3, txt_Num4 };
        }

        private void btn_Manual_Click(object sender, EventArgs e)
        {
            txt_Num0.Text = "0";
            txt_num1.Text = "1";
            txt_Num2.Text = "2";    
            txt_num3.Text = "3";
            txt_Num4.Text = "4";


        }

        private void btn_CargarVector_Click(object sender, EventArgs e)
        {
            vtxt_Num[0] = txt_Num0;
            vtxt_Num[1] = txt_num1;
            vtxt_Num[2] = txt_Num2;
            vtxt_Num[3] = txt_num3;
            vtxt_Num[4] = txt_Num4;
        }

        private void btn_llenar_Click(object sender, EventArgs e)
        {
            int i;
            for (i = 0; i < vtxt_Num.Length; i++)
                vtxt_Num[i].Text = (10+i).ToString();
        }

        private void btn_llenarW_Click(object sender, EventArgs e)
        {
            int i;
            i = 0;
            while (i < vtxt_Num.Length-1)
            
                vtxt_Num[++i].Text = (20 + i).ToString();
                //i++;
        }

        private void btn_foreach_Click(object sender, EventArgs e)
        {
            int i = 0;
            foreach (TextBox txt in vtxt_Num)
                txt.Text = (30 + ++i).ToString();
        }

        private void btn_for2_Click(object sender, EventArgs e)
        {
            for (int i=0; i < vtxt_Num2.Length; i++)
                vtxt_Num2[i].Text = (100+i).ToString();

        }

        private void btn_for3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < vtxt_Num3.Length; i++)
                vtxt_Num3[i].Text = (1000 + i).ToString();


        }
    }
}