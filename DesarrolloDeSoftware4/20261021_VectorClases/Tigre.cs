using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20261019_VectorClases
{
    internal class Tigre
    {
        private PictureBox _imagen = new PictureBox();
        private int dirx = 0, diry = 0;

        public Tigre()
        {
            _imagen.Size = new Size(60, 60);
            _imagen.Location = new Point(100, 100);
            _imagen.Image = Image.FromFile("imagen\\tigre.jpg");
            _imagen.SizeMode = PictureBoxSizeMode.StretchImage;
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

            if (diry > 0)
                _imagen.Image = Image.FromFile("imagen\\tigre_abajo.jpg");
            if (diry < 0)
                _imagen.Image = Image.FromFile("imagen\\tigre_arriba.jpg");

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

        public bool comer(PictureBox comida)
        {
            if (_imagen.Bounds.IntersectsWith(comida.Bounds))
                return true;
            else
                return false;
        }

    }
}
