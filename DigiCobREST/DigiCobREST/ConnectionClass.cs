using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace DigiCob
{
    public class ConnectionClass
    {
        public SqlConnection getConnection()
        {
            string connectionstring = ConfigurationManager.ConnectionStrings["ConnectionAPI"].ConnectionString; //"Database=AdssDigiCob;Server=35.196.223.10;user=sa;password=adss123";
            SqlConnection connection = new SqlConnection(connectionstring);
            return connection;
        }
        public SqlConnection getConnectionbytype(string _Conn_Type)
        {
            //========================================================================================================================================================================//
            ConnectionClass cc = new ConnectionClass();
            string sql = "SELECT top 1 Connection_String FROM connection_master where Connection_String_Type=@Connection_String_Type";
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@Connection_String_Type", _Conn_Type);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            string connectionstring;
            connectionstring = dSet.Tables[0].Rows[0]["Connection_String"].ToString();
            //========================================================================================================================================================================//
            SqlConnection connection_r = new SqlConnection(connectionstring);
            return connection_r;
        }
    }
}