using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TP7
{
    internal class InsertionTableau : Panel
    {
        public  Label title, path;
        public  Button ouvrirF, sauveF;
        private string url_fichier;
        public bool isPath = false;

        // ====================================================================
        // GET & SET
        // ====================================================================
        public string get_UrlFichier() { return url_fichier; }
        public void   set_UrlFichier(string url) { this.url_fichier = url; }

        // ====================================================================
        // FUNCTION
        // ====================================================================
        public InsertionTableau() 
        {
            title = new Label();
            title.Text = "Contrôle du fichier";
            title.Font = new Font("NerdBrain", 14, FontStyle.Bold);
            title.SetBounds(15, 20, this.Width, 25);
            this.Controls.Add(title);

            path = new Label();
            path.BackColor = Color.White;
            path.TextAlign = ContentAlignment.MiddleLeft;
            path.Text = url_fichier == null ? "Chemin non-défini" : url_fichier;
            path.Font = new Font("NerdBrain", 8, FontStyle.Italic);
            path.BorderStyle = BorderStyle.FixedSingle;
            path.SetBounds(20, 50, 180, 25);
            this.Controls.Add(path);

            ouvrirF = new Button();
            ouvrirF.TextAlign = ContentAlignment.MiddleLeft;
            ouvrirF.Text = "Ouvrir un fichier";
            ouvrirF.Click += ouvrirFichier_click;
            ouvrirF.SetBounds(20, 80, 150, 25);

            sauveF = new Button();
            sauveF.TextAlign = ContentAlignment.MiddleLeft;
            sauveF.Text = "Sauvegarder le fichier";
            sauveF.Click += sauvegarderFichier_click;
            sauveF.SetBounds(20, 110, 150, 25);

            this.Controls.Add(ouvrirF);
            this.Controls.Add(sauveF);
        }
        public void ouvrirFichier_click(Object sender, EventArgs eventArgs) 
        {
            OpenFileDialog dialog = new OpenFileDialog();//instancie objet 
            dialog.CheckPathExists = true;
            dialog.CheckFileExists = true;
            // si l'utilisateur a bien sélectionner un fichier 
            if (dialog.ShowDialog() == DialogResult.OK) url_fichier = dialog.FileName;
            path.Text = url_fichier;
            this.Width += url_fichier.Length * 2;
            path.SetBounds(20,50, this.Width - 50, 25);
            isPath = true;
        }
        public void sauvegarderFichier_click(Object sender, EventArgs eventArgs) 
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "JPeg Image|*.jpg|Bitmap Image|*.bmp|Gif Image|*.gif";
            saveFileDialog1.Title = "Save an Image File";
            saveFileDialog1.ShowDialog();

            // If the file name is not an empty string open it for saving.
            if (saveFileDialog1.FileName != "")
            {
                // Saves the Image via a FileStream created by the OpenFile method.
                System.IO.FileStream fs = (System.IO.FileStream)saveFileDialog1.OpenFile();
                // Saves the Image in the appropriate ImageFormat based upon the
                // File type selected in the dialog box.
                // NOTE that the FilterIndex property is one-based.
                switch (saveFileDialog1.FilterIndex)
                {
                    case 1:
                        this.path.Image.Save(fs,
                          System.Drawing.Imaging.ImageFormat.Jpeg);
                        break;

                    case 2:
                        this.path.Image.Save(fs,
                          System.Drawing.Imaging.ImageFormat.Bmp);
                        break;

                    case 3:
                        this.path.Image.Save(fs,
                          System.Drawing.Imaging.ImageFormat.Gif);
                        break;
                }

                fs.Close();
            }
        }
        public void fichierBitmap() { }
        public void tableauBitmap() { }
    }
}
