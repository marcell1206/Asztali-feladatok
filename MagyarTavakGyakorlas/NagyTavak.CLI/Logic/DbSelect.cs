using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace NagyTavak.CLI.Logic
{
    internal class DbSelect
    {
        public static void Lekerdezesek()
        {
            string connectionString = @"Server=localhost;Port=3307;Database=NagyTavak;UserId=root;Password=;";

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string tavakszama = "SELECT COUNT(*) FROM tavak;";
                string tavaktipusa = "SELECT tipus, COUNT(tipus) FROM tavak GROUP BY tipus;";
                string atlagoshomerseklet = "SELECT tavak.nev, ROUND(AVG(meresek.homerseklet),0) FROM tavak JOIN meresek ON meresek.to_id = tavak.id GROUP BY tavak.nev;";
                string legnagyobbto = "SELECT nev, ROUND(terulet, 0) FROM tavak ORDER BY terulet DESC LIMIT 1;";
                string toesmegye = "SELECT nev, megye FROM tavak WHERE terulet > 100;";

                using (var cmd = new MySqlCommand(tavakszama, connection))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int szam = reader.GetInt32(0);

                            Console.WriteLine($"\nTavak száma: {szam}");
                        }
                    }
                }

                using (var cmd = new MySqlCommand(tavaktipusa, connection))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\nTavak mennyisége típusonként: ");
                        while (reader.Read())
                        {
                            string tipus = reader.GetString(0);
                            int szama = reader.GetInt32(1);
                            Console.WriteLine($"{tipus}: {szama} db");
                        }
                    }
                }

                using (var cmd = new MySqlCommand(atlagoshomerseklet, connection))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\nTavak átlagos hőmérséklete: ");
                        while (reader.Read())
                        {
                            string to = reader.GetString(0);
                            int homerseklet = reader.GetInt32(1);
                            Console.WriteLine($"{to}: {homerseklet}°C");
                        }
                    }
                }

                using (var cmd = new MySqlCommand(legnagyobbto, connection))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nev = reader.GetString(0);
                            int terulet = reader.GetInt32(1);
                            Console.WriteLine($"\nA legnagyobb tó és területe (hektárban): \n{nev}: {terulet} h");
                        }
                    }
                }

                using (var cmd = new MySqlCommand(toesmegye, connection))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\nTavak és megyéi, amelyek nagyobbak, mint 100 hektár: ");
                        while (reader.Read())
                        {
                            string to = reader.GetString(0);
                            string megye = reader.GetString(1);
                            Console.WriteLine($"{to} ({megye})");
                        }
                    }
                }
            }
        }
    }
}
