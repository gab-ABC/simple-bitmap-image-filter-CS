using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TP7
{
    public partial class Form1 : Form
    {
        InsertionTableau InsertionTableau;
        TraitementTableau TraitementTableau;
        AffichageTableau AffichageTableau;

        public Form1()
        {
            InitializeComponent();

            this.Width = 1200;
            this.Height = 900;

            InsertionTableau = new InsertionTableau();
            InsertionTableau.ouvrirF.Click += chargerImage;
            InsertionTableau.SetBounds(2, 10, 400, 150);
            this.Controls.Add(InsertionTableau);

            TraitementTableau = new TraitementTableau();
            TraitementTableau.SetBounds(2, 150, 300, 300);
            this.Controls.Add(TraitementTableau);
        }

        private void chargerImage(object sender, EventArgs e)
        {
            if (InsertionTableau.isPath)
            {
                if (AffichageTableau != null)
                {
                    this.Controls.Remove(AffichageTableau);
                    AffichageTableau.Dispose();
                }

                AffichageTableau = new AffichageTableau(
                    InsertionTableau.get_UrlFichier(), 850, 600);

                AffichageTableau.SetBounds(300, 180, 850, 600);
                this.Controls.Add(AffichageTableau);

                TraitementTableau.button_razRouge.Click -= AffichageTableau.RAZ_rougeTableau;
                TraitementTableau.button_razRouge.Click += AffichageTableau.RAZ_rougeTableau;

                TraitementTableau.button_razTotal.Click -= AffichageTableau.RAZ_totalTableau;
                TraitementTableau.button_razTotal.Click += AffichageTableau.RAZ_totalTableau;

                TraitementTableau.button_razBleu.Click -= AffichageTableau.RAZ_bleuTableau;
                TraitementTableau.button_razBleu.Click += AffichageTableau.RAZ_bleuTableau;

                TraitementTableau.button_razVert.Click -= AffichageTableau.RAZ_vertTableau;
                TraitementTableau.button_razVert.Click += AffichageTableau.RAZ_vertTableau;

                TraitementTableau.button_nivGris.Click -= AffichageTableau.Conversion_GrisTableau;
                TraitementTableau.button_nivGris.Click += AffichageTableau.Conversion_GrisTableau;

                TraitementTableau.button_binTable.Click -= AffichageTableau.Binarisation_NBTableau;
                TraitementTableau.button_binTable.Click += AffichageTableau.Binarisation_NBTableau;

                TraitementTableau.button_table3.Click -= AffichageTableau.Lissage_Tableau;
                TraitementTableau.button_table3.Click += AffichageTableau.Lissage_Tableau;
            }
        }

    }
}
