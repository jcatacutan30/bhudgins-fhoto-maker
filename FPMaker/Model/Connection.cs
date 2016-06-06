using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace FPMaker.Model
{
    class Connection
    {
        private MySqlConnection Connect;
        private MySqlCommand Command;
        public MySqlDataReader Reader { private set; get; }

        public Connection(string query)
        {
            Connect = new MySqlConnection("SERVER="+ Properties.Settings.Default.DatabaseHost
                + ";DATABASE=" + Properties.Settings.Default.DatabaseName
                + ";UID=" + Properties.Settings.Default.DatabaseUsername
                + ";PASSWORD=" + Properties.Settings.Default.DatabasePassword);
            Connect.Open();

            Command = new MySqlCommand(query, Connect);
            Reader = Command.ExecuteReader();
        }

        public void Close()
        {
            Reader.Close();
            Reader.Dispose();
            Command.Dispose();
            Connect.Close();
            Connect.Dispose();
        }
    }
}
