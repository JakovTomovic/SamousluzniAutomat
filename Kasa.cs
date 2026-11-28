using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samousluzni_Automat
{
    public class Kasa
    {
        public static readonly int[] Apoeni = { 100, 50, 20, 10, 5 };
        private Dictionary<int, int> stanje;
        public int Kredit { get; private set; }
        public Kasa()
        {
            stanje = new Dictionary<int, int>();
            foreach (int i in Apoeni)
                stanje[i] = 0;
            Kredit = 0;
        }
    }
}

