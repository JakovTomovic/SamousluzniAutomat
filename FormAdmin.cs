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
            cmbDanPopusta.DataSource = Enum.GetValues(typeof(DayOfWeek));

            cmbApoen.Items.Clear();
            cmbApoen.Items.AddRange(new object[] { 200, 100, 50, 20, 10, 5 });
            cmbApoen.SelectedIndex = 0;

            OsveziListuArtikala();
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
                        cmbArtikli.Items.Add($"{p}-{q} | {a.Naziv} (Šifra: {a.Sifra})");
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
                cmbDanPopusta.SelectedItem = a.DanPopusta;
                lblTrenutnaKolicina.Text = $"Trenutno na stanju: {automat.KolicinaNa(polica, pozicija)} / {Automat.MaxPoPoziciji}";
                txtDodajKolicinu.Text = "0";
            }
        }

        private void btnSacuvajArtikal_Click(object sender, EventArgs e)
        {
            if (cmbArtikli.SelectedItem == null) return;

            if (!decimal.TryParse(txtCena.Text, out decimal novaCena) || novaCena <= 0 ||
                !int.TryParse(txtPopust.Text, out int noviPopust) || noviPopust < 0 || noviPopust > 100 ||
                !int.TryParse(txtDodajKolicinu.Text, out int zaDodavanje) || zaDodavanje < 0)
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
                a.Cena = novaCena;
                a.ProcenatPopusta = noviPopust;
                a.DanPopusta = (DayOfWeek)cmbDanPopusta.SelectedItem;

                int dodato = 0;
                for (int i = 0; i < zaDodavanje; i++)
                {
                    string rezultat = automat.StaviArtikal(a, polica, pozicija);
                    if (rezultat == "Pozicija je puna")
                        break;
                    dodato++;
                }

                lblTrenutnaKolicina.Text = $"Trenutno na stanju: {automat.KolicinaNa(polica, pozicija)} / {Automat.MaxPoPoziciji}";
                txtDodajKolicinu.Text = "0";
                MessageBox.Show($"Sačuvano! Dodato komada: {dodato}.");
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
                MessageBox.Show($"U kasu je dodato {kolicina} x {apoen} din.");
            }
            else
            {
                MessageBox.Show("Greška pri dodavanju novca u kasu.");
            }
        }
    }
}
