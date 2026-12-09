using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace TP7
{
    internal class TraitementTableau : Panel
    {
        public Label title;
        public static NumericUpDown seuil;
        public Button button_razTotal, button_razRouge, button_razVert, button_razBleu;
        public Button button_nivGris, button_binTable, button_table3;

        // ====================================================================
        // FUNCTION
        // ====================================================================
        public TraitementTableau() { 

            title = new Label();
            title.Text = "Traitement du fichier";
            title.Font = new Font("NerdBrain", 14, FontStyle.Bold);
            title.SetBounds(15, 20, 220, 25);
            this.Controls.Add(title);

            button_razTotal = new Button();
            button_razTotal.TextAlign = ContentAlignment.MiddleLeft;
            button_razTotal.Text = "RAZ Total Tableau";
            button_razTotal.SetBounds(20, 50, 150, 25);
            this.Controls.Add((Button)button_razTotal);

            button_razRouge = new Button();
            button_razRouge.TextAlign = ContentAlignment.MiddleLeft;
            button_razRouge.Text = "RAZ Rouge Tableau";
            button_razRouge.SetBounds(20, 80, 150, 25);
            this.Controls.Add((Button)button_razRouge);

            button_razVert = new Button();
            button_razVert.TextAlign = ContentAlignment.MiddleLeft;
            button_razVert.Text = "RAZ Vert Tableau";
            button_razVert.SetBounds(20, 110, 150, 25);
            this.Controls.Add((Button)button_razVert);

            button_razBleu = new Button();
            button_razBleu.TextAlign = ContentAlignment.MiddleLeft;
            button_razBleu.Text = "RAZ Bleu Tableau";
            button_razBleu.SetBounds(20, 140, 150, 25);
            this.Controls.Add((Button)button_razBleu);

            button_nivGris = new Button();
            button_nivGris.TextAlign = ContentAlignment.MiddleLeft;
            button_nivGris.Text = "Niveau de Gris";
            button_nivGris.SetBounds(20, 170, 150, 25);
            this.Controls.Add((Button)button_nivGris);

            button_binTable = new Button();
            button_binTable.TextAlign = ContentAlignment.MiddleLeft;
            button_binTable.Text = "Binalisation du Tableau";
            button_binTable.SetBounds(20, 200, 150, 25);
            this.Controls.Add((Button)button_binTable);

            button_table3 = new Button();
            button_table3.TextAlign = ContentAlignment.MiddleLeft;
            button_table3.Text = "Lissage du Tableau 3x3";
            button_table3.SetBounds(20, 230, 150, 25);
            this.Controls.Add((Button)button_table3);

            seuil = new NumericUpDown();
            seuil.SetBounds(20, 260, 150, 25);
            seuil.Maximum = 255;
            seuil.Value = 100;
            this.Controls.Add(seuil);
        }
    }
}
