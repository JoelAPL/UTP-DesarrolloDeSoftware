namespace _20261018_Proy1_Ascensor
{
    public partial class Form1 : Form
    {
        // Edificio de 10 pisos mas la planta baja (0 al 10)
        private const int PISOS = 10;
        private const int ALTO_PISO = 40;
        private const int PASO = 2;
        private const int Y_BASE = 60 + PISOS * ALTO_PISO;

        // tipo 0 = subir, tipo 1 = bajar
        private Button[,] vbtn_llamada = new Button[2, PISOS + 1];
        private bool[,] vllamada = new bool[2, PISOS + 1];
        private Label[] vlbl_piso = new Label[PISOS + 1];
        private string[] vtexto_boton = { "subir", "bajar" };
        private string[] vdireccion = { "Bajando", "Detenido", "Subiendo" };

        private Button btn_tmp;
        private int piso_actual = 0, dir = 0;
        // sentido que se esta atendiendo: 1 = llamadas de subir, -1 = llamadas de bajar, 0 = ninguna
        private int sentido_atencion = 0, sentido_ultimo = -1;
        // true mientras va al piso donde comienza el recorrido
        private bool buscando = false;
        private int piso_desde = 0, piso_hasta = PISOS;

        public Form1()
        {
            InitializeComponent();
            crear_pisos();
            crear_botones();
            for (int i = 0; i <= PISOS; i++)
            {
                cmb_desde.Items.Add(i);
                cmb_hasta.Items.Add(i);
            }
            cmb_hasta.SelectedIndex = PISOS;
            cmb_desde.SelectedIndex = 0;
            btn_ascensor.Location = new Point(330, y_piso(0));
            btn_ascensor.Text = piso_actual.ToString();
            btn_ascensor.BackColor = Color.Yellow;
            lbl_direccion.Text = vdireccion[dir + 1];
        }

        private int y_piso(int piso)
        {
            return Y_BASE - piso * ALTO_PISO;
        }

        private void crear_pisos()
        {
            for (int i = 0; i <= PISOS; i++)
            {
                vlbl_piso[i] = new Label();
                vlbl_piso[i].Text = i.ToString();
                vlbl_piso[i].AutoSize = true;
                vlbl_piso[i].Location = new Point(470, y_piso(i) + 7);
                this.Controls.Add(vlbl_piso[i]);
            }
        }

        private void crear_botones()
        {
            // subir va del piso 0 al 9 y bajar del piso 1 al 10
            for (int i = 0; i < PISOS; i++)
            {
                crear_boton(0, i);
                crear_boton(1, i + 1);
            }
        }

        private void crear_boton(int tipo, int piso)
        {
            btn_tmp = new Button();
            btn_tmp.Text = vtexto_boton[tipo];
            btn_tmp.Tag = tipo * (PISOS + 1) + piso;
            btn_tmp.Size = new Size(55, 30);
            btn_tmp.Location = new Point(400 + 110 * tipo, y_piso(piso));
            btn_tmp.Click += btn_llamada_Click;
            vbtn_llamada[tipo, piso] = btn_tmp;
            this.Controls.Add(btn_tmp);
        }

        private void btn_llamada_Click(object sender, EventArgs e)
        {
            int tipo, piso;
            btn_tmp = (Button)sender;
            tipo = Convert.ToInt32(btn_tmp.Tag) / (PISOS + 1);
            piso = Convert.ToInt32(btn_tmp.Tag) % (PISOS + 1);
            if (!piso_permitido(piso))
                return;
            vllamada[tipo, piso] = true;
            btn_tmp.BackColor = Color.DeepSkyBlue;
            if (rbt_encendido.Checked && dir == 0 && !tmr_espera.Enabled)
                atender();
        }

        private bool piso_permitido(int piso)
        {
            bool en_rango, paridad;
            en_rango = piso >= piso_desde && piso <= piso_hasta;
            paridad = rbt_todos.Checked || piso % 2 == (rbt_pares.Checked ? 0 : 1);
            return en_rango && paridad;
        }

        // 1 (subir) -> 0, -1 (bajar) -> 1
        private int indice(int sentido)
        {
            return (1 - sentido) / 2;
        }

        // Subir: piso mas bajo con llamada. Bajar: piso mas alto con llamada. -1 si no hay
        private int buscar_extremo(int sentido)
        {
            int inicio = PISOS * (1 - sentido) / 2;
            for (int k = 0; k <= PISOS; k++)
                if (vllamada[indice(sentido), inicio + sentido * k])
                    return inicio + sentido * k;
            return -1;
        }

        private bool hay_llamada_adelante(int sentido)
        {
            for (int p = piso_actual + sentido; p >= 0 && p <= PISOS; p += sentido)
                if (vllamada[indice(sentido), p])
                    return true;
            return false;
        }

        // Al terminar un recorrido se le da prioridad al otro tipo de llamada (intercalado)
        private void iniciar_ronda()
        {
            int opuesto = -sentido_ultimo;
            sentido_atencion = 0;
            if (buscar_extremo(sentido_ultimo) >= 0)
                sentido_atencion = sentido_ultimo;
            if (buscar_extremo(opuesto) >= 0)
                sentido_atencion = opuesto;
            if (sentido_atencion != 0)
            {
                sentido_ultimo = sentido_atencion;
                buscando = true;
            }
        }

        // Se llama cada vez que el ascensor esta en un piso y puede decidir que hacer
        private void atender()
        {
            int tipo;
            if (!rbt_encendido.Checked)
                return;
            if (sentido_atencion == 0 || (!buscando && !hay_llamada_adelante(sentido_atencion)
                && !vllamada[indice(sentido_atencion), piso_actual]))
                iniciar_ronda();
            if (sentido_atencion == 0)
            {
                reposo();
                return;
            }
            tipo = indice(sentido_atencion);
            // Si el piso de inicio queda en el mismo sentido del recorrido, ya esta recorriendo
            if (buscando && (buscar_extremo(sentido_atencion) - piso_actual) * sentido_atencion >= 0)
                buscando = false;
            if (!buscando && vllamada[tipo, piso_actual])
            {
                detener(tipo);
                return;
            }
            if (buscando)
                mover(-sentido_atencion);
            else
                mover(sentido_atencion);
        }

        private void mover(int direccion)
        {
            dir = direccion;
            btn_ascensor.BackColor = Color.Green;
            lbl_direccion.Text = vdireccion[dir + 1];
            tmr_ascensor.Start();
        }

        private void detener(int tipo)
        {
            vllamada[tipo, piso_actual] = false;
            vbtn_llamada[tipo, piso_actual].BackColor = SystemColors.Control;
            vbtn_llamada[tipo, piso_actual].UseVisualStyleBackColor = true;
            reposo();
            tmr_espera.Start();
        }

        private void reposo()
        {
            dir = 0;
            tmr_ascensor.Stop();
            btn_ascensor.BackColor = Color.Yellow;
            lbl_direccion.Text = vdireccion[dir + 1];
        }

        private void tmr_ascensor_Tick(object sender, EventArgs e)
        {
            btn_ascensor.Top = btn_ascensor.Top - dir * PASO;
            if ((Y_BASE - btn_ascensor.Top) % ALTO_PISO == 0)
            {
                piso_actual = (Y_BASE - btn_ascensor.Top) / ALTO_PISO;
                btn_ascensor.Text = piso_actual.ToString();
                atender();
            }
        }

        private void tmr_espera_Tick(object sender, EventArgs e)
        {
            tmr_espera.Stop();
            atender();
        }

        private void rbt_estado_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rbt_tmp = (RadioButton)sender;
            if (!rbt_tmp.Checked)
                return;
            if (rbt_encendido.Checked)
            {
                if (dir != 0)
                    mover(dir);
                else
                    atender();
            }
            else
            {
                tmr_ascensor.Stop();
                tmr_espera.Stop();
                btn_ascensor.BackColor = Color.Red;
                lbl_direccion.Text = rbt_tmp.Text;
            }
        }

        private void cmb_rango_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_desde.SelectedIndex < cmb_hasta.SelectedIndex)
            {
                piso_desde = cmb_desde.SelectedIndex;
                piso_hasta = cmb_hasta.SelectedIndex;
                return;
            }
            MessageBox.Show("El piso Desde debe ser menor que el piso Hasta");
            cmb_desde.SelectedIndex = piso_desde;
            cmb_hasta.SelectedIndex = piso_hasta;
        }
    }
}
