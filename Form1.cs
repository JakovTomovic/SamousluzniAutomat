using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Samousluzni_Automat
{
    public partial class Form1 : Form
    {
        private Automat automat;

        //Dimenzije:
        private Rectangle telo = new Rectangle(20, 20, 412, 580);
        private Rectangle vitrina = new Rectangle(40, 60, 296, 400);
        private Rectangle displej = new Rectangle(348, 60, 72, 40);
        private Rectangle otvorZaNovac = new Rectangle(348, 130, 72, 18);
        private Rectangle dugmeKusur = new Rectangle(348, 180, 72, 40);
        private Rectangle izlazArtikal = new Rectangle(40, 480, 296, 100);
        private Rectangle izlazKusur = new Rectangle(348, 480, 72, 100);
        private Font fontSrednji = new Font("Segoe UI", 10, FontStyle.Bold);
        private Font fontDispleja = new Font("Consolas", 14, FontStyle.Bold);
        private Font fontMali = new Font("Segoe UI", 8);
        private StringFormat centar = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        public Form1()
        {
            InitializeComponent();

            ClientSize = new Size(800, 650);
            DoubleBuffered = true;
            Text = "Samousluzni automat";

            automat = new Automat(4, 4);
            NapuniAutomat();
            UcitajSlike();
        }

        private Rectangle Celija(int polica, int pozicija)
        {
            int sirina = vitrina.Width / automat.BrojPozicija;
            int visina = vitrina.Height / automat.BrojPolica;
            return new Rectangle(vitrina.X + (pozicija - 1) * sirina, vitrina.Y + (polica - 1) * visina, sirina, visina);
        }

        //Slike:
        private Dictionary<int, Image> slike = new Dictionary<int, Image>();
        private void UcitajSlike()
        {
            slike[1] = Properties.Resources.rosa;
            slike[2] = Properties.Resources.smoki;
            slike[3] = Properties.Resources.cips;
            slike[4] = Properties.Resources.kola;
            slike[5] = Properties.Resources.fanta;
            slike[6] = Properties.Resources.bananica;
            slike[7] = Properties.Resources.grisine;
        }

        //Artikli u automatu:
        private void NapuniAutomat()
        {
            DayOfWeek danas = DateTime.Today.DayOfWeek;
            DayOfWeek sutra = (DayOfWeek)(((int)danas + 1) % 7);
            DayOfWeek prekosutra = (DayOfWeek)(((int)danas + 2) % 7);


            Artikal rosa = new Artikal(1, "Rosa", DateTime.Today.AddMonths(3), 100, danas, 20);
            Artikal smoki = new Artikal(2, "Smoki", DateTime.Today.AddMonths(4), 50, sutra, 10);
            Artikal cips = new Artikal(3, "Cips", DateTime.Today.AddMonths(2), 120, sutra, 0);
            Artikal kola = new Artikal(4, "Coca cola", DateTime.Today.AddMonths(5), 110, sutra, 10);
            Artikal fanta = new Artikal(5, "Fanta", DateTime.Today.AddMonths(6), 80, sutra, 10);
            Artikal bananica = new Artikal(6, "Krem banana", DateTime.Today.AddMonths(3), 30, sutra, 0);
            Artikal grisine = new Artikal(7, "Grisine", DateTime.Today.AddMonths(1), 90, prekosutra, 30);

            for (int i = 0; i < 5; i++) automat.StaviArtikal(grisine, 1, 1);
            for (int i = 0; i < 5; i++) automat.StaviArtikal(smoki, 1, 2);
            for (int i = 0; i < 4; i++) automat.StaviArtikal(cips, 1, 3);
            for (int i = 0; i < 6; i++) automat.StaviArtikal(rosa, 1, 4);
            for (int i = 0; i < 6; i++) automat.StaviArtikal(kola, 2, 1);
            for (int i = 0; i < 3; i++) automat.StaviArtikal(fanta, 2, 2);
            for (int i = 0; i < 5; i++) automat.StaviArtikal(bananica, 2, 3);
            for (int i = 0; i < 3; i++) automat.StaviArtikal(rosa, 2, 4);
            for (int i = 0; i < 2; i++) automat.StaviArtikal(grisine, 3, 1);
            for (int i = 0; i < 5; i++) automat.StaviArtikal(rosa, 3, 2);
            for (int i = 0; i < 6; i++) automat.StaviArtikal(rosa, 4, 1);
            
        }

        private void CrtajSliku(Graphics g, Image slika, Rectangle okvir)
        {
            float skala = Math.Min((float)okvir.Width / slika.Width,
                                   (float)okvir.Height / slika.Height);
            int sirina = (int)(slika.Width * skala);
            int visina = (int)(slika.Height * skala);
            g.DrawImage(slika,
                        okvir.X + (okvir.Width - sirina) / 2,
                        okvir.Y + (okvir.Height - visina) / 2,
                        sirina, visina);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            g.FillRectangle(Brushes.DarkSlateGray, telo);
            g.FillRectangle(Brushes.AliceBlue, vitrina);

            for (int p = 1; p <= automat.BrojPolica; p++)
            {
                for (int q = 1; q <= automat.BrojPozicija; q++)
                {
                    Rectangle c = Celija(p, q);
                    Artikal a = automat.PrviArtikal(p, q);

                    if (a != null)
                    {
                        Rectangle r = new Rectangle(c.X + 8, c.Y + 8, c.Width - 16, c.Height - 38);
                        CrtajSliku(g, slike[a.Id], r);

                        g.DrawString(a.VratiCenu() + " din", fontMali, Brushes.Black, c.X + 6, c.Bottom - 26);
                        g.DrawString("x" + automat.KolicinaNa(p, q), fontMali, Brushes.DimGray, c.X + 6, c.Bottom - 14);
                    }
                    else
                    {
                        g.DrawString("prazno", fontMali, Brushes.Gray, c, centar);
                    }

                    g.DrawRectangle(Pens.Gray, c);
                }
            }

            g.DrawString("KREDIT", fontMali, Brushes.White, displej.X + 14, displej.Y - 16);
            g.FillRectangle(Brushes.Black, displej);
            g.DrawString(automat.Kredit.ToString(), fontDispleja, Brushes.LimeGreen, displej, centar);

            g.DrawString("NOVAC", fontMali, Brushes.White, otvorZaNovac.X + 16, otvorZaNovac.Y - 16);
            g.FillRectangle(Brushes.Black, otvorZaNovac);
            g.DrawRectangle(Pens.Silver, otvorZaNovac);

            g.FillRectangle(Brushes.Orange, dugmeKusur);
            g.DrawRectangle(Pens.Black, dugmeKusur);
            g.DrawString("KUSUR", fontSrednji, Brushes.Black, dugmeKusur, centar);

            g.FillRectangle(Brushes.Black, izlazArtikal);
            g.DrawString("Izlaz za artikle", fontMali, Brushes.White, izlazArtikal.X + 4, izlazArtikal.Y + 2);

            g.FillRectangle(Brushes.Black, izlazKusur);
            g.DrawString("Kusur", fontMali, Brushes.White, izlazKusur.X + 4, izlazKusur.Y + 2);
        }
    }
}
