using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Web;
using System.Configuration;
using System.Web.Configuration;
using System.Data.SqlClient;
using System.Data;
using DigiCob;

namespace DigiCobREST
{
    public class SMS
    {
        public void sendSMS(string evnt, string msg, string name, string number)
        {

            if (WebConfigurationManager.AppSettings["SENDSMS"].ToString() == "Yes")
            {
                string responseString = "";
                string SMStEMP = "";
                string Tempurl = "";
                switch (evnt)
                {
                    case "OTP":
                        SMStEMP = WebConfigurationManager.AppSettings["SMSTEMPLATE_OTP"].ToString();
                        SMStEMP = SMStEMP.Replace("{V0}", name.Replace(" ", "_"));
                        SMStEMP = SMStEMP.Replace("{V1}", msg);
                        //"Hello " + name.Replace(" ", "_") + ", your OTP for transaction is ." + msg + ", do not share your otp with anyone!";
                        break;
                    case "ACT":
                        SMStEMP = WebConfigurationManager.AppSettings["SMSTEMPLATE_ACT"].ToString();
                        SMStEMP = SMStEMP.Replace("{V0}", name.Replace(" ", "_"));
                        SMStEMP = SMStEMP.Replace("{V1}", msg);
                        //SMStEMP = "Hello " + name.Replace(" ", "_") + ", *** congratulations *** ,your Account has been activated with A/C No:" + msg + ", visit your nearest xxxxxxxxxx bank for further details!";

                        break;
                    case "CDT":
                        SMStEMP = WebConfigurationManager.AppSettings["SMSTEMPLATE_CDT"].ToString();
                        SMStEMP = SMStEMP.Replace("{V0}", name.Replace(" ", "_"));
                        SMStEMP = SMStEMP.Replace("{V1}", msg);
                        //SMStEMP = "Hello " + name.Replace(" ", "_") + ", your account has been credited with Rs." + msg + " keep banking with us!";

                        break;
                    case "WDL":
                        SMStEMP = WebConfigurationManager.AppSettings["SMSTEMPLATE_WDL"].ToString();
                        SMStEMP = SMStEMP.Replace("{V0}", name.Replace(" ", "_"));
                        SMStEMP = SMStEMP.Replace("{V1}", msg);
                        //SMStEMP = "Hello " + name.Replace(" ", "_") + ", your account has been debited with Rs." + msg + " keep banking with us!";

                        break;
                }
                if (WebConfigurationManager.AppSettings["IsOtherGateway"].ToString() == "Yes")
                {
                    Tempurl = WebConfigurationManager.AppSettings["SMSURL"].ToString();
                    Tempurl = Tempurl.Replace("@@Mob@@", number);
                    Tempurl = Tempurl.Replace("@@Msg@@", SMStEMP);

                }
                else
                {
                    Tempurl = "http://sms.anvinsolutions.com/SMS_API/sendsms.php?username=" + WebConfigurationManager.AppSettings["SMSUNAME"].ToString() + "&password=" + WebConfigurationManager.AppSettings["SMSPW"].ToString() + "&mobile=@@Mob@@&sendername=" + WebConfigurationManager.AppSettings["SMSSENDERNAME"].ToString() + "&message=@@Msg@@&routetype=1";
                    Tempurl = Tempurl.Replace("@@Mob@@", number);
                    Tempurl = Tempurl.Replace("@@Msg@@", SMStEMP);
                }
                var request = (HttpWebRequest)WebRequest.Create(Tempurl);
                var response = (HttpWebResponse)request.GetResponse();
                responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                //insert log

                string status = responseString.Contains(WebConfigurationManager.AppSettings["IsOtherGateway"].ToString() == "Yes" ? WebConfigurationManager.AppSettings["SuccesResponse"].ToString() : "Status:1") == true ? "D" : "P";
                string log = "insert into [dbo].Sms_Logs_Tbl (Tran_No,Phone,Message,Status,Tran_Date,Count)values(8889,@number,@msg,@status,GETDATE(),1)";
                DigiCob.ConnectionClass cc = new DigiCob.ConnectionClass();
                SqlConnection connection = cc.getConnection();
                try
                {
                    SqlCommand cmd = new SqlCommand(log, connection);
                    cmd.Parameters.AddWithValue("@number", number);
                    cmd.Parameters.AddWithValue("@msg", SMStEMP);
                    cmd.Parameters.AddWithValue("@status", status);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
                catch
                {
                    connection.Close();
                }
            }
        }


        public void sendSMSCash(
            string evnt,
            string msg, 
            string name,
            string number, 
            string v0,
            string v1,
            string v2,
            string v3, 
            string v4,
            string v5)
        {

            if (WebConfigurationManager.AppSettings["SENDSMS"].ToString() == "Yes")
            {
                string responseString = "";
                string SMStEMP = "";
                string Tempurl = "";
                switch (evnt)
                {
                    case "OTP":
                        SMStEMP = WebConfigurationManager.AppSettings["SMSTEMPLATE_OTP"].ToString();
                        SMStEMP = SMStEMP.Replace("{V0}", name.Replace(" ", "_"));
                        SMStEMP = SMStEMP.Replace("{V1}", msg);
                        //"Hello " + name.Replace(" ", "_") + ", your OTP for transaction is ." + msg + ", do not share your otp with anyone!";
                        break;
                    case "ACT":
                        SMStEMP = WebConfigurationManager.AppSettings["SMSTEMPLATE_ACT"].ToString();
                        SMStEMP = SMStEMP.Replace("{V0}", name.Replace(" ", "_"));
                        SMStEMP = SMStEMP.Replace("{V1}", msg);
                        //SMStEMP = "Hello " + name.Replace(" ", "_") + ", *** congratulations *** ,your Account has been activated with A/C No:" + msg + ", visit your nearest xxxxxxxxxx bank for further details!";

                        break;
                    case "CDT":
                        SMStEMP = WebConfigurationManager.AppSettings["SMSTEMPLATE_CDT"].ToString();
                        SMStEMP = SMStEMP.Replace("{V}", v0);
                        SMStEMP = SMStEMP.Replace("{V1}", v1);
                        SMStEMP = SMStEMP.Replace("{V2}", v2);
                        SMStEMP = SMStEMP.Replace("{V3}", v3);
                        SMStEMP = SMStEMP.Replace("{V4}", v4);
                        SMStEMP = SMStEMP.Replace("{V5}", v5);

                        //SMStEMP = "Hello " + name.Replace(" ", "_") + ", your account has been credited with Rs." + msg + " keep banking with us!";

                        break;
                    case "WDL":
                        SMStEMP = WebConfigurationManager.AppSettings["SMSTEMPLATE_WDL"].ToString();
                        SMStEMP = SMStEMP.Replace("{V0}", name.Replace(" ", "_"));
                        SMStEMP = SMStEMP.Replace("{V1}", msg);
                        //SMStEMP = "Hello " + name.Replace(" ", "_") + ", your account has been debited with Rs." + msg + " keep banking with us!";

                        break;
                }
                if (WebConfigurationManager.AppSettings["IsOtherGateway"].ToString() == "Yes")
                {
                    Tempurl = WebConfigurationManager.AppSettings["SMSURL"].ToString();
                    Tempurl = Tempurl.Replace("@@Mob@@", number);
                    Tempurl = Tempurl.Replace("@@Msg@@", SMStEMP);

                }
                else
                {
                    Tempurl = "http://sms.anvinsolutions.com/SMS_API/sendsms.php?username=" + WebConfigurationManager.AppSettings["SMSUNAME"].ToString() + "&password=" + WebConfigurationManager.AppSettings["SMSPW"].ToString() + "&mobile=@@Mob@@&sendername=" + WebConfigurationManager.AppSettings["SMSSENDERNAME"].ToString() + "&message=@@Msg@@&routetype=1";
                    Tempurl = Tempurl.Replace("@@Mob@@", number);
                    Tempurl = Tempurl.Replace("@@Msg@@", SMStEMP);
                }
                var request = (HttpWebRequest)WebRequest.Create(Tempurl);
                var response = (HttpWebResponse)request.GetResponse();
                var responseCode = response.StatusCode;
                responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                //insert log

                string status=responseCode == HttpStatusCode.OK ? "D" : "P";

               // string status = responseString.Contains(WebConfigurationManager.AppSettings["IsOtherGateway"].ToString() == "Yes" ? WebConfigurationManager.AppSettings["SuccesResponse"].ToString() : "Status:1") == true ? "D" : "P";
                string log = "insert into [dbo].Sms_Logs_Tbl (Tran_No,Phone,Message,Status,Tran_Date,Count)values(8889,@number,@msg,@status,GETDATE(),1)";
                DigiCob.ConnectionClass cc = new DigiCob.ConnectionClass();
                SqlConnection connection = cc.getConnection();
                try
                {
                    SqlCommand cmd = new SqlCommand(log, connection);
                    cmd.Parameters.AddWithValue("@number", number);
                    cmd.Parameters.AddWithValue("@msg", SMStEMP);
                    cmd.Parameters.AddWithValue("@status", status);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
                catch
                {
                    connection.Close();
                }
            }
        }



        public bool OTPCheck(string val, string id, string acid)
        {
            string sql = "select * from OTP_Tbl where Id=@id and Status=@s and GlobalAccNo=@acid";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection conn = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, conn);
            DataSet dSet = new DataSet();
            comm.Parameters.AddWithValue("@id", id);
            comm.Parameters.AddWithValue("@s", 1);
            comm.Parameters.AddWithValue("@acid", acid);
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTableOTP = dSet.Tables[0];
            if (dSet.Tables[0].Rows.Count > 0)
            {
                DataTable dTable = dSet.Tables[0];
                string otp = dTableOTP.Rows[0]["OTP"].ToString();
                if (otp == val)
                {
                    otp = "update OTP_Tbl set Status=0 where Id=@id";
                    SqlCommand com = new SqlCommand(otp, conn);
                    conn.Open();
                    com.Parameters.AddWithValue("@id", id);
                    com.ExecuteNonQuery();
                    return true;
                }
                else
                    return false;
            }
            return false;
        }
    }
}