using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1GS221_Alvarez_1396_Proy3
{
    // Programa principal: los formularios se abren dentro de esta ventana (MDI)
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            abrir(new Presentacion());
        }

        // Cierra el formulario que este abierto y muestra el nuevo dentro del principal
        private void abrir(Form formulario)
        {
            foreach (Form hijo in this.MdiChildren)
                hijo.Close();
            formulario.MdiParent = this;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            formulario.Show();
        }

        private void mnu_presentacion_Click(object sender, EventArgs e)
        {
            abrir(new Presentacion());
        }

        private void mnu_salir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnu_mant_estudiante_Click(object sender, EventArgs e)
        {
            abrir(new MantEstudiante());
        }

        private void mnu_mant_profesor_Click(object sender, EventArgs e)
        {
            abrir(new MantProfesor());
        }

        private void mnu_rep_estudiante_Click(object sender, EventArgs e)
        {
            abrir(new ReporteEstudiante());
        }

        private void mnu_rep_profesor_Click(object sender, EventArgs e)
        {
            abrir(new ReporteProfesor());
        }
    }
}
