using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using MySql.Data.MySqlClient;
using Bejelentkezes.Models;

namespace Bejelentkezes.Database
{
    internal class DataContxt
    {
        private string _server;
        private string _port;
        private string _database;
        private string _username;
        private string _password;

      
        
        public MySqlConnection Connection { get; }
        private List<User> users = new List<User>();
        public DataContxt()
        {
            _server = "localhost";
            _port = "3307";
            _database = "userwpf";//adatbazis neve
            _username = "root";
            _password = "";
            var connectionString = $"server={_server};port={_port};database={_database};username={_username};password={_password}";

            Connection = new MySqlConnection(connectionString);
        
        }
    }
    
}
