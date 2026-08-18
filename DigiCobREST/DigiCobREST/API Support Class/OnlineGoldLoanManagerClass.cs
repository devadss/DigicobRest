using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DigiCobREST.API_Support_Class
{
    public class OnlineGoldLoanManagerClass
    {
        DataSet _dummy = new DataSet();

        SqlConnection conn = ConnectionClass.getConnection();

        public double amount { get; set; }
        public string IFSC { get; set; }
        public string lnacno { get; set; }
        public string scheme { get; set; }
        public string bankacno { get; set; }
        public string flag { get; set; }
        public decimal period { get; set; }
        public string period_type { get; set; }
        public decimal interest { get; set; }

        public DataSet OnlineGoldLoanManager()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("OGL_MoneyTransfer_Sp", conn);
                
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@IFSC", IFSC);
                cmd.Parameters.AddWithValue("@AccNo", lnacno);
                cmd.Parameters.AddWithValue("@Scheme", scheme);
                cmd.Parameters.AddWithValue("@BankAccNo", bankacno);
                cmd.Parameters.AddWithValue("@Period", period);
                cmd.Parameters.AddWithValue("@Periodtype", period_type);
                cmd.Parameters.AddWithValue("@Flag", flag);
                cmd.Parameters.AddWithValue("@Interest", interest);

                //return_parameteres==================================================================================return_parameteres//
                SqlParameter returnParameter = cmd.Parameters.Add("@Tranid", SqlDbType.NVarChar, 100);
                returnParameter.Direction = ParameterDirection.Output;
                SqlParameter returnParameter1 = cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 100);
                returnParameter1.Direction = ParameterDirection.Output;
                SqlParameter returnParameter2 = cmd.Parameters.Add("@AccountNo", SqlDbType.NVarChar, 50);
                returnParameter2.Direction = ParameterDirection.Output;
                SqlParameter returnParameter3 = cmd.Parameters.Add("@Date", SqlDbType.NVarChar, 50);
                returnParameter3.Direction = ParameterDirection.Output;
                SqlParameter returnParameter4 = cmd.Parameters.Add("@Time", SqlDbType.NVarChar, 50);
                returnParameter4.Direction = ParameterDirection.Output;
                SqlParameter returnParameter5 = cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50);
                returnParameter5.Direction = ParameterDirection.Output;
                //return_parameteres==================================================================================return_parameteres//

                cmd.CommandType = CommandType.StoredProcedure;
                if (flag == "INSERT" || flag == "DELETE" || flag == "UPDATE")
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    DataTable dt = new DataTable();
                    dt.Clear();
                    dt.Columns.Add("Tranid");
                    dt.Columns.Add("Message");
                    dt.Columns.Add("AccountNo");
                    dt.Columns.Add("Date");
                    dt.Columns.Add("Time");
                    dt.Columns.Add("Status");
                    DataRow _dr = dt.NewRow();
                    _dr["Tranid"] = (string)returnParameter.Value;
                    _dr["Message"] = (string)returnParameter1.Value;
                    _dr["AccountNo"] = (string)returnParameter2.Value;
                    _dr["Date"] = (string)returnParameter3.Value;
                    _dr["Time"] = (string)returnParameter4.Value;
                    _dr["Status"] = (string)returnParameter5.Value;
                    dt.Rows.Add(_dr);
                    DataSet ds = new DataSet();
                    ds.Tables.Add(dt);
                    return ds;
                }
                else
                {
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = cmd;
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return (ds);
                }
            }
            catch (Exception _ex)
            {
                return _dummy;
            }
        }
    }
}