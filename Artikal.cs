using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samousluzni_Automat
{
    internal class Artikal
    {
        public class Artikal
        {
            public int Id { get; private set; }
            public string Naziv { get; private set; }
            public DateTime RokTrajanja { get; private set; }
            public decimal Cena { get; private set; }
            public DayOfWeek DanPopusta { get; private set; }
            public int ProcenatPopusta { get; private set; }
            public Artikal(int id, string naziv, DateTime rokTrajanja, decimal cena, DayOfWeek danPopusta, int procenatPopusta)
            {
                Id = id;
                Naziv = naziv;
                RokTrajanja = rokTrajanja;
                Cena = cena;
                DanPopusta = danPopusta;
                ProcenatPopusta = procenatPopusta;
            }
            public decimal VratiCenu()
            {
                return VratiCenu(DateTime.Today);
            }
            public decimal VratiCenu(DateTime datum)
            {
                if (datum.DayOfWeek == DanPopusta)
                    return Cena - Cena * ProcenatPopusta / 100;
                return Cena;
            }
            public bool JeIstekao()
            {
                return RokTrajanja.Date < DateTime.Today;
            }
            public override string ToString()
            {
                return Naziv + " - " + VratiCenu() + " din (rok: " + RokTrajanja.ToString("dd.MM.yyyy") + ")";
            }
        }
    }
}
