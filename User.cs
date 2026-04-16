using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bejelentkezes.Models
{
    internal class User
    {
        public int Id { get; set; }
        public string userName { get; set; }
        public string password { get; set; }

        public User(MySqlDataReader dataReader)
        {
            Id = Convert.ToInt32(dataReader["id"]);
            userName = Convert.ToString(dataReader["felhasznalo"]);
            password = Convert.ToString(dataReader["jelszo"]);
        }
    }
}
