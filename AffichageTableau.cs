using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TP7
{
    internal class AffichageTableau : Panel
    {
        public PictureBox pictureBox;
        public Bitmap     image;

        // ====================================================================
        // GET & SET
        // ====================================================================
        public Bitmap get_bmp() { return image; }
        public void set_bmp(string path) { this.image = new Bitmap(path); }
        // ====================================================================
        // FUNCTION
        // ====================================================================
        public AffichageTableau(string path, int w, int h) 
        { 
            pictureBox = new PictureBox();
            image        = new Bitmap(path);
            pictureBox.Image = image;
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox.SetBounds(0,0, w,h);
            this.Controls.Add(pictureBox);
        }

        public void RAZ_totalTableau(Object sender, EventArgs e) 
        {
            for (int x = 0; x < image.Width; x++)
                for (int y = 0; y < image.Height; y++)
                {
                    Color c = image.GetPixel(x, y);
                    Color c2 = Color.FromArgb(0, 0, 0);
                    image.SetPixel(x, y, c2);
                }
            pictureBox.Image = image;
        }
        public void RAZ_rougeTableau(Object sender, EventArgs e)
        {
            for (int x = 0; x < image.Width; x++)
                for (int y = 0; y < image.Height; y++)
                {
                    Color c = image.GetPixel(x, y);
                    Color c2 = Color.FromArgb(0, c.G, c.B);
                    image.SetPixel(x, y, c2);
                }
            pictureBox.Image = image;
        }
        public void RAZ_vertTableau(Object sender, EventArgs e) 
        {
            for (int x = 0; x < image.Width; x++)
                for (int y = 0; y < image.Height; y++)
                {
                    Color c = image.GetPixel(x, y);
                    Color c2 = Color.FromArgb(c.R, 0, c.B);
                    image.SetPixel(x, y, c2);
                }
            pictureBox.Image = image;
        }
        public void RAZ_bleuTableau(Object sender, EventArgs e) 
        {
            for (int x = 0; x < image.Width; x++)
                for (int y = 0; y < image.Height; y++)
                {
                    Color c = image.GetPixel(x, y);
                    Color c2 = Color.FromArgb(c.R, c.G, 0);
                    image.SetPixel(x, y, c2);
                }
            pictureBox.Image = image;
        }
        public void Conversion_GrisTableau(Object sender, EventArgs e) 
        {
            int temp;
            for (int x = 0; x < image.Width;x++)
                for(int y = 0;y < image.Height;y++)
                {
                    Color c = image.GetPixel(x, y);
                    temp = c.R + c.G + c.B / 3;
                    if (temp > 255) temp = 255;
                    if (temp < 0) temp = 0;
                    Color c2 = Color.FromArgb(temp, temp, temp);
                    image.SetPixel(x, y, c2);
                }
            pictureBox.Image = image;
        }
        public void Binarisation_NBTableau(Object sender, EventArgs e) 
        {
            int temp, seuil = (int)TraitementTableau.seuil.Value;
            for (int x = 0; x < image.Width; x++)
                for (int y = 0; y < image.Height; y++)
                {
                    Color c = image.GetPixel(x, y);
                    temp = c.R + c.G + c.B / 3;
                    if (temp > seuil) temp = 255;
                    if (temp < seuil) temp = 0;
                    Color c2 = Color.FromArgb(temp, temp, temp);
                    image.SetPixel(x, y, c2);
                }
            pictureBox.Image = image;
        }
        public void Lissage_Tableau(Object sender, EventArgs e) 
        {
            for(int x = 1;x < image.Width - 1;x++) 
                for (int y=1;y < image.Height - 1;y++)
                {
                    int r = image.GetPixel(x, y).R;
                    r += image.GetPixel(x - 1, y - 1).R;
                    r += image.GetPixel(x + 1, y + 1).R;
                    r += image.GetPixel(x - 1, y + 1).R;
                    r += image.GetPixel(x + 1, y - 1).R;
                    r += image.GetPixel(x - 1, y).R;
                    r += image.GetPixel(x + 1, y).R;
                    r += image.GetPixel(x, y - 1).R;
                    r += image.GetPixel(x, y + 1).R;

                    int g = image.GetPixel(x, y).R;
                    g += image.GetPixel(x - 1, y - 1).R;
                    g += image.GetPixel(x + 1, y + 1).R;
                    g += image.GetPixel(x - 1, y + 1).R;
                    g += image.GetPixel(x + 1, y - 1).R;
                    g += image.GetPixel(x - 1, y).R;
                    g += image.GetPixel(x + 1, y).R;
                    g += image.GetPixel(x, y - 1).R;
                    g += image.GetPixel(x, y + 1).R;

                    int b = image.GetPixel(x, y).R;
                    b += image.GetPixel(x - 1, y - 1).R;
                    b += image.GetPixel(x + 1, y + 1).R;
                    b += image.GetPixel(x - 1, y + 1).R;
                    b += image.GetPixel(x + 1, y - 1).R;
                    b += image.GetPixel(x - 1, y).R;
                    b += image.GetPixel(x + 1, y).R;
                    b += image.GetPixel(x, y - 1).R;
                    b += image.GetPixel(x, y + 1).R;

                    Color c = Color.FromArgb(r / 9, g / 9, b / 9);

                    image.SetPixel(x, y, c);
                }
            pictureBox.Image = image;
        }
    }
}
