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
    public partial class MantEstudiante : Form
    {
        private Estudiante estudiante = new Estudiante();
        private Sede sede = new Sede();
        private Facultad facultad = new Facultad();
        private Carrera carrera = new Carrera();
        private TextBox[] vtxt_campo;

        public MantEstudiante()
        {
            InitializeComponent();
            vtxt_campo = new TextBox[] { txt_nombre, txt_apellido, txt_direccion, txt_celular, txt_correo, txt_indice };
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
            cmb_sexo.Enabled = activo;
            cmb_estatus.Enabled = activo;
        }

        private void limpiar()
        {
            txt_cedula.Text = "";
            foreach (TextBox txt in vtxt_campo)
                txt.Text = "";
            cmb_sede.SelectedIndex = 0;
            cmb_sexo.SelectedIndex = 0;
            cmb_estatus.SelectedIndex = 0;
            txt_cedula.Enabled = true;
            habilitar_campos(false);
            botones(true, false, false, false);
            txt_cedula.Focus();
        }

        private void btn_limpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void btn_buscar_Click(object sender, EventArgs e)
        {
            if (txt_cedula.Text.Trim() == "")
            {
                MessageBox.Show("Escriba la cédula del estudiante", "Buscar");
                return;
            }
            txt_cedula.Text = txt_cedula.Text.Trim();
            txt_cedula.Enabled = false;
            habilitar_campos(true);
            if (estudiante.buscar(txt_cedula.Text))
            {
                pasar_estudiante_a_campos();
                botones(false, false, true, true);
            }
            else
            {
                // no existe: el usuario desea agregarlo
                foreach (TextBox txt in vtxt_campo)
                    txt.Text = "";
                cmb_sede.SelectedIndex = 0;
                cmb_sexo.SelectedIndex = 0;
                cmb_estatus.SelectedIndex = 0;
                botones(false, true, false, false);
            }
            txt_nombre.Focus();
        }

        private void btn_agregar_Click(object sender, EventArgs e)
        {
            if (!validar())
                return;
            pasar_campos_a_estudiante();
            if (estudiante.agregar())
            {
                MessageBox.Show("El estudiante se grabó correctamente", "Agregar");
                limpiar();
            }
        }

        private void btn_modificar_Click(object sender, EventArgs e)
        {
            if (!validar())
                return;
            pasar_campos_a_estudiante();
            if (estudiante.modificar())
            {
                MessageBox.Show("El estudiante se modificó correctamente", "Modificar");
                limpiar();
            }
        }

        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            pasar_campos_a_estudiante();
            if (estudiante.eliminar())
            {
                MessageBox.Show("El estudiante se eliminó correctamente", "Eliminar");
                limpiar();
            }
        }

        private void btn_listar_Click(object sender, EventArgs e)
        {
            dgv_lista.DataSource = estudiante.listar();
        }

        private bool validar()
        {
            decimal indice;
            string mensaje = "";
            if (txt_nombre.Text.Trim() == "" || txt_apellido.Text.Trim() == "")
                mensaje = "Escriba el nombre y el apellido";
            else if (codigo(cmb_sede) == "" || codigo(cmb_facultad) == "" || codigo(cmb_carrera) == "")
                mensaje = "Seleccione la sede, la facultad y la carrera";
            else if (!decimal.TryParse(txt_indice.Text, out indice) || indice < 0 || indice > 3)
                mensaje = "El índice académico debe ser un número entre 0 y 3";
            else if (cmb_sexo.SelectedIndex == 0 || cmb_estatus.SelectedIndex == 0)
                mensaje = "Seleccione el sexo y el estatus";
            if (mensaje == "")
                return true;
            MessageBox.Show(mensaje, "Datos incompletos");
            return false;
        }

        private void pasar_campos_a_estudiante()
        {
            estudiante.CEDULA = txt_cedula.Text;
            estudiante.NOMBRE = txt_nombre.Text.Trim();
            estudiante.APELLIDO = txt_apellido.Text.Trim();
            estudiante.DIRECCION = txt_direccion.Text.Trim();
            estudiante.CELULAR = txt_celular.Text.Trim();
            estudiante.CORREO = txt_correo.Text.Trim();
            estudiante.SEDE = codigo(cmb_sede);
            estudiante.FACULTAD = codigo(cmb_facultad);
            estudiante.CARRERA = codigo(cmb_carrera);
            estudiante.INDICE = txt_indice.Text == "" ? 0 : decimal.Parse(txt_indice.Text);
            // del texto "M - Masculino" se guarda solo la letra
            estudiante.SEXO = cmb_sexo.Text.Substring(0, 1);
            estudiante.ESTATUS = cmb_estatus.Text.Substring(0, 1);
        }

        private void pasar_estudiante_a_campos()
        {
            txt_nombre.Text = estudiante.NOMBRE;
            txt_apellido.Text = estudiante.APELLIDO;
            txt_direccion.Text = estudiante.DIRECCION;
            txt_celular.Text = estudiante.CELULAR;
            txt_correo.Text = estudiante.CORREO;
            txt_indice.Text = estudiante.INDICE.ToString("0.00");
            // al poner la sede se cargan sus facultades, y al poner la facultad sus carreras
            cmb_sede.SelectedValue = estudiante.SEDE;
            cmb_facultad.SelectedValue = estudiante.FACULTAD;
            cmb_carrera.SelectedValue = estudiante.CARRERA;
            cmb_sexo.SelectedIndex = cmb_sexo.FindString(estudiante.SEXO);
            cmb_estatus.SelectedIndex = cmb_estatus.FindString(estudiante.ESTATUS);
        }
    }
}
