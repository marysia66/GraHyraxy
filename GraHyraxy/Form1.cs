using System;
using System.IO;
using System.Windows.Forms;

namespace GraHyraxy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            Form2 gra = new Form2();
            gra.Show();
            this.Hide();
        }

        private void btnUstawienia_Click(object sender, EventArgs e)
        {
            Form3 ustawienia = new Form3();
            ustawienia.ShowDialog();
        }

        private void btnWyniki_Click(object sender, EventArgs e)
        {
            if (File.Exists("wyniki.txt"))
            {
                string wyniki = File.ReadAllText("wyniki.txt");
                MessageBox.Show(wyniki, "Tabela Wyników");
            }
            else
            {
                MessageBox.Show("Jeszcze nikt nie wygrał. Zagraj, aby zapisać pierwszy czas!", "Tabela Wyników");
            }
        }

        private void btnKoniec_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}