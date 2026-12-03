using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1GS221_Alvarez_1396_Proy3
{
    // Tabla sede
    internal class Sede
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
        public void cargar(ComboBox cmb)
        {
            DataTable tabla = bd.ExecuteDataTable("sp_sede_listar", new string[] { }, new object[] { });
            DataRow fila = tabla.NewRow();
            fila["codigo"] = "";
            fila["nom_sede"] = "--Seleccionar--";
            tabla.Rows.InsertAt(fila, 0);
            cmb.DisplayMember = "nom_sede";
            cmb.ValueMember = "codigo";
            cmb.DataSource = tabla;
        }
    }
}
