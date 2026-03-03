using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4COM3Project1.connect_database
{
    internal class Connection_db
    {
        public SqlConnection connectdb;
        public Connection_db()
        {
            //----uses Windows Authentication (no username/password required).
            string connectionString = "Data Source=.\\SQLEXPRESS; Database=pos_workshop_9_12_25; Integrated Security=SSPI;";
            connectdb = new SqlConnection(connectionString);
        }
    }
}
