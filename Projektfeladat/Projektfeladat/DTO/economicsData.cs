using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projektfeladat.DTO
{
    public class economicsData
    {
        private int year;
        private string country;
        private decimal gdp_growth;
        private decimal inflation;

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
        public decimal Gdp_growth
        {
            get { return gdp_growth; }
            set { gdp_growth = value; }
        }
        public decimal Inflation
        {
            get { return inflation; }
            set { inflation = value; }
        }

        public economicsData(int year, string country, decimal gdp_growth, decimal inflation)
        {
            this.Year = year;
            this.Country = country;
            this.Gdp_growth = gdp_growth;
            this.Inflation = inflation;
        }

        public economicsData()
        {
        }
    }
}
