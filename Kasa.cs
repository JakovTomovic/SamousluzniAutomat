using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samousluzni_Automat
{
    public class Kasa
    {
        public static readonly int[] Apoeni = { 200, 100, 50, 20, 10, 5 };
        private Dictionary<int, int> stanje;
        public int Kredit { get; private set; }

        public Kasa()
        {
            stanje = new Dictionary<int, int>();
            foreach (int i in Apoeni)
                stanje[i] = 0;
            Kredit = 0;
        }

        public string PrimiNovcanicu(int apoen)
        {
            if (!stanje.ContainsKey(apoen))
                return "Nepostojeca novcanica, ubacite novac ponovo";

            stanje[apoen]++;
            Kredit += apoen;
            return "Kredit: " + Kredit;
        }

        public bool PopuniKasu(int apoen, int kolicina)
        {
            if (!stanje.ContainsKey(apoen) || kolicina < 0)
                return false;
            stanje[apoen] += kolicina;
            return true;
        }

        public bool UmanjiKredit(int iznos)
        {
            if (iznos > Kredit)
                return false;
            Kredit -= iznos;
            return true;
        }

        public int KolicinaNovcanica(int apoen)
        {
            if (stanje.ContainsKey(apoen))
                return stanje[apoen];
            else
                return 0;
        }

        public string VratiKusur()
        {
            if (Kredit == 0)
                return "Nema kusura za povracaj";

            if (Kredit % 5 != 0)
                return "Nema dovoljno novca u automatu za kusur. Kredit: " + Kredit;

            int cilj = Kredit / 5;
            int n = Apoeni.Length;
            const int INF = int.MaxValue / 2;
            int[][] dp = new int[n + 1][];
            int[][] izbor = new int[n + 1][];

            dp[0] = new int[cilj + 1];

            for (int s = 1; s <= cilj; s++)
                dp[0][s] = INF;

            for(int i = 0; i<n; i++)
            {
                int vrednost = Apoeni[i] / 5;
                int kolicina = stanje[Apoeni[i]];
                dp[i + 1] = new int[cilj + 1];
                izbor[i + 1] = new int[cilj + 1];

                for (int s = 0; s <= cilj; s++)
                {
                    dp[i + 1][s] = INF;

                    for (int k = 0; k <= kolicina && k * vrednost <= s; k++)
                    {
                        int prethodni = dp[i][s - k * vrednost];
                        if (prethodni < INF && prethodni + k < dp[i + 1][s])
                        {
                            dp[i + 1][s] = prethodni + k;
                            izbor[i + 1][s] = k;
                        }
                    }
                }
            }

            if (dp[n][cilj] >= INF)
                return "Nema dovoljno novca u automatu za kusur. Kredit: " + Kredit;

            var izdato = new Dictionary<int, int>();
            int ostalo = cilj;

            for (int i = n; i >= 1; i--)
            {
                int k = izbor[i][ostalo];
                if (k > 0)
                    izdato[Apoeni[i - 1]] = k;
                ostalo -= k * (Apoeni[i-1] / 5);
            }

            string poruka = "Kusur:";
            foreach (int apoen in Apoeni)
            {
                if (izdato.ContainsKey(apoen))
                {
                    stanje[apoen] -= izdato[apoen];
                    for (int i = 0; i < izdato[apoen]; i++)
                        poruka += " " + apoen;
                }
            }

            Kredit = 0;
            return poruka + "\nKredit: 0";
        }

        public bool IzvadiNovac(int apoen, int kolicina)
        {
            if (!stanje.ContainsKey(apoen) || kolicina <= 0)
                return false;

            if (stanje[apoen] < kolicina)
                return false;

            stanje[apoen] -= kolicina;
            return true;
        }
    }
}
