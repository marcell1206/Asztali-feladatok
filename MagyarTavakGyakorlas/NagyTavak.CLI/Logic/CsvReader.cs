using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NagyTavak.CLI.DTO;

namespace NagyTavak.CLI.Logic
{
    internal class CsvReader
    {
        public List<To> ToReader(string filename)
        {
            List<To> tavak = new List<To>();

            using (var sr = new StreamReader(filename))
            {
                string header = sr.ReadLine();

                int id;
                string nev;
                string megye;
                decimal terulet;
                decimal maxmelyseg;
                string tipus;

                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] rows = line.Split(';');

                    id = int.Parse(rows[0]);
                    nev = rows[1];
                    megye = rows[2];
                    terulet = decimal.Parse(rows[3], CultureInfo.InvariantCulture);
                    maxmelyseg = decimal.Parse(rows[4], CultureInfo.InvariantCulture);
                    tipus = rows[5];

                    To ujto = new To(id, nev, megye, terulet, maxmelyseg, tipus);
                    tavak.Add(ujto);
                }
                return tavak;
            }
        }

        public List<Meres> MeresReader(string filename)
        {
            List<Meres> meresek = new List<Meres>();

            using (var sr = new StreamReader(filename))
            {
                string header = sr.ReadLine();

                int id;
                int toid;
                DateTime datum;
                decimal homerseklet;
                decimal ph;
                int atlatszosag;

                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] rows = line.Split(';');

                    id = int.Parse(rows[0]);
                    toid = int.Parse(rows[1]);
                    datum = DateTime.Parse(rows[2]);
                    homerseklet = decimal.Parse(rows[3], CultureInfo.InvariantCulture);
                    ph = decimal.Parse(rows[4], CultureInfo.InvariantCulture);
                    atlatszosag = int.Parse(rows[5]);

                    Meres ujmeres = new Meres(id, toid, datum, homerseklet, ph, atlatszosag);
                    meresek.Add(ujmeres);
                }
                return meresek;
            }
        }
    }
}
