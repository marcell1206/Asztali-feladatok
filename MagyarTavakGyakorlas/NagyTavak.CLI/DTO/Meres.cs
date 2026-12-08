using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NagyTavak.CLI.DTO
{
    internal class Meres
    {
        private int id;
        private int toid;
        private DateTime datum;
        private decimal homerseklet;
        private decimal ph;
        private int atlatszosag;

        public int Id { get { return id; } set { id = value; } }
        public int Toid { get { return toid; } set { toid = value; } }
        public DateTime Datum { get { return datum; } set { datum = value; } }
        public decimal Homerseklet { get { return homerseklet; } set { homerseklet = value; } }
        public decimal Ph { get { return ph; } set { ph = value; } }
        public int Atlatszosag { get { return atlatszosag; } set { atlatszosag = value; } }

        public Meres(int id, int toid, DateTime datum, decimal homerseklet, decimal ph, int atlatszosag)
        {
            this.id = id;
            this.toid = toid;
            this.datum = datum;
            this.homerseklet = homerseklet;
            this.ph = ph;
            this.atlatszosag = atlatszosag;
        }
    }
}
