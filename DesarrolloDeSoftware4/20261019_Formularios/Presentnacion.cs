using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _20261019_Formularios
{
    public partial class Presentnacion : Form
    {
        public Presentnacion()
        {
            InitializeComponent();
        }

        private void btn_doble_Click(object sender, EventArgs e)
        {
            int res, num;
            num = int.Parse(txt_numero.Text);
            res = num * 2;
            txt_Res.Text = res.ToString();
        }
    }
}
