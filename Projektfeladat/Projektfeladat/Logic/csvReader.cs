using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Projektfeladat.DTO;

namespace Projektfeladat.Logic
{
    public class csvReader
    {
       
        public static void ReadCsv(string path, List<economicsData> Economics_Data)
        {
            using (var sr = new StreamReader(path))
            {
                string header = sr.ReadLine();

                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] rowData = line.Split(',');
                    var Data = new economicsData();

                    Data.Year = int.Parse(rowData[0]);
                    Data.Country = rowData[1];
                    Data.Gdp_growth = decimal.Parse(rowData[2], CultureInfo.InvariantCulture);
                    Data.Inflation = decimal.Parse(rowData[3], CultureInfo.InvariantCulture);

                    Economics_Data.Add(Data);
                }
            }
        }

        public static void ReadCsv2(string path, List<demographicsData> Demographics_Data)
        {
            using (var sr = new StreamReader(path))
            {
                string header = sr.ReadLine();

                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] rowData = line.Split(',');
                    var Data = new demographicsData();

                    Data.Year = int.Parse(rowData[0]);
                    Data.Country = rowData[1];
                    Data.Population = int.Parse(rowData[2]);

                    Demographics_Data.Add(Data);
                }
            }
        }
    }
}
