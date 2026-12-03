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
    public partial class MantProfesor : Form
    {
        private Profesor profesor = new Profesor();
        private Sede sede = new Sede();
        private Facultad facultad = new Facultad();
        private Carrera carrera = new Carrera();
        private TextBox[] vtxt_campo;

        public MantProfesor()
        {
            InitializeComponent();
            vtxt_campo = new TextBox[] { txt_cedula, txt_nombre, txt_apellido, txt_direccion, txt_celular, txt_correo, txt_salario };
            sede.cargar(cmb_sede);
            limpiar();
        }

        // Codigo guardado en el ComboBox (sede, facultad o carrera)
        private string codigo(ComboBox cmb)
        {
            if (cmb.SelectedValue is string)
                return cmb.SelectedValue.ToString();
            return "";
        }

        // Cuando cambia la sede se actualizan las facultades, y las carreras quedan en --Seleccionar--
        private void cmb_sede_SelectedIndexChanged(object sender, EventArgs e)
        {
            facultad.cargar(cmb_facultad, codigo(cmb_sede));
        }

        private void cmb_facultad_SelectedIndexChanged(object sender, EventArgs e)
        {
            carrera.cargar(cmb_carrera, codigo(cmb_sede), codigo(cmb_facultad));
        }

        private void botones(bool buscar, bool agregar, bool modificar, bool eliminar)
        {
            btn_buscar.Enabled = buscar;
            btn_agregar.Enabled = agregar;
            btn_modificar.Enabled = modificar;
            btn_eliminar.Enabled = eliminar;
        }

        private void habilitar_campos(bool activo)
        {
            foreach (TextBox txt in vtxt_campo)
                txt.Enabled = activo;
            cmb_sede.Enabled = activo;
            cmb_facultad.Enabled = activo;
            cmb_carrera.Enabled = activo;
            cmb_estatus.Enabled = activo;
        }

        private void limpiar()
        {
            txt_codigo.Text = "";
            foreach (TextBox txt in vtxt_campo)
                txt.Text = "";
            cmb_sede.SelectedIndex = 0;
            cmb_estatus.SelectedIndex = 0;
            txt_codigo.Enabled = true;
            habilitar_campos(false);
            botones(true, false, false, false);
            txt_codigo.Focus();
        }

        private void btn_limpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void btn_buscar_Click(object sender, EventArgs e)
        {
            if (txt_codigo.Text.Trim() == "")
            {
                MessageBox.Show("Escriba el código del profesor", "Buscar");
                return;
            }
            txt_codigo.Text = txt_codigo.Text.Trim();
            txt_codigo.Enabled = false;
            habilitar_campos(true);
            if (profesor.buscar(txt_codigo.Text))
            {
                pasar_profesor_a_campos();
                botones(false, false, true, true);
            }
            else
            {
                // no existe: el usuario desea agregarlo
                foreach (TextBox txt in vtxt_campo)
                    txt.Text = "";
                cmb_sede.SelectedIndex = 0;
                    cmb_estatus.SelectedIndex = 0;
                botones(false, true, false, false);
            }
            txt_cedula.Focus();
        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            if (!validar())
                return;
            pasar_campos_a_profesor();
            if (profesor.agregar())
            {
                MessageBox.Show("El profesor se grabó correctamente", "Agregar");
                limpiar();
            }
        }

        private void btn_modificar_Click(object sender, EventArgs e)
        {
            if (!validar())
                return;
            pasar_campos_a_profesor();
            if (profesor.modificar())
            {
                MessageBox.Show("El profesor se modificó correctamente", "Modificar");
                limpiar();
            }
        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            pasar_campos_a_profesor();
            if (profesor.eliminar())
            {
                MessageBox.Show("El profesor se eliminó correctamente", "Eliminar");
                limpiar();
            }
        }

        private void btn_listar_Click(object sender, EventArgs e)
        {
            dgv_lista.DataSource = profesor.listar();
        }

        private bool validar()
        {
            decimal salario;
            string mensaje = "";
            if (txt_cedula.Text.Trim() == "" || txt_nombre.Text.Trim() == "" || txt_apellido.Text.Trim() == "")
                mensaje = "Escriba la cédula, el nombre y el apellido";
            else if (codigo(cmb_sede) == "" || codigo(cmb_facultad) == "" || codigo(cmb_carrera) == "")
                mensaje = "Seleccione la sede, la facultad y la carrera";
            else if (!decimal.TryParse(txt_salario.Text, out salario) || salario <= 0)
                mensaje = "El salario base debe ser un número mayor que 0";
            else if (cmb_estatus.SelectedIndex == 0)
                mensaje = "Seleccione el estatus";
            if (mensaje == "")
                return true;
            MessageBox.Show(mensaje, "Datos incompletos");
            return false;
        }

        private void pasar_campos_a_profesor()
        {
            profesor.CODIGO = txt_codigo.Text;
            profesor.CEDULA = txt_cedula.Text.Trim();
            profesor.NOMBRE = txt_nombre.Text.Trim();
            profesor.APELLIDO = txt_apellido.Text.Trim();
            profesor.DIRECCION = txt_direccion.Text.Trim();
            profesor.CELULAR = txt_celular.Text.Trim();
            profesor.CORREO = txt_correo.Text.Trim();
            profesor.SEDE = codigo(cmb_sede);
            profesor.FACULTAD = codigo(cmb_facultad);
            profesor.CARRERA = codigo(cmb_carrera);
            profesor.SALARIO = txt_salario.Text == "" ? 0 : decimal.Parse(txt_salario.Text);
            // del texto "A - Activo" se guarda solo la letra
            profesor.ESTATUS = cmb_estatus.Text.Substring(0, 1);
        }

        private void pasar_profesor_a_campos()
        {
            txt_cedula.Text = profesor.CEDULA;
            txt_nombre.Text = profesor.NOMBRE;
            txt_apellido.Text = profesor.APELLIDO;
            txt_direccion.Text = profesor.DIRECCION;
            txt_celular.Text = profesor.CELULAR;
            txt_correo.Text = profesor.CORREO;
            txt_salario.Text = profesor.SALARIO.ToString("0.00");
            // al poner la sede se cargan sus facultades, y al poner la facultad sus carreras
            cmb_sede.SelectedValue = profesor.SEDE;
            cmb_facultad.SelectedValue = profesor.FACULTAD;
            cmb_carrera.SelectedValue = profesor.CARRERA;
            cmb_estatus.SelectedIndex = cmb_estatus.FindString(profesor.ESTATUS);
        }
    }
}
