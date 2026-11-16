using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1GS221_Alvarez_1396_Proy2
{
    internal class Lancha
    {
        private const int VELOCIDAD_MAXIMA = 50;
        private const int CAPACIDAD = 3;
        private const double GASOLINA_LLENA = 60;

        private PictureBox _imagen = new PictureBox();
        // indice = (direccion y + 1) * 3 + (direccion x + 1)
        private string[] vnombre = { "lancha_ai", "lancha_a", "lancha_ad",
                                     "lancha_i",  "lancha_a", "lancha_d",
                                     "lancha_bi", "lancha_b", "lancha_bd" };
        private Image[] vimagen = new Image[9];
        private double x, y;
        private int velx = 0, vely = 0, carga = 0;
        private double gasolina = GASOLINA_LLENA;

        public Lancha()
        {
            for (int i = 0; i < vimagen.Length; i++)
                vimagen[i] = Image.FromFile("imagen\\" + vnombre[i] + ".png");
            _imagen.Size = new Size(44, 44);
            _imagen.Image = vimagen[1];
            _imagen.SizeMode = PictureBoxSizeMode.StretchImage;
            _imagen.BackColor = Color.Transparent;
        }

        public PictureBox Imagen()
        {
            return _imagen;
        }

        public void reiniciar(Panel mar)
        {
            x = (mar.Width - _imagen.Width) / 2;
            y = (mar.Height - _imagen.Height) / 2;
            velx = 0;
            vely = 0;
            carga = 0;
            gasolina = GASOLINA_LLENA;
            _imagen.Image = vimagen[1];
            _imagen.Location = new Point((int)x, (int)y);
            _imagen.Visible = true;
        }

        // Cada flecha cambia la velocidad 5 pixeles por segundo (solo si hay gasolina)
        public void arriba()
        {
            acelerar(0, -5);
        }

        public void abajo()
        {
            acelerar(0, 5);
        }

        public void izquierda()
        {
            acelerar(-5, 0);
        }

        public void derecha()
        {
            acelerar(5, 0);
        }

        // Sin gasolina no puede cambiar de direccion y nunca pasa de 50 pixeles por segundo
        private void acelerar(int cambiox, int cambioy)
        {
            int nuevax = velx + cambiox, nuevay = vely + cambioy;
            if (gasolina <= 0)
                return;
            if (Math.Sqrt(nuevax * nuevax + nuevay * nuevay) > VELOCIDAD_MAXIMA)
                return;
            velx = nuevax;
            vely = nuevay;
        }

        public void detener()
        {
            if (gasolina > 0)
            {
                velx = 0;
                vely = 0;
            }
        }

        public void mover(Panel mar, double segundos)
        {
            int indice;
            x = x + velx * segundos;
            y = y + vely * segundos;
            // en el borde del mar se detiene en esa direccion
            if (x < 0 || x > mar.Width - _imagen.Width)
                velx = 0;
            if (y < 0 || y > mar.Height - _imagen.Height)
                vely = 0;
            x = Math.Max(0, Math.Min(x, mar.Width - _imagen.Width));
            y = Math.Max(0, Math.Min(y, mar.Height - _imagen.Height));
            if (velx != 0 || vely != 0)
                gasolina = Math.Max(0, gasolina - segundos);
            indice = (Math.Sign(vely) + 1) * 3 + Math.Sign(velx) + 1;
            if (indice != 4)
                _imagen.Image = vimagen[indice];
            _imagen.Location = new Point((int)x, (int)y);
        }

        public bool tocar(PictureBox otro)
        {
            if (_imagen.Bounds.IntersectsWith(otro.Bounds))
                return true;
            else
                return false;
        }

        public bool recoger()
        {
            if (carga >= CAPACIDAD)
                return false;
            carga++;
            return true;
        }

        // Deja a los sobrevivientes en el buque y recarga gasolina
        public int descargar()
        {
            int entregados = carga;
            carga = 0;
            velx = 0;
            vely = 0;
            gasolina = GASOLINA_LLENA;
            return entregados;
        }

        public double velocidad()
        {
            return Math.Sqrt(velx * velx + vely * vely);
        }

        public double Gasolina()
        {
            return gasolina;
        }

        public int Carga()
        {
            return carga;
        }

        public void desaparecer()
        {
            _imagen.Visible = false;
        }
    }
}
