using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace _1GS221_Alvarez_1396_Proy3
{
    public partial class ReporteProfesor : Form
    {
        private Profesor profesor = new Profesor();

        public ReporteProfesor()
        {
            InitializeComponent();
            // el diseno del reporte esta incluido dentro del programa
            rpv_reporte.LocalReport.LoadReportDefinition(typeof(ReporteProfesor).Assembly.GetManifestResourceStream("_1GS221_Alvarez_1396_Proy3.Reportes.Profesores.rdlc"));
            mostrar("codigo", "Código");
        }

        // El cuerpo del reporte se carga con un DataTable y el orden se pasa como parametro
        private void mostrar(string orden, string texto)
        {
            DataTable tabla = profesor.reporte(orden);
            rpv_reporte.LocalReport.DataSources.Clear();
            rpv_reporte.LocalReport.DataSources.Add(new ReportDataSource("DatosProfesor", tabla));
            rpv_reporte.LocalReport.SetParameters(new ReportParameter("orden", texto));
            rpv_reporte.SetDisplayMode(DisplayMode.PrintLayout);
            rpv_reporte.RefreshReport();
        }

        private void btn_codigo_Click(object sender, EventArgs e)
        {
            mostrar("codigo", "Código");
        }

        private void btn_cedula_Click(object sender, EventArgs e)
        {
            mostrar("cedula", "Cédula");
        }

        private void btn_apellido_Click(object sender, EventArgs e)
        {
            mostrar("apellido", "Apellido");
        }

        private void btn_salario_Click(object sender, EventArgs e)
        {
            mostrar("salario", "Salario (de mayor a menor)");
        }
    }
}
