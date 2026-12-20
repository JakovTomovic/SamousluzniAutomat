using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samousluzni_Automat
{
    public class Artikal
    {
        public int Id { get; private set; }
        public string Naziv { get; private set; }
        public DateTime RokTrajanja { get; private set; }
        public decimal Cena { get; set; }
        public DayOfWeek DanPopusta { get; set; }
        public int ProcenatPopusta { get; set; }
        public string Sifra { get; private set; }
        public Artikal(int id, string sifra, string naziv, DateTime rokTrajanja, decimal cena, DayOfWeek danPopusta, int procenatPopusta)
        {
            Id = id;
            Naziv = naziv;
            Sifra = sifra;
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
            decimal cena = Cena;
            if (datum.DayOfWeek == DanPopusta)
                cena = Cena - Cena * ProcenatPopusta / 100m;

            return Math.Round(cena / 5m, MidpointRounding.AwayFromZero) * 5m;
        }
        public bool JeIstekao()
        {
            return RokTrajanja.Date < DateTime.Today;
        }
        public override string ToString()
        {
            return Naziv + " - " + VratiCenu() + " din (rok: " + RokTrajanja.ToString("dd.MM.yyyy") + ")";
        }
        public Artikal Kopiraj()
        {
            return new Artikal(Id, Sifra, Naziv, RokTrajanja, Cena, DanPopusta, ProcenatPopusta);
        }
    }
}
