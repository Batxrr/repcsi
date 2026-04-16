using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Bejelentkezes.Models;
//MySql.Data 

namespace Bejelentkezes.Database
{
    internal class DataContext
    {
        private string _server;
        private string _port;
        private string _database;
        private string _username;
        private string _password;

        public MySqlConnection Connection { get; }
        //Ezen keresztül tudunk kommunikálni az adatbázissal

        private List<User> users = new List<User>();

        public DataContext()
        {
            _server = "localhost";
            _port = "3307";
            _database = "repulogep_db"; //Az adatbázis neve
            _username = "root";
            _password = "";

            var connectionString = $"server={_server};port={_port};" +
                $"database={_database};username={_username};" +
                $"password={_password}";

            Connection = new MySqlConnection(connectionString);
            //SQL parancs: SELECT * FROM user
            users = ExecuteQuery("SELECT * FROM felhasznalok");

        }

        public List<User> ExecuteQuery(string query)
        {
            var res = new List<User>();
            try
            {
                Connection.Open(); //Megnyitjuk az adatbázis kapcsolat
                MySqlCommand cmd = new MySqlCommand(query, Connection); 
                //Létrehozuk egy parancsot a megadott SQL lekérdezés alapján

                MySqlDataReader dataReader = cmd.ExecuteReader();
                //Lefutattjuk a lekérdezést, és kapunk egy eredményt
                while (dataReader.Read()) 
                {
                    res.Add(new User(dataReader));
                }
                dataReader.Close();
                Connection.Close(); //Bezárjuk az adatbázis kapcsolat
            }
            catch(MySqlException ex) //Ha hiba történik a MySql-nél
            {
                Console.WriteLine(ex.Message);
            }
            return res;
        }

        public bool Bejelentkezes(string felh, string jel)
        {
            return users.Any(u => u.userName == felh && u.password == jel);
        }


    }
}
