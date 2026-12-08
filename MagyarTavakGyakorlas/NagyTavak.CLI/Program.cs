using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NagyTavak.CLI.DTO;
using NagyTavak.CLI.Logic;

namespace NagyTavak.CLI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string tofile = "Data\\02_tavak.csv";
            string meresfile = "Data\\02_meresek.csv";

            List<To> tavak = new List<To>();
            List<Meres> meresek = new List<Meres>();

            var reader = new CsvReader();

            tavak = reader.ToReader(tofile);
            meresek = reader.MeresReader(meresfile);

            foreach (To to in tavak)
            {
                Console.WriteLine($"{to.Id}, {to.Nev}, {to.Megye}, {to.Terulet}, {to.MaxMelyseg}, {to.Tipus}");
            }
            Console.WriteLine("\n");

            foreach (Meres meres in meresek)
            {
                Console.WriteLine($"{meres.Id}, {meres.Toid}, {meres.Datum}, {meres.Homerseklet}, {meres.Ph}, {meres.Atlatszosag}");
            }

            DbConnection.DbInsert(tavak, meresek);

            DbSelect.Lekerdezesek();
        }
    }
}
