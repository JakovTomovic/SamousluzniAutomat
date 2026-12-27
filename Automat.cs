using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samousluzni_Automat
{
    public class Automat
    {
        private Queue<Artikal>[,] pozicije;
        private Kasa kasa;
        public int BrojPolica { get; private set; }
        public int BrojPozicija { get; private set; }
        public const int MaxPoPoziciji = 10;
        public int Kredit { get { return kasa.Kredit; } }

        public Automat(int brojPolica, int brojPozicija)
        {
            BrojPolica = brojPolica;
            BrojPozicija = brojPozicija;
            pozicije = new Queue<Artikal>[brojPolica, brojPozicija];
            for (int i = 0; i < brojPolica; i++)
                for (int j = 0; j < brojPozicija; j++)
                    pozicije[i, j] = new Queue<Artikal>();
            kasa = new Kasa();
        }

        private bool ValidnaPozicija(int polica, int pozicija)
        {
            return polica >= 1 && polica <= BrojPolica &&
                   pozicija >= 1 && pozicija <= BrojPozicija;
        }


        public bool StaviNovac(int apoen, int kolicina)
        {
            return kasa.PopuniKasu(apoen, kolicina);
        }

        public string StaviArtikal(Artikal artikal, int polica, int pozicija)
        {
            if (artikal == null)
                return "Neispravan artikal";

            if (!ValidnaPozicija(polica, pozicija))
                return "Ne postoji ta pozicija";

            Queue<Artikal> red = pozicije[polica - 1, pozicija - 1];

            if (red.Count >= MaxPoPoziciji)
                return "Pozicija je puna";

            red.Enqueue(artikal.Kopiraj());
            return "Stavljen artikal: " + artikal.Naziv;
        }

        public void IzmeniArtikleNaPoziciji(int polica, int pozicija, decimal novaCena, int noviPopust, DayOfWeek noviDan)
        {
            if (!ValidnaPozicija(polica, pozicija))
                return;

            foreach (Artikal artikal in pozicije[polica - 1, pozicija - 1])
            {
                artikal.Cena = novaCena;
                artikal.ProcenatPopusta = noviPopust;
                artikal.DanPopusta = noviDan;
            }
        }

        public string UbaciNovcanicu(int apoen)
        {
            return kasa.PrimiNovcanicu(apoen);
        }

        public string KupiArtikal(int polica, int pozicija)
        {
            if (!ValidnaPozicija(polica, pozicija))
                return "Nepostojeca pozicija na automatu.";

            Artikal a = PrviArtikal(polica, pozicija);

            if (a == null || KolicinaNa(polica, pozicija) == 0)
            {
                return "Zao nam je, taj artikal je potrosen.";
            }

            decimal cena = a.VratiCenu(); 

            if (kasa.UmanjiKredit((int)cena)) 
            {
                pozicije[polica - 1, pozicija - 1].Dequeue();
                return $"Uspesno ste kupili {a.Naziv}. Kredit: {Kredit}"; 
            }
            else
            {
                return $"Nemate dovoljno kredita. Kredit: {Kredit}, Cena artikla: {cena}"; 
            }
        }

        public string UzmiKusur()
        {
            return kasa.VratiKusur();
        }

        public int KolicinaNa(int polica, int pozicija)
        {
            if (!ValidnaPozicija(polica, pozicija))
                return 0;
            return pozicije[polica - 1, pozicija - 1].Count;
        }

        public string PrikaziStanje()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 1; i <= BrojPolica; i++)
            {
                sb.Append("Polica " + i + ": ");
                for (int j = 1; j <= BrojPozicija; j++)
                {
                    Queue<Artikal> red = pozicije[i - 1, j - 1];
                    if (red.Count == 0)
                        sb.Append("[prazno] ");
                    else
                        sb.Append("[" + red.Peek().Naziv + " x" + red.Count + "] ");
                }
                sb.AppendLine();
            }
            sb.Append("Kredit: " + Kredit);
            return sb.ToString();
        }

        public Artikal PrviArtikal(int polica, int pozicija)
        {
            if (!ValidnaPozicija(polica, pozicija))
                return null;

            Queue<Artikal> red = pozicije[polica - 1, pozicija - 1];

            while (red.Count > 0 && red.Peek().JeIstekao())
                red.Dequeue();

            return red.Count > 0 ? red.Peek() : null;
        }
        public int KolicinaNovcanica(int apoen)
        {
            return kasa.KolicinaNovcanica(apoen);
        }

        public string IzvadiArtikal(int polica, int pozicija, int kolicina)
        {
            if (!ValidnaPozicija(polica, pozicija))
                return "Ne postoji ta pozicija.";

            if (kolicina <= 0)
                return "Unesite ispravnu količinu za vađenje.";

            Queue<Artikal> red = pozicije[polica - 1, pozicija - 1];

            if (red.Count == 0)
                return "Pozicija je već prazna.";

            if (kolicina > red.Count)
                return $"Na stanju ima samo {red.Count} komada.";

            string naziv = red.Peek().Naziv;
            for (int i = 0; i < kolicina; i++)
                red.Dequeue();

            return $"Izvađeno {kolicina} x {naziv}.";
        }

        public bool IzvadiNovac(int apoen, int kolicina)
        {
            return kasa.IzvadiNovac(apoen, kolicina);
        }
    }
}