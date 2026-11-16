using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1GS221_Alvarez_1396_Proy2
{
    internal class Tiburon
    {
        private PictureBox _imagen = new PictureBox();
        private static Random rnd = new Random();
        // 0 = mirando a la izquierda, 1 = mirando a la derecha
        private Image[] vimagen = new Image[2];
        private double x, y;
        private int dirx = 1, diry = 1, velocidad = 10;

        public Tiburon()
        {
            vimagen[0] = Image.FromFile("imagen\\tiburon_i.png");
            vimagen[1] = Image.FromFile("imagen\\tiburon_d.png");
            _imagen.Size = new Size(64, 35);
            _imagen.Image = vimagen[1];
            _imagen.SizeMode = PictureBoxSizeMode.StretchImage;
            _imagen.BackColor = Color.Transparent;
            _imagen.Visible = false;
        }

        public PictureBox Imagen()
        {
            return _imagen;
        }

        public bool activo()
        {
            return _imagen.Visible;
        }

        // Aparece desde uno de los 4 lados del mar, nadando hacia adentro
        public void aparecer(Panel mar, int vel)
        {
            int lado = rnd.Next(4);
            x = rnd.Next(100, mar.Width - _imagen.Width);
            y = rnd.Next(0, mar.Height - _imagen.Height);
            dirx = rnd.Next(2) * 2 - 1;
            diry = rnd.Next(2) * 2 - 1;
            switch (lado)
            {
                case 0:     // arriba
                    y = 0;
                    diry = 1;
                    break;
                case 1:     // abajo
                    y = mar.Height - _imagen.Height;
                    diry = -1;
                    break;
                case 2:     // izquierda
                    x = 0;
                    dirx = 1;
                    break;
                case 3:     // derecha
                    x = mar.Width - _imagen.Width;
                    dirx = -1;
                    break;
            }
            velocidad = vel;
            _imagen.Location = new Point((int)x, (int)y);
            _imagen.Image = vimagen[(dirx + 1) / 2];
            _imagen.Visible = true;
        }

        public void mover(Panel mar, double segundos)
        {
            int dir_anterior = dirx;
            if (x <= 0)
                dirx = 1;
            if (y <= 0)
                diry = 1;
            if (x >= mar.Width - _imagen.Width)
                dirx = -1;
            if (y >= mar.Height - _imagen.Height)
                diry = -1;
            if (dirx != dir_anterior)
                _imagen.Image = vimagen[(dirx + 1) / 2];
            x = x + dirx * velocidad * segundos;
            y = y + diry * velocidad * segundos;
            _imagen.Location = new Point((int)x, (int)y);
        }

        // Si toca al otro objeto cambia de direccion, solo si va hacia el
        public bool rebotar(PictureBox otro)
        {
            int cx, cy, otrox, otroy;
            if (!_imagen.Bounds.IntersectsWith(otro.Bounds))
                return false;
            cx = _imagen.Left + _imagen.Width / 2;
            cy = _imagen.Top + _imagen.Height / 2;
            otrox = otro.Left + otro.Width / 2;
            otroy = otro.Top + otro.Height / 2;
            if ((otrox - cx) * dirx > 0)
            {
                dirx = -dirx;
                _imagen.Image = vimagen[(dirx + 1) / 2];
            }
            if ((otroy - cy) * diry > 0)
                diry = -diry;
            return true;
        }

        public bool comer(PictureBox comida)
        {
            if (_imagen.Bounds.IntersectsWith(comida.Bounds))
                return true;
            else
                return false;
        }

        public void cambiarVelocidad(int vel)
        {
            velocidad = vel;
        }

        public void desaparecer()
        {
            _imagen.Visible = false;
        }
    }
}
