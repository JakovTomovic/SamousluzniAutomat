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

        public Form1()
        {
            InitializeComponent();

            PostaviProvidnoDugme(btn200, pb200);
            PostaviProvidnoDugme(btn100, pb100);
            PostaviProvidnoDugme(btn50, pb50);   
            PostaviProvidnoDugme(btn20, pb20);
            PostaviProvidnoDugme(btn10, pb10);  
            PostaviProvidnoDugme(btn5, pb5);     

            ClientSize = new Size(800, 780);
            DoubleBuffered = true;
            Text = "Samousluzni automat";

            automat = new Automat(4, 4);
            NapuniAutomat();
            UcitajSlike();

            InicijalizujVitrinu();
            OsveziPrikaz();
        }

        private void PostaviProvidnoDugme(Button btn, PictureBox pb)
        {
            Point pozicijaNaSlici = pb.PointToClient(btn.Parent.PointToScreen(btn.Location));
            btn.Parent = pb;
            btn.Location = pozicijaNaSlici;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, Color.White);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, Color.White);
        }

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
        private string unetaSifra = "";
        private PictureBox[,] poljaSlike;
        private Label[,] poljaTekst;

        private Panel pnlTeloAutomata;
        private Panel pnlVitrina;
        private Panel pnlKontrolnaTabla;
        private Label lblKreditNaslov;
        public Label lblKreditIznos; 
        private Panel pnlIzlazArtikla;
        private Panel pnlIzlazKusura;

        private void InicijalizujVitrinu()
        {
            poljaSlike = new PictureBox[automat.BrojPolica, automat.BrojPozicija];
            poljaTekst = new Label[automat.BrojPolica, automat.BrojPozicija];

            int pocetniX = 35, pocetniY = 35;
            int razmakX = 100;
            int razmakY = 140;

            for (int p = 1; p <= automat.BrojPolica; p++)
            {
                for (int q = 1; q <= automat.BrojPozicija; q++)
                {
                    PictureBox pb = new PictureBox
                    {
                        Width = 70,
                        Height = 75,
                        Left = pocetniX + (q - 1) * razmakX,
                        Top = pocetniY + (p - 1) * razmakY,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BackColor = Color.White,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    Label lbl = new Label
                    {
                        Width = 90,
                        Height = 50,
                        Left = pb.Left - 10,
                        Top = pb.Bottom + 2,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        TextAlign = ContentAlignment.TopCenter,
                        BackColor = panel2.BackColor
                    };

                    poljaSlike[p - 1, q - 1] = pb;
                    poljaTekst[p - 1, q - 1] = lbl;

                    this.Controls.Add(pb);
                    this.Controls.Add(lbl);

                    pb.BringToFront();
                    lbl.BringToFront();
                }
            }
        }

        private void OsveziPrikaz()
        {
            for (int p = 1; p <= automat.BrojPolica; p++)
            {
                for (int q = 1; q <= automat.BrojPozicija; q++)
                {
                    Artikal a = automat.PrviArtikal(p, q);
                    if (a != null)
                    {
                        poljaSlike[p - 1, q - 1].Image = slike[a.Id];
                        poljaTekst[p - 1, q - 1].Text = $"Šifra: {p}{q}\n{a.VratiCenu()} din\nKol: {automat.KolicinaNa(p, q)}";
                    }
                    else
                    {
                        poljaSlike[p - 1, q - 1].Image = null;
                        poljaTekst[p - 1, q - 1].Text = "Prazno";
                    }
                }
            }

            if (lblKreditIznos != null)
            {
                lblKreditIznos.Text = automat.Kredit.ToString();
            }

            lblKredit.Text = automat.Kredit + " din";
        }
        private void NapuniAutomat()
        {
            DayOfWeek danas = DateTime.Today.DayOfWeek;
            DayOfWeek sutra = (DayOfWeek)(((int)danas + 1) % 7);
            DayOfWeek prekosutra = (DayOfWeek)(((int)danas + 2) % 7);

            Artikal rosa = new Artikal(1, "11", "Rosa", DateTime.Today.AddMonths(3), 100, danas, 20);
            Artikal smoki = new Artikal(2, "22", "Smoki", DateTime.Today.AddMonths(4), 50, sutra, 10);
            Artikal cips = new Artikal(3, "33", "Cips", DateTime.Today.AddMonths(2), 120, sutra, 0);
            Artikal kola = new Artikal(4, "44", "Coca cola", DateTime.Today.AddMonths(5), 110, sutra, 10);
            Artikal fanta = new Artikal(5, "55", "Fanta", DateTime.Today.AddMonths(6), 80, sutra, 10);
            Artikal bananica = new Artikal(6, "66", "Krem banana", DateTime.Today.AddMonths(3), 30, sutra, 0);
            Artikal grisine = new Artikal(7, "77", "Grisine", DateTime.Today.AddMonths(1), 90, prekosutra, 30);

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

            foreach (int apoen in Kasa.Apoeni)
            {
                automat.StaviNovac(apoen, 5);
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void btnObrisi_Click(object sender, EventArgs e)
        {
            unetaSifra = "";
            lblSifra.Text = "";
        }

        private void TasterBroj_click(object sender, EventArgs e)
        {
            if (unetaSifra.Length < 2)
            {
                Button kliknutiTaster = (Button)sender;
                unetaSifra += kliknutiTaster.Text;
                lblSifra.Text = unetaSifra;
            }
        }

        private void btnKupi_Click_1(object sender, EventArgs e)
        {
            if (unetaSifra.Length != 2)
            {
                lblPoruka.Text = "Unesite ispravnu poziciju (2 cifre).";
                return;
            }

            // Rastavljamo string "12" na brojeve 1 i 2
            int polica = int.Parse(unetaSifra[0].ToString());
            int pozicija = int.Parse(unetaSifra[1].ToString());

            // Pozivamo novu metodu koja prima dva int parametra
            lblPoruka.Text = automat.KupiArtikal(polica, pozicija);

            unetaSifra = "";
            lblSifra.Text = "";
            OsveziPrikaz();
        }

        private void btnKusur_Click_1(object sender, EventArgs e)
        {
            lblPoruka.Text = automat.UzmiKusur();
            OsveziPrikaz();
        }

        private void Novcanica_Click(object sender, EventArgs e)
        {

        }

        private void Novac_click(object sender, EventArgs e)
        {
            Control kliknutiNovac = (Control)sender;

            if (kliknutiNovac.Tag == null) return;

            int apoen = int.Parse(kliknutiNovac.Tag.ToString());

            lblPoruka.Text = automat.UbaciNovcanicu(apoen);
            OsveziPrikaz();
        }

        private void pbNovac(object sender, EventArgs e)
        {

        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            FormAdmin adminForma = new FormAdmin(automat);
            adminForma.ShowDialog(); 
            OsveziPrikaz();
        }
    }
}
