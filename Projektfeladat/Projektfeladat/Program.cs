using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Projektfeladat.DTO;
using Projektfeladat.Logic;

namespace Projektfeladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<economicsData> Economics_Data = new List<economicsData>();
            List<demographicsData> Demographics_Data = new List<demographicsData>();

            csvReader.ReadCsv(@"data/eu_economics_data.csv", Economics_Data);
            Console.WriteLine("Economics Data: ");
            foreach (var item in Economics_Data)
            {
                Console.WriteLine(item.Year.ToString() + " " + item.Country + " " + item.Gdp_growth + " " + item.Inflation);
            }

            csvReader.ReadCsv2(@"data/eu_demographic_data.csv",Demographics_Data);
            Console.WriteLine("\n" + "\n" + "Demographics Data: ");
            foreach (var item in Demographics_Data)
            {
                Console.WriteLine(item.Year.ToString() + " " + item.Country + " " + item.Population);
            }

            DbManager.DbCreate();
            DbManager.DbInsert(Economics_Data, Demographics_Data);
        }
    }
}
