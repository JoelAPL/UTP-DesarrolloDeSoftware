using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1GS221_Alvarez_1396_Proy3
{
    // Tabla estudiante: intermediario entre el formulario y la base de datos
    internal class Estudiante
    {
        private string _cedula = "", _nombre = "", _apellido = "", _direccion = "", _celular = "", _correo = "", _cod_sede = "", _cod_facultad = "", _cod_carrera = "", _sexo = "", _estatus = "";
        private decimal _indice_academico = 0;
        private BD bd = new BD();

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

        public decimal INDICE
        {
            get { return _indice_academico; }
            set { _indice_academico = value; }
        }

        public string SEXO
        {
            get { return _sexo; }
            set { _sexo = value; }
        }

        public string ESTATUS
        {
            get { return _estatus; }
            set { _estatus = value; }
        }

        // nombres de los parametros de agregar y modificar (mismo orden que valores())
        private string[] parametros()
        {
            return new string[] { "@cedula", "@nombre", "@apellido", "@direccion", "@celular", "@correo", "@cod_sede", "@cod_facultad", "@cod_carrera", "@indice_academico", "@sexo", "@estatus" };
        }

        private object[] valores()
        {
            return new object[] { _cedula, _nombre, _apellido, _direccion, _celular, _correo, _cod_sede, _cod_facultad, _cod_carrera, _indice_academico, _sexo, _estatus };
        }

        // Devuelve true si existe
        public bool buscar(string cedula)
        {
            bool existe;
            bd.ExecuteReader("sp_estudiante_buscar", new string[] { "@cedula" }, new object[] { cedula });
            existe = bd.Read();
            _cedula = cedula;
            if (existe)
            {
                _nombre = bd.leerCampo("nombre");
                _apellido = bd.leerCampo("apellido");
                _direccion = bd.leerCampo("direccion");
                _celular = bd.leerCampo("celular");
                _correo = bd.leerCampo("correo");
                _cod_sede = bd.leerCampo("cod_sede");
                _cod_facultad = bd.leerCampo("cod_facultad");
                _cod_carrera = bd.leerCampo("cod_carrera");
                _indice_academico = decimal.Parse(bd.leerCampo("indice_academico"));
                _sexo = bd.leerCampo("sexo");
                _estatus = bd.leerCampo("estatus");
            }
            else
            {
                _nombre = "";
                _apellido = "";
                _direccion = "";
                _celular = "";
                _correo = "";
                _cod_sede = "";
                _cod_facultad = "";
                _cod_carrera = "";
                _indice_academico = 0;
                _sexo = "";
                _estatus = "";
            }
            bd.cerrar();
            return existe;
        }

        public bool agregar()
        {
            return bd.ExecuteNonQuery("sp_estudiante_agregar", parametros(), valores()) > 0;
        }

        public bool modificar()
        {
            return bd.ExecuteNonQuery("sp_estudiante_modificar", parametros(), valores()) > 0;
        }

        public bool eliminar()
        {
            return bd.ExecuteNonQuery("sp_estudiante_eliminar", new string[] { "@cedula" }, new object[] { _cedula }) > 0;
        }

        public DataTable listar()
        {
            return bd.ExecuteDataTable("sp_estudiante_listar", new string[] { }, new object[] { });
        }

        // orden: el procedimiento usa CASE porque no se puede ORDER BY @orden
        public DataTable reporte(string orden)
        {
            return bd.ExecuteDataTable("sp_estudiante_reporte", new string[] { "@orden" }, new object[] { orden });
        }
    }
}
