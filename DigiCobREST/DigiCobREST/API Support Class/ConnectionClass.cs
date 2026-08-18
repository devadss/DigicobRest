using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DigiCobREST.API_Support_Class
{
    public class ConnectionClass
    {
        public static SqlConnection getConnection()
        {
            string connectionstring = ConfigurationManager.ConnectionStrings["ConnectionAPI"].ConnectionString; //"Database=AdssDigiCob;Server=35.196.223.10;user=sa;password=adss123";
            SqlConnection connection = new SqlConnection(connectionstring);
            return connection;
        }
    }
}