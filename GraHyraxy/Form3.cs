using System;
using System.Windows.Forms;

namespace GraHyraxy
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
          
            numX.Value = UstawieniaGry.X;
            numY.Value = UstawieniaGry.Y;
            numHyrax.Value = UstawieniaGry.LiczbaHyrax;
            numSzop.Value = UstawieniaGry.LiczbaSzop;
            numKrokodyl.Value = UstawieniaGry.LiczbaKrokodyl;
            numCzas.Value = UstawieniaGry.LimitCzasu;
        }

        private void btnZapisz_Click(object sender, EventArgs e)
        {
            
            UstawieniaGry.X = (int)numX.Value;
            UstawieniaGry.Y = (int)numY.Value;
            UstawieniaGry.LiczbaHyrax = (int)numHyrax.Value;
            UstawieniaGry.LiczbaSzop = (int)numSzop.Value;
            UstawieniaGry.LiczbaKrokodyl = (int)numKrokodyl.Value;
            UstawieniaGry.LimitCzasu = (int)numCzas.Value;

            this.Close(); 
        }

        private void btnZapisz_Click_1(object sender, EventArgs e)
        {
            UstawieniaGry.X = (int)numX.Value;
            UstawieniaGry.Y = (int)numY.Value;
            UstawieniaGry.LiczbaHyrax = (int)numHyrax.Value;
            UstawieniaGry.LiczbaSzop = (int)numSzop.Value;
            UstawieniaGry.LiczbaKrokodyl = (int)numKrokodyl.Value;
            UstawieniaGry.LimitCzasu = (int)numCzas.Value;

            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}