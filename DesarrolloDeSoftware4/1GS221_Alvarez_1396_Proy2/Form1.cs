namespace _1GS221_Alvarez_1396_Proy2
{
    public partial class Form1 : Form
    {
        private const int MAXIMO = 10;
        private const double SEGUNDOS_TICK = 0.05;      // tmr_juego.Interval = 50 ms

        Lancha lancha = new Lancha();
        Buque buque = new Buque();
        Sobreviviente[] vsobreviviente = new Sobreviviente[MAXIMO];
        Tiburon[] vtiburon = new Tiburon[MAXIMO];

        private int puntaje = 0, nivel = 1, vidas = 5, rescatados = 0, tiempo = 0;
        private double inmune = 0;
        private bool en_buque = false;

        public Form1()
        {
            InitializeComponent();
            // lo que se agrega primero queda encima
            pnl_mar.Controls.Add(lancha.Imagen());
            for (int i = 0; i < MAXIMO; i++)
            {
                vtiburon[i] = new Tiburon();
                pnl_mar.Controls.Add(vtiburon[i].Imagen());
            }
            for (int i = 0; i < MAXIMO; i++)
            {
                vsobreviviente[i] = new Sobreviviente();
                pnl_mar.Controls.Add(vsobreviviente[i].Imagen());
            }
            pnl_mar.Controls.Add(buque.Imagen());
            lancha.desaparecer();
            buque.aparecer(pnl_mar);
        }

        private void btn_iniciar_Click(object sender, EventArgs e)
        {
            puntaje = 0;
            nivel = 1;
            vidas = 5;
            rescatados = 0;
            tiempo = 0;
            inmune = 0;
            en_buque = false;
            foreach (Sobreviviente sobreviviente in vsobreviviente)
                sobreviviente.desaparecer();
            foreach (Tiburon tiburon in vtiburon)
                tiburon.desaparecer();
            buque.aparecer(pnl_mar);
            lancha.reiniciar(pnl_mar);
            vsobreviviente[0].aparecer(pnl_mar, velocidad_nivel());
            vtiburon[0].aparecer(pnl_mar, velocidad_nivel());
            btn_iniciar.Text = "Reiniciar";
            btn_pausa.Text = "Pausa";
            btn_pausa.Enabled = true;
            actualizar_tablero();
            iniciar_timers(true);
            this.ActiveControl = null;
        }

        private void btn_pausa_Click(object sender, EventArgs e)
        {
            iniciar_timers(!tmr_juego.Enabled);
            btn_pausa.Text = tmr_juego.Enabled ? "Pausa" : "Continuar";
            this.ActiveControl = null;
        }

        private void btn_integrante_Click(object sender, EventArgs e)
        {
            Presentacion presentacion = new Presentacion();
            presentacion.Show();
        }

        private void iniciar_timers(bool encender)
        {
            tmr_juego.Enabled = encender;
            tmr_sobreviviente.Enabled = encender;
            tmr_reloj.Enabled = encender;
        }

        // Cada nivel aumenta 10 pixeles por segundo
        private int velocidad_nivel()
        {
            return 10 * nivel;
        }

        private void tmr_juego_Tick(object sender, EventArgs e)
        {
            lancha.mover(pnl_mar, SEGUNDOS_TICK);
            buque.mover(pnl_mar, SEGUNDOS_TICK);
            mover_sobrevivientes();
            mover_tiburones();
            revisar_lancha();
            actualizar_tablero();
        }

        private void mover_sobrevivientes()
        {
            for (int i = 0; i < MAXIMO; i++)
            {
                if (!vsobreviviente[i].activo())
                    continue;
                vsobreviviente[i].mover(pnl_mar, SEGUNDOS_TICK);
                vsobreviviente[i].rebotar(buque.Imagen());
                for (int j = i + 1; j < MAXIMO; j++)
                    if (vsobreviviente[j].activo() && vsobreviviente[i].rebotar(vsobreviviente[j].Imagen()))
                        vsobreviviente[j].rebotar(vsobreviviente[i].Imagen());
            }
        }

        private void mover_tiburones()
        {
            for (int i = 0; i < MAXIMO; i++)
            {
                if (!vtiburon[i].activo())
                    continue;
                vtiburon[i].mover(pnl_mar, SEGUNDOS_TICK);
                vtiburon[i].rebotar(buque.Imagen());
                for (int j = i + 1; j < MAXIMO; j++)
                    if (vtiburon[j].activo() && vtiburon[i].rebotar(vtiburon[j].Imagen()))
                        vtiburon[j].rebotar(vtiburon[i].Imagen());
                // el tiburon se come a los sobrevivientes que toca
                foreach (Sobreviviente sobreviviente in vsobreviviente)
                    if (sobreviviente.activo() && vtiburon[i].comer(sobreviviente.Imagen()))
                        sobreviviente.desaparecer();
            }
        }

        private void revisar_lancha()
        {
            bool toca_buque;
            foreach (Sobreviviente sobreviviente in vsobreviviente)
                if (sobreviviente.activo() && lancha.tocar(sobreviviente.Imagen()) && lancha.recoger())
                    sobreviviente.desaparecer();

            if (inmune > 0)
                inmune = inmune - SEGUNDOS_TICK;
            else
                foreach (Tiburon tiburon in vtiburon)
                    if (tiburon.activo() && lancha.tocar(tiburon.Imagen()))
                    {
                        perder_vida("Un tiburón destruyó la lancha");
                        return;
                    }

            // Solo se revisa cuando la lancha llega al buque
            toca_buque = lancha.tocar(buque.Imagen());
            if (toca_buque && !en_buque)
            {
                if (lancha.velocidad() > 10)
                {
                    perder_vida("La lancha se estrelló contra el buque");
                    return;
                }
                entregar(lancha.descargar());
            }
            en_buque = toca_buque;
        }

        private void entregar(int cantidad)
        {
            rescatados = rescatados + cantidad;
            puntaje = puntaje + cantidad * 10;
            // por cada 100 puntos sube el nivel
            if (1 + puntaje / 100 > nivel)
            {
                nivel = 1 + puntaje / 100;
                foreach (Sobreviviente sobreviviente in vsobreviviente)
                    sobreviviente.cambiarVelocidad(velocidad_nivel());
                foreach (Tiburon tiburon in vtiburon)
                    tiburon.cambiarVelocidad(velocidad_nivel());
            }
        }

        private void perder_vida(string motivo)
        {
            vidas--;
            lbl_mensaje.Text = motivo;
            lancha.reiniciar(pnl_mar);
            en_buque = false;
            inmune = 2;
            if (vidas > 0)
                return;
            iniciar_timers(false);
            lancha.desaparecer();
            btn_pausa.Enabled = false;
            actualizar_tablero();
            MessageBox.Show("Fin del juego\nRescatados: " + rescatados + "\nPuntaje: " + puntaje, "Rescate Marino");
        }

        // Cada 5 segundos aparece un sobreviviente (maximo 10)
        private void tmr_sobreviviente_Tick(object sender, EventArgs e)
        {
            foreach (Sobreviviente sobreviviente in vsobreviviente)
                if (!sobreviviente.activo())
                {
                    sobreviviente.aparecer(pnl_mar, velocidad_nivel());
                    return;
                }
        }

        // Cada segundo cuenta el tiempo y completa los tiburones del nivel
        private void tmr_reloj_Tick(object sender, EventArgs e)
        {
            int activos = 0;
            tiempo++;
            foreach (Tiburon tiburon in vtiburon)
                if (tiburon.activo())
                    activos++;
            if (activos < Math.Min(nivel, MAXIMO))
                foreach (Tiburon tiburon in vtiburon)
                    if (!tiburon.activo())
                    {
                        tiburon.aparecer(pnl_mar, velocidad_nivel());
                        break;
                    }
            if (tiempo % 3 == 0)
                lbl_mensaje.Text = "";
        }

        private void actualizar_tablero()
        {
            lbl_tiempo.Text = "Tiempo: " + (tiempo / 60).ToString("00") + ":" + (tiempo % 60).ToString("00");
            lbl_puntaje.Text = "Puntaje: " + puntaje;
            lbl_nivel.Text = "Nivel: " + nivel;
            lbl_vidas.Text = "Vidas: " + vidas;
            lbl_rescatados.Text = "Rescatados: " + rescatados;
            lbl_carga.Text = "En la lancha: " + lancha.Carga() + "/3";
            lbl_velocidad.Text = "Velocidad: " + Math.Round(lancha.velocidad()) + " px/s";
            lbl_velocidad.ForeColor = lancha.velocidad() > 10 ? Color.Orange : Color.White;
            lbl_gasolina.Text = "Gasolina: " + Math.Ceiling(lancha.Gasolina()) + " s";
            pgb_gasolina.Value = (int)Math.Ceiling(lancha.Gasolina());
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (!tmr_juego.Enabled)
                return base.ProcessCmdKey(ref msg, keyData);
            switch (keyData)
            {
                case Keys.Up:
                    lancha.arriba();
                    return true;
                case Keys.Down:
                    lancha.abajo();
                    return true;
                case Keys.Left:
                    lancha.izquierda();
                    return true;
                case Keys.Right:
                    lancha.derecha();
                    return true;
                case Keys.Space:
                    lancha.detener();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Evita que la barra espaciadora presione el boton que tiene el foco
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
                e.Handled = true;
        }
    }
}
