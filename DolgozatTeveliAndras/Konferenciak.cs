using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DolgozatTeveliAndras
{
    internal class Konferenciak : Rendezvenyek
    {
        private int mosdoSzunet;

        public int MOsdoSzunet
        {
            get { return mosdoSzunet; }
            set { mosdoSzunet = value; }
        }
        const int MOSDOSZUNETHOSSZ = 10;
        public string EloadokNeve { get; set; }
        public bool MosdoSzunet { get; set; }
        public string Tema { get; set; }



        public Konferenciak(DateTime datum, string helyszinCime, int hossz, int maxLetszam, string nev, int resztvevokSzama) : base(datum, helyszinCime, hossz, maxLetszam, nev, resztvevokSzama)
        {
        }
        public string eloadasokHossza()
        {
            return "";
        }
    }
}
