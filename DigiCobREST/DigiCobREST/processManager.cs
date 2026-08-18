using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using DigiCob;

namespace DigiCobREST
{
    public class processManager
    {
        public SqlConnection con { get; set; }
        public string getBankDbConnection()
        {
            string connectionstring = "";
            ConnectionClass cc = new ConnectionClass();
            string sql = "SELECT [Bank_Name],[Branch_Name],[Bank_Code],[Branch_Code],[Connection_String] FROM [DigiCob].[dbo].[connection_master]";
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            connectionstring = dSet.Tables[0].Rows[0]["Connection_String"].ToString();
            return connectionstring;
        }
        public string getprocessqrystring(string _Oper_Code)
        {
            string Qry_Str = "";
            string Conn_Type = "";
            try
            {
                ConnectionClass cc = new ConnectionClass();
                string sql = "SELECT * FROM [Digicob].[dbo].[process_query_string_master] WHERE Oper_Code=@Oper_Code and Qry_Status='y'";
                SqlConnection connection = cc.getConnection();
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@Oper_Code", _Oper_Code);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                Qry_Str = dSet.Tables[0].Rows[0]["Qry_Str"].ToString();
                Conn_Type = dSet.Tables[0].Rows[0]["Conn_Type"].ToString();
                con = cc.getConnectionbytype(Conn_Type);
            }
            catch
            {
                //h_ error
            }
            return Qry_Str;
        }

    }


}