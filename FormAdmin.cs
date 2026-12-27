using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Samousluzni_Automat
{
    public partial class FormAdmin : Form
    {
        private Automat automat;

        public FormAdmin(Automat automat)
        {
            InitializeComponent();
            this.automat = automat;

            InicijalizujListe();
        }

        private void InicijalizujListe()
        {
            var dani = new[]
            {
                new { Dan = DayOfWeek.Monday, Naziv = "Ponedeljak" },
                new { Dan = DayOfWeek.Tuesday, Naziv = "Utorak" },
                new { Dan = DayOfWeek.Wednesday, Naziv = "Sreda" },
                new { Dan = DayOfWeek.Thursday, Naziv = "Četvrtak" },
                new { Dan = DayOfWeek.Friday, Naziv = "Petak" },
                new { Dan = DayOfWeek.Saturday, Naziv = "Subota" },
                new { Dan = DayOfWeek.Sunday, Naziv = "Nedelja" }
            };

            cmbDanPopusta.DisplayMember = "Naziv";
            cmbDanPopusta.ValueMember = "Dan";
            cmbDanPopusta.DataSource = dani;

            cmbApoen.Items.Clear();
            cmbApoen.Items.AddRange(new object[] { 200, 100, 50, 20, 10, 5 });
            cmbApoen.SelectedIndex = 0;

            OsveziListuArtikala();
            OsveziStanjeKase();
        }
        private void OsveziStanjeKase()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Trenutno u kasi:");

            int ukupno = 0;
            foreach (int apoen in Kasa.Apoeni)
            {
                int komada = automat.KolicinaNovcanica(apoen);
                sb.AppendLine($"{apoen} din: {komada} kom");
                ukupno += apoen * komada;
            }

            sb.AppendLine($"Ukupno: {ukupno} din");
            lblStanjeKase.Text = sb.ToString();
        }

        private void OsveziListuArtikala()
        {
            int prethodniIndex = cmbArtikli.SelectedIndex;
            cmbArtikli.Items.Clear();

            for (int p = 1; p <= automat.BrojPolica; p++)
            {
                for (int q = 1; q <= automat.BrojPozicija; q++)
                {
                    Artikal a = automat.PrviArtikal(p, q);
                    if (a != null)
                    {
                        cmbArtikli.Items.Add($"{p}-{q} | {a.Naziv}");
                    }
                }
            }

            if (cmbArtikli.Items.Count > 0)
            {
                cmbArtikli.SelectedIndex = (prethodniIndex >= 0 && prethodniIndex < cmbArtikli.Items.Count)
                    ? prethodniIndex
                    : 0;
            }
        }

        private void cmbArtikli_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbArtikli.SelectedItem == null) return;

            string tekst = cmbArtikli.SelectedItem.ToString();
            int polica = int.Parse(tekst[0].ToString());
            int pozicija = int.Parse(tekst[2].ToString());

            Artikal a = automat.PrviArtikal(polica, pozicija);
            if (a != null)
            {
                txtCena.Text = a.Cena.ToString();
                txtPopust.Text = a.ProcenatPopusta.ToString();
                cmbDanPopusta.SelectedValue = a.DanPopusta;
                lblTrenutnaKolicina.Text = $"Trenutno na stanju: {automat.KolicinaNa(polica, pozicija)} / {Automat.MaxPoPoziciji}";
                txtDodajKolicinu.Text = "0";
            }
        }

        private void btnSacuvajArtikal_Click(object sender, EventArgs e)
        {
            if (cmbArtikli.SelectedItem == null) return;

            if (!decimal.TryParse(txtCena.Text, out decimal novaCena) || novaCena <= 0 ||
                !int.TryParse(txtPopust.Text, out int noviPopust) || noviPopust < 0 || noviPopust > 100 ||
                !int.TryParse(txtDodajKolicinu.Text, out int promenaKolicine))
            {
                MessageBox.Show("Proverite unete brojeve za cenu, popust (0-100) i količinu.");
                return;
            }

            string tekst = cmbArtikli.SelectedItem.ToString();
            int polica = int.Parse(tekst[0].ToString());
            int pozicija = int.Parse(tekst[2].ToString());

            Artikal a = automat.PrviArtikal(polica, pozicija);
            if (a != null)
            {
                DayOfWeek noviDan = (DayOfWeek)cmbDanPopusta.SelectedValue;
                automat.IzmeniArtikleNaPoziciji(polica, pozicija, novaCena, noviPopust, noviDan);

                string porukaKolicine = "Količina nije menjana.";

                if (promenaKolicine > 0)
                {
                    int dodato = 0;
                    for (int i = 0; i < promenaKolicine; i++)
                    {
                        string rezultat = automat.StaviArtikal(a, polica, pozicija);
                        if (rezultat == "Pozicija je puna")
                            break;
                        dodato++;
                    }
                    porukaKolicine = $"Dodato komada: {dodato}.";
                }
                else if (promenaKolicine < 0)
                {
                    porukaKolicine = automat.IzvadiArtikal(polica, pozicija, -promenaKolicine);
                }

                int preostalo = automat.KolicinaNa(polica, pozicija);
                if (preostalo == 0)
                {
                    OsveziListuArtikala();
                    if (cmbArtikli.Items.Count == 0)
                    {
                        lblTrenutnaKolicina.Text = $"Trenutno na stanju: 0 / {Automat.MaxPoPoziciji}";
                        txtCena.Text = "";
                        txtPopust.Text = "";
                    }
                }
                else
                {
                    lblTrenutnaKolicina.Text = $"Trenutno na stanju: {preostalo} / {Automat.MaxPoPoziciji}";
                }

                txtDodajKolicinu.Text = "0";
                MessageBox.Show($"Sačuvano! {porukaKolicine}");
            }
        }
        private void btnDodajNovac_Click(object sender, EventArgs e)
        {
            if (cmbApoen.SelectedItem == null) return;

            if (!int.TryParse(txtKolicinaNovca.Text, out int kolicina) || kolicina <= 0)
            {
                MessageBox.Show("Unesite ispravnu količinu novčanica/kovanica.");
                return;
            }

            int apoen = (int)cmbApoen.SelectedItem;
            if (automat.StaviNovac(apoen, kolicina))
            {
                OsveziStanjeKase();
                MessageBox.Show($"U kasu je dodato {kolicina} x {apoen} din.");
            }
            else
            {
                MessageBox.Show("Greška pri dodavanju novca u kasu.");
            }
        }

        private void button1_Click(object sender, EventArgs e) 
        {

        }

        private void btnIzvadiNovac_Click(object sender, EventArgs e)
        {
            if (cmbApoen.SelectedItem == null) return;

            if (!int.TryParse(txtKolicinaNovca.Text, out int kolicina) || kolicina <= 0)
            {
                MessageBox.Show("Unesite ispravnu količinu novčanica/kovanica.");
                return;
            }

            int apoen = (int)cmbApoen.SelectedItem;
            if (automat.IzvadiNovac(apoen, kolicina))
            {
                OsveziStanjeKase();
                MessageBox.Show($"Iz kase je izvađeno {kolicina} x {apoen} din.");
            }
            else
            {
                int trenutno = automat.KolicinaNovcanica(apoen);
                MessageBox.Show($"Nema dovoljno novčanica od {apoen} din u kasi (trenutno: {trenutno} kom).");
            }
        }
    }
}
