using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace _1GS221_Alvarez_1396_Proy3
{
    // Enlace con la base de datos. Los metodos de procedimientos almacenados son genericos:
    // reciben el nombre del procedimiento, los nombres de los parametros y sus valores.
    internal class BD
    {
        private string conexion = "";
        private SqlConnection conn;
        private SqlCommand cmd;
        private SqlDataReader reader;

        public BD()
        {
            try
            {
                conexion = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=UTP_Proy3;Integrated Security=True;TrustServerCertificate=True;";
                conn = new SqlConnection(conexion);
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
        }

        public void abrir()
        {
            try
            {
                conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
        }

        // Prepara el comando del procedimiento almacenado con todos sus parametros
        private void prepararProcedimiento(string procedimiento, string[] vparametro, object[] vvalor)
        {
            cmd = new SqlCommand(procedimiento, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            for (int i = 0; i < vparametro.Length; i++)
                cmd.Parameters.AddWithValue(vparametro[i], vvalor[i]);
        }

        // Para buscar: despues se usa Read() y leerCampo()
        public void ExecuteReader(string procedimiento, string[] vparametro, object[] vvalor)
        {
            try
            {
                abrir();
                prepararProcedimiento(procedimiento, vparametro, vvalor);
                reader = cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
        }

        // Para agregar, modificar y eliminar. Devuelve la cantidad de registros afectados
        public int ExecuteNonQuery(string procedimiento, string[] vparametro, object[] vvalor)
        {
            int registros = 0;
            try
            {
                abrir();
                prepararProcedimiento(procedimiento, vparametro, vvalor);
                registros = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
            cerrar();
            return registros;
        }

        // Para listar, llenar ComboBox y reportes: devuelve el resultado en un DataTable
        public DataTable ExecuteDataTable(string procedimiento, string[] vparametro, object[] vvalor)
        {
            DataTable tabla = new DataTable();
            try
            {
                abrir();
                prepararProcedimiento(procedimiento, vparametro, vvalor);
                SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                adaptador.Fill(tabla);
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
            cerrar();
            return tabla;
        }

        public bool Read()
        {
            bool valor = false;
            try
            {
                valor = reader.Read();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
            return valor;
        }

        public string leerCampo(string campo)
        {
            string valor = "";
            try
            {
                valor = reader[campo].ToString().Trim();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
            return valor;
        }

        public void cerrar()
        {
            try
            {
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error BD " + ex.Message);
            }
        }
    }
}
