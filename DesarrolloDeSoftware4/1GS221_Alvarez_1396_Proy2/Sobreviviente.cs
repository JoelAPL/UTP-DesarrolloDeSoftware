using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1GS221_Alvarez_1396_Proy2
{
    internal class Sobreviviente
    {
        private PictureBox _imagen = new PictureBox();
        private static Random rnd = new Random();
        private double x, y;
        private int dirx = 1, diry = 1, velocidad = 10;

        public Sobreviviente()
        {
            _imagen.Size = new Size(32, 32);
            _imagen.Image = Image.FromFile("imagen\\sobreviviente.png");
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

        public void aparecer(Panel mar, int vel)
        {
            x = rnd.Next(100, mar.Width - _imagen.Width);
            y = rnd.Next(0, mar.Height - _imagen.Height);
            dirx = rnd.Next(2) * 2 - 1;
            diry = rnd.Next(2) * 2 - 1;
            velocidad = vel;
            _imagen.Location = new Point((int)x, (int)y);
            _imagen.Visible = true;
        }

        // segundos = tiempo que paso desde el ultimo movimiento
        public void mover(Panel mar, double segundos)
        {
            if (x <= 0)
                dirx = 1;
            if (y <= 0)
                diry = 1;
            if (x >= mar.Width - _imagen.Width)
                dirx = -1;
            if (y >= mar.Height - _imagen.Height)
                diry = -1;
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
                dirx = -dirx;
            if ((otroy - cy) * diry > 0)
                diry = -diry;
            return true;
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
