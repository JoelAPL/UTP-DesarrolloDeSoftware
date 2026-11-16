using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20261007_CrearImagen
{
    internal class Tigre
    {
        private PictureBox _tigre = new PictureBox();
        private int _dirx =0, _diry=0;

        public Tigre()
        {
            _tigre.Image = Image.FromFile("imagen\\tigre.jpg");
            _tigre.Size = new Size(80, 80);
            _tigre.Location = new Point(300, 200);
            _tigre.SizeMode = PictureBoxSizeMode.StretchImage;
        }
        public PictureBox imagen()
        {
            return _tigre;
        }

        public void actualizar()
        {
            int x, y;
            x = _tigre.Location.X;
            y = _tigre.Location.Y;
            _tigre.Location = new Point(x+_dirx, y+_diry);
        }

        public void arriba()
        {
            _diry--;
        }
        public void abajo()
        {
            _diry++;
        }

    }
}
