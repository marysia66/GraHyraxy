using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GraHyraxy
{
    public partial class Form2 : Form
    {
        private int punkty = 0;
        private int pozostalyCzas = UstawieniaGry.LimitCzasu;
        private Random rnd = new Random();

        public Form2()
        {
            InitializeComponent();

            this.Load += Form2_Load;
            timerGlowny.Tick += timerGlowny_Tick;
            timerZnikacz.Tick += timerZnikacz_Tick;
            timerSekundy.Tick += timerSekundy_Tick;

            timerGlowny.Interval = 3000;
            timerZnikacz.Interval = 1000;
            timerSekundy.Interval = 1000;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            GenerujPlansze();
            timerGlowny.Start();
            timerSekundy.Start();
            lblStoper.Text = "Czas: " + pozostalyCzas + "s";
        }

        private void GenerujPlansze()
        {
            panelPlansza.Controls.Clear();
            panelPlansza.ColumnCount = UstawieniaGry.X;
            panelPlansza.RowCount = UstawieniaGry.Y;
            panelPlansza.ColumnStyles.Clear();
            panelPlansza.RowStyles.Clear();

            for (int i = 0; i < UstawieniaGry.X; i++)
                panelPlansza.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / UstawieniaGry.X));

            for (int i = 0; i < UstawieniaGry.Y; i++)
                panelPlansza.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / UstawieniaGry.Y));

            for (int i = 0; i < UstawieniaGry.X * UstawieniaGry.Y; i++)
            {
                Button btn = new Button { Dock = DockStyle.Fill, Tag = "puste", FlatStyle = FlatStyle.Flat };
                btn.Click += Pole_Click;
                panelPlansza.Controls.Add(btn);
            }
        }

        private void timerSekundy_Tick(object sender, EventArgs e)
        {
            pozostalyCzas--;
            lblStoper.Text = "Czas: " + pozostalyCzas + "s";

            if (pozostalyCzas <= 0)
            {
                ZatrzymajGre();
                MessageBox.Show("Czas się skończył! Koniec gry.");
                PowrotDoMenu();
            }
        }

        private void timerGlowny_Tick(object sender, EventArgs e)
        {
            WyczyscPlansze();

            RozmiescPostacie("Hyrax", UstawieniaGry.LiczbaHyrax, Color.Green);
            RozmiescPostacie("Szop", UstawieniaGry.LiczbaSzop, Color.Orange);

            if (UstawieniaGry.LiczbaKrokodyl > 0)
                RozmiescPostacie("Krokodyl", 1, Color.Red);

            timerZnikacz.Start();
        }

        private void RozmiescPostacie(string typ, int ilosc, Color kolor)
        {
            var przyciski = panelPlansza.Controls.Cast<Button>().Where(b => b.Tag.ToString() == "puste").ToList();

            for (int i = 0; i < ilosc && przyciski.Count > 0; i++)
            {
                int index = rnd.Next(przyciski.Count);
                przyciski[index].Tag = typ;
                przyciski[index].BackColor = kolor;
                przyciski[index].Text = typ;
                przyciski.RemoveAt(index);
            }
        }

        private void WyczyscPlansze()
        {
            foreach (Button btn in panelPlansza.Controls)
            {
                btn.Tag = "puste";
                btn.BackColor = SystemColors.Control;
                btn.Text = "";
                btn.Enabled = true;
            }
        }

        private void timerZnikacz_Tick(object sender, EventArgs e)
        {
            WyczyscPlansze();
            timerZnikacz.Stop();
        }

        private void Pole_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.Tag.ToString() == "Hyrax")
            {
                punkty++;
                btn.BackColor = SystemColors.Control;
                btn.Enabled = false;

                if (punkty >= UstawieniaGry.LiczbaHyrax)
                {
                    ZatrzymajGre();
                    int wynikCzas = UstawieniaGry.LimitCzasu - pozostalyCzas;

                    // Zapis do pliku tekstowego na dysku
                    string wpis = "Złapano Hyraxy! Czas: " + wynikCzas + "s (Plansza " + UstawieniaGry.X + "x" + UstawieniaGry.Y + ")" + Environment.NewLine;
                    File.AppendAllText("wyniki.txt", wpis);

                    MessageBox.Show("Sukces! Złapano Hyraxy w czasie: " + wynikCzas + "s\nTwój wynik został zapisany do tabeli!");
                    PowrotDoMenu();
                }
            }
            else if (btn.Tag.ToString() == "Szop")
            {
                punkty--;
                btn.Enabled = false;
            }
            else if (btn.Tag.ToString() == "Krokodyl")
            {
                ZatrzymajGre();
                MessageBox.Show("Krokodyl Cię zjadł! Przegrana.");
                PowrotDoMenu();
            }
        }

        private void ZatrzymajGre()
        {
            timerGlowny.Stop();
            timerZnikacz.Stop();
            timerSekundy.Stop();
        }

        private void PowrotDoMenu()
        {
            this.Close();
            foreach (Form f in Application.OpenForms)
            {
                if (f is Form1)
                {
                    f.Show();
                    break;
                }
            }
        }
    }
}