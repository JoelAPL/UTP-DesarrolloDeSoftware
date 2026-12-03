using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1GS221_Alvarez_1396_Proy3
{
    // Tabla carrera: cada facultad tiene sus carreras
    internal class Carrera
    {
        private string _codigo = "", _nombre = "";
        private BD bd = new BD();

        public string CODIGO
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        public string NOMBRE
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        // Llena el ComboBox en orden alfabetico con --Seleccionar-- de primero.
        // Se muestra el nombre y se guarda el codigo.
        public void cargar(ComboBox cmb, string sede, string facultad)
        {
            DataTable tabla = bd.ExecuteDataTable("sp_carrera_listar", new string[] { "@sede", "@facultad" }, new object[] { sede, facultad });
            DataRow fila = tabla.NewRow();
            fila["cod_carrera"] = "";
            fila["nom_carrera"] = "--Seleccionar--";
            tabla.Rows.InsertAt(fila, 0);
            cmb.DisplayMember = "nom_carrera";
            cmb.ValueMember = "cod_carrera";
            cmb.DataSource = tabla;
        }
    }
}
