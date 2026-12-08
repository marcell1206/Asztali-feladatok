using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace NagyTavak.CLI.DTO
{
    internal class To
    {
        private int id;
        private string nev;
        private string megye;
        private decimal terulet;
        private decimal maxMelyseg;
        private string tipus;

        public int Id { get { return id; } set { id = value; } }
        public string Nev { get { return nev; } set { nev = value; } }
        public string Megye { get { return megye; } set { megye = value; } }
        public decimal Terulet { get { return terulet; } set { terulet = value; } }
        public decimal MaxMelyseg { get { return maxMelyseg; } set { maxMelyseg = value; } }
        public string Tipus { get { return tipus; } set { tipus = value; } }

        public To(int id, string nev, string megye, decimal terulet, decimal maxMelyseg, string tipus) 
        {
            this.id = id;
            this.nev = nev;
            this.megye = megye;
            this.terulet = terulet;
            this.maxMelyseg = maxMelyseg;
            this.tipus = tipus;
        }
    }
}
