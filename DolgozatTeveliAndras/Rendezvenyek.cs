using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DolgozatTeveliAndras
{
    internal class Rendezvenyek
    {
        private int maxLetszam;

        public int MaxLetszam
        {
            get { return maxLetszam; }
            set { maxLetszam = value; }
        }
        private int resztvevokSzama;

        public int ResztvevokSzama
        {
            get { return resztvevokSzama; }
            set { resztvevokSzama = value; }
        }


        public DateTime Datum { get; set; }
        public string HelyszinCime { get; set; }
        public int Hossz { get; set; }
        public string Nev { get; set; }

        public Rendezvenyek(DateTime datum, string helyszinCime, int hossz, int maxLetszam, string nev, int resztvevokSzama)
        {
            datum = Datum;
            helyszinCime = "Budapest MVM Dome";
            hossz=Hossz;
            maxLetszam = MaxLetszam;
            nev = "Pamkutyakoncert";
            resztvevokSzama = ResztvevokSzama;
        }
        public string Rendezvenyinfo(string nev)
        {
            return($"Kedves {nev} a {Nev} {DateTime.Now-Datum} nap múlva lesz,");
        }
        public int RendezvenyHozzaad() 
        {
            return maxLetszam-resztvevokSzama;
        }
    }
}
