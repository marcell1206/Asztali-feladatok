using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Projektfeladat.DTO;

namespace Projektfeladat.Logic
{
    public class DbManager
    {
        public static void DbCreate()
        {
            string connectionString = @"server=localhost;Port=3307;Database=eco_data;user=root;";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                var cmd = connection.CreateCommand();

                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS `ecoData` (id INT PRIMARY KEY AUTO_INCREMENT, year INT, country VARCHAR(50), gdp_growth DECIMAL, inflation DECIMAL);";
                cmd.ExecuteNonQuery();

                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS `demoData` (id INT PRIMARY KEY AUTO_INCREMENT, ecoData_id INT, population INT, FOREIGN KEY (ecoData_id) REFERENCES ecoData(id);";
                cmd.ExecuteNonQuery();
            }
        }

        public static void DbInsert(List<economicsData> Economics_Data, List<demographicsData> Demographics_Data)
        {
            string connectionString = @"Server=localhost;Port=3307;Database=eco_data;UserID=root;Password=;";
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                foreach (var data in Economics_Data)
                {
                    string query = @"INSERT INTO ecoData (year, country, gdp_growth, inflation) VALUES (@Year, @Country, @Gdp_growth, @Inflation);";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Paramaters.AddWithValue(@"Year", data.Year);
                        cmd.Parameters.AddWithValue(@"Gdp_growth", data.Gdp_growth);
                        cmd.Parameters.AddWithValue(@"Inflation", data.Inflation);

                        cmd.ExecuteNonQuery();
                    }
                }

                foreach (var data in Demographics_Data)
                {
                    string query = @"INSERT INTO demoData (population) VALUES (@Population);";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue(@"Population", data.Population);

                        cmd.ExecuteNonQuery();
                    }
                }

                foreach (var data in Economics_Data)
                {
                    string query = @"INSERT INTO countries (year, country) VALUES (@Year, @Country);";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue(@"Year", data.Year);
                        cmd.Parameters.AddWithValue(@"Country", data.Country);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
