using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projektfeladat.DTO
{
    public class demographicsData
    {
        private int year;
        private string country;
        private int population;

        public int Year
        {
            get { return year; }
            set { year = value; }
        }
        public string Country
        {
            get { return country; }
            set { country = value; }
        }
        public int Population
        {
            get { return population; }
            set { population = value; }
        }

        public demographicsData(int year, string country, int population)
        {
            this.Year = year;
            this.Country = country;
            this.Population = population;
        }

        public demographicsData()
        {
        }
    }
}
