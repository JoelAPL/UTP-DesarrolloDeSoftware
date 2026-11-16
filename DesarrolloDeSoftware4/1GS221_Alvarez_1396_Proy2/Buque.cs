using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1GS221_Alvarez_1396_Proy2
{
    // Cedula termina en 6: aparece del lado izquierdo y se mueve de abajo hacia arriba
    internal class Buque
    {
        private PictureBox _imagen = new PictureBox();
        private double y;
        private int velocidad = 40;

        public Buque()
        {
            _imagen.Size = new Size(60, 150);
            _imagen.Image = Image.FromFile("imagen\\buque.png");
            _imagen.SizeMode = PictureBoxSizeMode.StretchImage;
            _imagen.BackColor = Color.Transparent;
        }

        public PictureBox Imagen()
        {
            return _imagen;
        }

        public void aparecer(Panel mar)
        {
            y = mar.Height;
            _imagen.Location = new Point(5, (int)y);
        }

        // Como un cintillo: sale por arriba y vuelve a entrar por abajo
        public void mover(Panel mar, double segundos)
        {
            y = y - velocidad * segundos;
            if (y + _imagen.Height < 0)
                y = mar.Height;
            _imagen.Location = new Point(5, (int)y);
        }
    }
}
