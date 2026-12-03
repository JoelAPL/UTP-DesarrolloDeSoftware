using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1GS221_Alvarez_1396_Proy3
{
    // Tabla profesor: intermediario entre el formulario y la base de datos
    internal class Profesor
    {
        private string _codigo = "", _cedula = "", _nombre = "", _apellido = "", _direccion = "", _celular = "", _correo = "", _cod_sede = "", _cod_facultad = "", _cod_carrera = "", _estatus = "";
        private decimal _salario_base = 0;
        private BD bd = new BD();

        public string CODIGO
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        public string CEDULA
        {
            get { return _cedula; }
            set { _cedula = value; }
        }

        public string NOMBRE
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        public string APELLIDO
        {
            get { return _apellido; }
            set { _apellido = value; }
        }

        public string DIRECCION
        {
            get { return _direccion; }
            set { _direccion = value; }
        }

        public string CELULAR
        {
            get { return _celular; }
            set { _celular = value; }
        }

        public string CORREO
        {
            get { return _correo; }
            set { _correo = value; }
        }

        public string SEDE
        {
            get { return _cod_sede; }
            set { _cod_sede = value; }
        }

        public string FACULTAD
        {
            get { return _cod_facultad; }
            set { _cod_facultad = value; }
        }

        public string CARRERA
        {
            get { return _cod_carrera; }
            set { _cod_carrera = value; }
        }

        public decimal SALARIO
        {
            get { return _salario_base; }
            set { _salario_base = value; }
        }

        public string ESTATUS
        {
            get { return _estatus; }
            set { _estatus = value; }
        }

        // nombres de los parametros de agregar y modificar (mismo orden que valores())
        private string[] parametros()
        {
            return new string[] { "@codigo", "@cedula", "@nombre", "@apellido", "@direccion", "@celular", "@correo", "@cod_sede", "@cod_facultad", "@cod_carrera", "@salario_base", "@estatus" };
        }

        private object[] valores()
        {
            return new object[] { _codigo, _cedula, _nombre, _apellido, _direccion, _celular, _correo, _cod_sede, _cod_facultad, _cod_carrera, _salario_base, _estatus };
        }

        // Devuelve true si existe
        public bool buscar(string codigo)
        {
            bool existe;
            bd.ExecuteReader("sp_profesor_buscar", new string[] { "@codigo" }, new object[] { codigo });
            existe = bd.Read();
            _codigo = codigo;
            if (existe)
            {
                _cedula = bd.leerCampo("cedula");
                _nombre = bd.leerCampo("nombre");
                _apellido = bd.leerCampo("apellido");
                _direccion = bd.leerCampo("direccion");
                _celular = bd.leerCampo("celular");
                _correo = bd.leerCampo("correo");
                _cod_sede = bd.leerCampo("cod_sede");
                _cod_facultad = bd.leerCampo("cod_facultad");
                _cod_carrera = bd.leerCampo("cod_carrera");
                _salario_base = decimal.Parse(bd.leerCampo("salario_base"));
                _estatus = bd.leerCampo("estatus");
            }
            else
            {
                _cedula = "";
                _nombre = "";
                _apellido = "";
                _direccion = "";
                _celular = "";
                _correo = "";
                _cod_sede = "";
                _cod_facultad = "";
                _cod_carrera = "";
                _salario_base = 0;
                _estatus = "";
            }
            bd.cerrar();
            return existe;
        }

        public bool agregar()
        {
            return bd.ExecuteNonQuery("sp_profesor_agregar", parametros(), valores()) > 0;
        }

        public bool modificar()
        {
            return bd.ExecuteNonQuery("sp_profesor_modificar", parametros(), valores()) > 0;
        }

        public bool eliminar()
        {
            return bd.ExecuteNonQuery("sp_profesor_eliminar", new string[] { "@codigo" }, new object[] { _codigo }) > 0;
        }

        public DataTable listar()
        {
            return bd.ExecuteDataTable("sp_profesor_listar", new string[] { }, new object[] { });
        }

        // orden: el procedimiento usa CASE porque no se puede ORDER BY @orden
        public DataTable reporte(string orden)
        {
            return bd.ExecuteDataTable("sp_profesor_reporte", new string[] { "@orden" }, new object[] { orden });
        }
    }
}
