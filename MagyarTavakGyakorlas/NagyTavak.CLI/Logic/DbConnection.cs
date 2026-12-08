using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using NagyTavak.CLI.DTO;

namespace NagyTavak.CLI.Logic
{
    internal class DbConnection
    {
        public static void DbInsert(List<To> tavak, List<Meres> meresek)
        {
            string connectionString = @"Server=localhost;Port=3307;Database=NagyTavak;UserId=root;Password=;";

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string toquery = "INSERT IGNORE INTO tavak (id, nev, megye, terulet, max_melyseg, tipus) VALUES (@id, @nev, @megye, @terulet, @maxmelyseg, @tipus);";
                string meresquery = "INSERT IGNORE INTO meresek (id, to_id, datum, homerseklet, ph, atlatszosag) VALUES (@id, @toid, @datum, @homerseklet, @ph, @atlatszosag);";

                foreach (To to in tavak)
                {
                    using (var cmd = new MySqlCommand(toquery, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", to.Id);
                        cmd.Parameters.AddWithValue("@nev", to.Nev);
                        cmd.Parameters.AddWithValue("@megye", to.Megye);
                        cmd.Parameters.AddWithValue("@terulet", to.Terulet);
                        cmd.Parameters.AddWithValue("@maxmelyseg", to.MaxMelyseg);
                        cmd.Parameters.AddWithValue("@tipus", to.Tipus);
                        cmd.ExecuteNonQuery();
                    }
                }

                foreach (Meres meres in meresek)
                {
                    using (var cmd = new MySqlCommand(meresquery, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", meres.Id);
                        cmd.Parameters.AddWithValue("@toid", meres.Toid);
                        cmd.Parameters.AddWithValue("@datum", meres.Datum);
                        cmd.Parameters.AddWithValue("@homerseklet", meres.Homerseklet);
                        cmd.Parameters.AddWithValue("@ph", meres.Ph);
                        cmd.Parameters.AddWithValue("@atlatszosag", meres.Atlatszosag);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
