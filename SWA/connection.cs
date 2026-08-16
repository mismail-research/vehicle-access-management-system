using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;


namespace SWA
{
    class connection
    {
     
        public static string con( string name)
        {
            string abc = null;
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings[name];
            if (setting != null)
            {
                abc = setting.ConnectionString;
            }
            return abc;
        }

    }
}
