using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20261019_VectorClases
{
    internal class Lechuga
    {
        private PictureBox _imagen = new PictureBox();
        private int dirx = 0, diry = 0;
        private Random rnd = new Random();

        public Lechuga()
        {
            _imagen.Size = new Size(50, 50);
            _imagen.Location = new Point(rnd.Next(0,600), rnd.Next(0,800));
            _imagen.Image = Image.FromFile("imagen\\lechuga.jpg");
            _imagen.SizeMode = PictureBoxSizeMode.StretchImage;
            dirx = rnd.Next(-3, 3);
            diry = rnd.Next(-3, 3);

        }

        public PictureBox Imagen()
        {
            return _imagen;
        }

        public void mover(Form ventana)
        {
            int x, y;
            x = _imagen.Location.X;
            y = _imagen.Location.Y;

            if (x <= 0)
                dirx = -dirx;
            if (y <= 0)
                diry = -diry;
            if (x >= ventana.Width - _imagen.Width - 10)
                dirx = -dirx;
            if (y >= ventana.Height - _imagen.Height - 40)
                    diry = -diry;
            _imagen.Location = new Point(x + dirx, y + diry);
        }

        public void arriba()
        {
            diry--;
        }

        public void abajo()
        {
            diry++;
        }

        public void izquierda()
        {
            dirx--;
        }
        public void derecha()
        {
            dirx++;
        }

        public void desaparecer()
        {
            _imagen.Visible = false;
        }
    }

}
