using System;
using System.Collections.Generic;
using System.Web.Http;
using DigiCobREST.Models;
using System.Data.SqlClient;
using System.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DigiCob;
using DigiCobREST;
using System.Data.Entity;
using static DigiCob.Controllers.DigiCobRESTController;
using DigiCob.Controllers;
using System.Globalization;
using System.Web.Configuration;

namespace DigiCobREST
{
    public class login_manager
    {
        processManager pm = new processManager();
        ConnectionClass cc = new ConnectionClass();
        public bool Transacton(string TRAN_ID, string account_no, string amount,  string TranSubType, string TranType, string purticular, double NEW_BALANCE, string agent_id, string vrno,string _Sch_Code)
        {
            string autoAuthorize = "Y";
            int newvrno = 0;
            string trans = "";
            string Vr_No="";
            string updateQuery = "";
            string Sch_Code = _Sch_Code==null?"": _Sch_Code;
            string acc = "SELECT g.*,c.Cust_Name,s.Dep_PrincipalAcc FROM Gen_GlobalAccNo_M_Tbl g inner join Cust_Master_M_Tbl c on g.Cust_Id=c.Cust_Id inner join Gen_Scheme_Deposit_P_Tbl s on g.Sch_Code=s.Sch_Code  where g.Global_Acc_No=@x ";
            SqlConnection conn = cc.getConnection();
            SqlCommand com = new SqlCommand(acc, conn);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = com;
            com.Parameters.AddWithValue("@x", account_no);
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
          
            //**********************************athira start ******************************************
            string Brcode = dTable.Rows[0]["Br_Code"].ToString(); // Get Brcode from dTable1
            conn.Open();
            string sqlVrNo = "select Next_AccNo from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='VoucherNo'";
            SqlCommand commVrNo = new SqlCommand(sqlVrNo, conn);
            commVrNo.Parameters.AddWithValue("@Brcode", Brcode);
            object voucherNoObj = commVrNo.ExecuteScalar();
            int x = Convert.ToInt32(voucherNoObj);
            conn.Close();
            newvrno = x + 1;
            //**********************************athira End ******************************************
            if (WebConfigurationManager.AppSettings["AutoAuthorize"].ToString() == "Yes")
            {
                 autoAuthorize = "N";
            }
            else {
               autoAuthorize = "N";

            }
                if (purticular == "BY TRANSFER")
            {
                trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Cash,Tran_No,Acc_No, Tr_Date, Agent_Code, Transfer, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Cash,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";
                SqlCommand comT = new SqlCommand(trans, conn);
                DataSet dSetT = new DataSet();
                comT.Parameters.AddWithValue("@Is_AgentTrans", "Y");
                comT.Parameters.AddWithValue("@Cash", 0);
                comT.Parameters.AddWithValue("@trandate", DateTime.Now);
                comT.Parameters.AddWithValue("@entrydate", DateTime.Now);
                comT.Parameters.AddWithValue("@acid", account_no);
                comT.Parameters.AddWithValue("@amount", amount);
                comT.Parameters.AddWithValue("@trantype", TranType);
                comT.Parameters.AddWithValue("@transubtype", TranSubType);
                comT.Parameters.AddWithValue("@particular", purticular);
                comT.Parameters.AddWithValue("@balance", NEW_BALANCE);
                comT.Parameters.AddWithValue("@agentid", agent_id);
                comT.Parameters.AddWithValue("@acno", account_no);
                comT.Parameters.AddWithValue("@trnmode", "CASH");
                comT.Parameters.AddWithValue("@S", "0");
                comT.Parameters.AddWithValue("@tranid", TRAN_ID);
                comT.Parameters.AddWithValue("@schcode", dTable.Rows[0]["Sch_Code"].ToString());
                comT.Parameters.AddWithValue("@Glcode", dTable.Rows[0]["Dep_PrincipalAcc"].ToString());
                comT.Parameters.AddWithValue("@vrno", x);
                comT.Parameters.AddWithValue("@trfunction", "Deposit");
                comT.Parameters.AddWithValue("@efdate", DateTime.Now);
                comT.Parameters.AddWithValue("@tvrno", x);
                comT.Parameters.AddWithValue("@mid", agent_id);
                comT.Parameters.AddWithValue("@isib", "N");
                comT.Parameters.AddWithValue("@mtime", DateTime.Now);
                comT.Parameters.AddWithValue("@authr", autoAuthorize);
                comT.Parameters.AddWithValue("@edit", "Y");
                comT.Parameters.AddWithValue("@name", dTable.Rows[0]["Cust_Name"].ToString());
                comT.Parameters.AddWithValue("@brcode", dTable.Rows[0]["Br_Code"].ToString());
                comT.Parameters.AddWithValue("@obrcode", dTable.Rows[0]["Br_Code"].ToString());
                //comT.Parameters.AddWithValue("@solid", dTable.Rows[0]["Br_Code"].ToString());
                //comT.Parameters.AddWithValue("@acctype", dTable.Rows[0]["ACC_TYPE"].ToString());
                da.SelectCommand = comT;
                conn.Open();

                if (comT.ExecuteNonQuery() > 0)
                {
                   
                    return true;
                }           
                else
                {
                    return false;
                }
                    
            }
            
            trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");

            if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes")
            {
                trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");
                trans = trans+" ; "+"INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acnoTr, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcodeTr,@GlcodeTr,@vrno,@particular,@trfunction,@efdate,@transubtypeTr,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit);";
                
            }
            else
            {
                trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");
               

            }
            SqlCommand com1 = new SqlCommand(trans, conn);
            DataSet dSet1 = new DataSet();

            if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes")
            {
                string acnoTr = "", GlcodeTr = "", schcodeTr="";
                if (agent_id != "" && agent_id != "NULL")
                {
                    string usr = "select y.Acc_Agent,gl.Gl_Code,gl.Sch_Code from Gen_UserRegistration_M_Tbl x inner join Hr_Employee_M_Tbl y on x.Employee=y.Emp_Id inner join GeneralAccount_Master_M_Tbl gl on gl.GlobalAccNo=y.Acc_Agent where UserId=@usr";
                    SqlCommand cm = new SqlCommand(usr, conn);
                    cm.Parameters.AddWithValue("@usr", agent_id);
                    DataSet dst = new DataSet();
                    SqlDataAdapter dat = new SqlDataAdapter();
                    dat.SelectCommand = cm;
                    dat.Fill(dst);
                    DataTable agentname = dst.Tables[0];
                    if (agentname.Rows.Count > 0)
                    {
                        acnoTr = agentname.Rows[0]["Acc_Agent"].ToString();
                        GlcodeTr = agentname.Rows[0]["Gl_Code"].ToString();
                        schcodeTr = agentname.Rows[0]["Sch_Code"].ToString();
                    }
                    else
                    {
                        return false;
                    }
                  
                }

                com1.Parameters.AddWithValue("@acnoTr", acnoTr);
                com1.Parameters.AddWithValue("@GlcodeTr", GlcodeTr);
                com1.Parameters.AddWithValue("@Transfer", amount);
                com1.Parameters.AddWithValue("@amount", 0);
                com1.Parameters.AddWithValue("@schcodeTr", schcodeTr);
                com1.Parameters.AddWithValue("@transubtypeTr", TranSubType == "Cr"?"Dr":"Cr");
                com1.Parameters.AddWithValue("@trantype", "T");
            }
            else
            {
                com1.Parameters.AddWithValue("@Transfer", 0);
                com1.Parameters.AddWithValue("@amount", amount);
                com1.Parameters.AddWithValue("@trantype", TranType);

            }
            com1.Parameters.AddWithValue("@Is_AgentTrans", "Y");
            com1.Parameters.AddWithValue("@schcode", dTable.Rows[0]["Sch_Code"].ToString());
            com1.Parameters.AddWithValue("@trandate", DateTime.Now);
            com1.Parameters.AddWithValue("@entrydate", DateTime.Now);
            com1.Parameters.AddWithValue("@acid", account_no);
            com1.Parameters.AddWithValue("@transubtype", TranSubType);
            //com1.Parameters.AddWithValue("@particular", purticular);
            if (agent_id != "" && agent_id != "NULL")
            {
                string usr = "select First_Name from Gen_UserRegistration_M_Tbl where UserId=@usr";
                SqlCommand cm = new SqlCommand(usr, conn);
                cm.Parameters.AddWithValue("@usr", agent_id);
                DataSet dst = new DataSet();
                SqlDataAdapter dat = new SqlDataAdapter();
                dat.SelectCommand = cm;
                dat.Fill(dst);
                DataTable agentname = dst.Tables[0];
                com1.Parameters.AddWithValue("@particular", "Agent Transaction - " + agentname.Rows[0]["First_Name"].ToString());
            }
            else
            {
                com1.Parameters.AddWithValue("@particular", "Agent Transaction");
            }
            com1.Parameters.AddWithValue("@balance", NEW_BALANCE);
            com1.Parameters.AddWithValue("@agentid", agent_id);
            com1.Parameters.AddWithValue("@acno", account_no);
            com1.Parameters.AddWithValue("@trnmode", "CASH");
            com1.Parameters.AddWithValue("@S", "0");
            com1.Parameters.AddWithValue("@tranid", TRAN_ID);
            com1.Parameters.AddWithValue("@Glcode", dTable.Rows[0]["Dep_PrincipalAcc"].ToString());
            com1.Parameters.AddWithValue("@vrno", x);
            com1.Parameters.AddWithValue("@trfunction", "Deposit");
            com1.Parameters.AddWithValue("@efdate", DateTime.Now);
            com1.Parameters.AddWithValue("@tvrno", x);
            com1.Parameters.AddWithValue("@mid", agent_id);
            com1.Parameters.AddWithValue("@isib", "N");
            com1.Parameters.AddWithValue("@mtime", DateTime.Now);
            com1.Parameters.AddWithValue("@authr", autoAuthorize);
            com1.Parameters.AddWithValue("@edit", "Y");

            //ACCT_NAME
            com1.Parameters.AddWithValue("@name", dTable.Rows[0]["Cust_Name"].ToString()); 
            com1.Parameters.AddWithValue("@brcode", dTable.Rows[0]["Br_Code"].ToString());
            com1.Parameters.AddWithValue("@obrcode", dTable.Rows[0]["Br_Code"].ToString());
            //com1.Parameters.AddWithValue("@solid", dTable.Rows[0]["SOL_ID"].ToString());
            //com1.Parameters.AddWithValue("@acctype", dTable.Rows[0]["ACC_TYPE"].ToString());
            da.SelectCommand = com1;
            conn.Open();
            if (com1.ExecuteNonQuery() > 0)
            {
              // ***************************athira start*********************************
                updateQuery = "UPDATE Gen_NextNo_M_Tbl SET Next_AccNo = @newvrno WHERE Br_Code = @Brcode AND NextType_Code = 'VoucherNo'";
                SqlCommand updateCommand = new SqlCommand(updateQuery, conn);
                updateCommand.Parameters.AddWithValue("@newvrno", newvrno);
                updateCommand.Parameters.AddWithValue("@Brcode", Brcode);
                updateCommand.ExecuteNonQuery();
                conn.Close();
              // ***************************athira End*********************************
                return true;
            }
             
            else
                return false;
        }
        //***************************************************************
        public bool Transfer(string TRAN_ID, string account_no, string amount, string TranSubType, string TranType, string purticular, double NEW_BALANCE, string agent_id, string vrno, string _Sch_Code, String Bank_AccNo, string TrType,string UPIId)
        {
            string autoAuthorize = "Y";
            int newvrno = 0;
            string trans = "";
            string Vr_No = "";
            string updateQuery = "";
            string Sch_Code = _Sch_Code == null ? "" : _Sch_Code;

            if (WebConfigurationManager.AppSettings["AutoAuthorize"].ToString() == "Yes")
            {
                autoAuthorize = "N";
            }
            else
            {
                autoAuthorize = "N";

            }
            string acc = "SELECT g.*,c.Cust_Name,s.Dep_PrincipalAcc FROM Gen_GlobalAccNo_M_Tbl g inner join Cust_Master_M_Tbl c on g.Cust_Id=c.Cust_Id inner join Gen_Scheme_Deposit_P_Tbl s on g.Sch_Code=s.Sch_Code  where g.Global_Acc_No=@x ";
            SqlConnection conn = cc.getConnection();
            SqlCommand com = new SqlCommand(acc, conn);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = com;
            com.Parameters.AddWithValue("@x", account_no);
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            string Brcode = dTable.Rows[0]["Br_Code"].ToString(); // Get Brcode from dTable1
            conn.Open();
            string sqlVrNo = "select Next_AccNo from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='VoucherNo'";
            SqlCommand commVrNo = new SqlCommand(sqlVrNo, conn);
            commVrNo.Parameters.AddWithValue("@Brcode", Brcode);
            object voucherNoObj = commVrNo.ExecuteScalar();
            int x = Convert.ToInt32(voucherNoObj);
            conn.Close();
            newvrno = x + 1;
            //****************************************************************************************
            string bank;
            string Type = TrType;
            string Upiid;
            if (Type == "Transfer")
            {
                Upiid = UPIId;
                bank = Bank_AccNo;
            }
            else if (Type == "T")
            {
                Upiid = UPIId;
                bank = Bank_AccNo;
            }
            else
            {
                Upiid = "";
                bank = "";
            }
          
            try
            {
                if (Type == "Transfer")
                {
                    string query = "SELECT * FROM Inv_Master_M_Tbl WHERE  Global_AccNo=@bank AND Status='Y'";
                    SqlCommand comm = new SqlCommand(query, conn);
                    comm.Parameters.AddWithValue("@bank", bank);
                    DataSet dSet12 = new DataSet();
                    SqlDataAdapter da12 = new SqlDataAdapter(comm);
                    da12.SelectCommand = comm;
                    da12.Fill(dSet12);
                    DataTable dTable12 = dSet12.Tables[0];
                    string GL_Code = dTable12.Rows[0]["Gl_Code"].ToString();
                    string Sch_Codet = dTable12.Rows[0]["Sch_Code"].ToString();
                    if (TrType == "Transfer")
                    {

                        trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Cash,Tran_No,Acc_No, Tr_Date, Agent_Code, Transfer, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Cash,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";
                        SqlCommand comT = new SqlCommand(trans, conn);
                        DataSet dSetT = new DataSet();
                        comT.Parameters.AddWithValue("@Is_AgentTrans", "Y");
                        comT.Parameters.AddWithValue("@Cash", 0);
                        comT.Parameters.AddWithValue("@trandate", DateTime.Now);
                        comT.Parameters.AddWithValue("@entrydate", DateTime.Now);
                        comT.Parameters.AddWithValue("@acid", account_no);
                        comT.Parameters.AddWithValue("@amount", amount);
                        comT.Parameters.AddWithValue("@trantype", "T");
                        comT.Parameters.AddWithValue("@transubtype", "Dr");
                        if (agent_id != "" && agent_id != "NULL")
                        {
                            string usr = "select First_Name from Gen_UserRegistration_M_Tbl where UserId=@usr";
                            SqlCommand cm = new SqlCommand(usr, conn);
                            cm.Parameters.AddWithValue("@usr", agent_id);
                            DataSet dst = new DataSet();
                            SqlDataAdapter dat = new SqlDataAdapter();
                            dat.SelectCommand = cm;
                            dat.Fill(dst);
                            DataTable agentname = dst.Tables[0];
                            comT.Parameters.AddWithValue("@particular", "Agent Transaction - " + agentname.Rows[0]["First_Name"].ToString() + ", UPIID - " + UPIId);

                        }
                        else
                        {
                            comT.Parameters.AddWithValue("@particular", "Agent Transaction");
                        }
                        comT.Parameters.AddWithValue("@balance", "0");
                        comT.Parameters.AddWithValue("@agentid", agent_id);
                        comT.Parameters.AddWithValue("@acno", Bank_AccNo);
                        comT.Parameters.AddWithValue("@trnmode", "TRANSFER");
                        comT.Parameters.AddWithValue("@S", "0");
                        comT.Parameters.AddWithValue("@tranid", TRAN_ID);
                        comT.Parameters.AddWithValue("@schcode", dTable12.Rows[0]["Sch_Code"].ToString());
                        comT.Parameters.AddWithValue("@Glcode", dTable12.Rows[0]["Gl_Code"].ToString());
                        comT.Parameters.AddWithValue("@vrno", x);
                        comT.Parameters.AddWithValue("@trfunction", "Deposit");
                        comT.Parameters.AddWithValue("@efdate", DateTime.Now);
                        comT.Parameters.AddWithValue("@tvrno", x);
                        comT.Parameters.AddWithValue("@mid", agent_id);
                        comT.Parameters.AddWithValue("@isib", "N");
                        comT.Parameters.AddWithValue("@mtime", DateTime.Now);
                        comT.Parameters.AddWithValue("@authr", autoAuthorize);
                        comT.Parameters.AddWithValue("@edit", "Y");
                        comT.Parameters.AddWithValue("@name", "");
                        comT.Parameters.AddWithValue("@brcode", dTable.Rows[0]["Br_Code"].ToString());
                        comT.Parameters.AddWithValue("@obrcode", dTable.Rows[0]["Br_Code"].ToString());
                        da.SelectCommand = comT;
                        conn.Open();
                        comT.ExecuteNonQuery();
                        conn.Close();
                        if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes")
                        {
                            trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)";
                            trans = trans + " ; " + "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acnoTr, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcodeTr,@GlcodeTr,@vrno,@particular,@trfunction,@efdate,@transubtypeTr,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit);";
                        }
                        else
                        {
                            trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)";
                        }
                        SqlCommand com1 = new SqlCommand(trans, conn);
                        DataSet dSet1 = new DataSet();
                        if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes")
                        {
                            string acnoTr = "", GlcodeTr = "", schcodeTr = "";
                            if (agent_id != "" && agent_id != "NULL")
                            {
                                string usr = "select y.Acc_Agent,gl.Gl_Code,gl.Sch_Code from Gen_UserRegistration_M_Tbl x inner join Hr_Employee_M_Tbl y on x.Employee=y.Emp_Id inner join GeneralAccount_Master_M_Tbl gl on gl.GlobalAccNo=y.Acc_Agent where UserId=@usr";
                                SqlCommand cm = new SqlCommand(usr, conn);
                                cm.Parameters.AddWithValue("@usr", agent_id);
                                DataSet dst = new DataSet();
                                SqlDataAdapter dat = new SqlDataAdapter();
                                dat.SelectCommand = cm;
                                dat.Fill(dst);
                                DataTable agentname = dst.Tables[0];
                                if (agentname.Rows.Count > 0)
                                {
                                    acnoTr = agentname.Rows[0]["Acc_Agent"].ToString();
                                    GlcodeTr = agentname.Rows[0]["Gl_Code"].ToString();
                                    schcodeTr = agentname.Rows[0]["Sch_Code"].ToString();
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            com1.Parameters.AddWithValue("@acnoTr", acnoTr);
                            com1.Parameters.AddWithValue("@GlcodeTr", GlcodeTr);
                            com1.Parameters.AddWithValue("@Transfer", amount);
                            com1.Parameters.AddWithValue("@amount", 0);
                            com1.Parameters.AddWithValue("@schcodeTr", schcodeTr);
                            com1.Parameters.AddWithValue("@transubtypeTr", TranSubType == "Cr" ? "Dr" : "Cr");
                            com1.Parameters.AddWithValue("@trantype", "T");
                        }
                        else
                        {
                            com1.Parameters.AddWithValue("@Transfer", amount);
                            com1.Parameters.AddWithValue("@amount", 0);
                            com1.Parameters.AddWithValue("@trantype", "T");

                        }
                        com1.Parameters.AddWithValue("@Is_AgentTrans", "Y");
                        com1.Parameters.AddWithValue("@schcode", dTable.Rows[0]["Sch_Code"].ToString());
                        com1.Parameters.AddWithValue("@trandate", DateTime.Now);
                        com1.Parameters.AddWithValue("@entrydate", DateTime.Now);
                        com1.Parameters.AddWithValue("@acid", account_no);
                        com1.Parameters.AddWithValue("@transubtype", TranSubType);
                        if (agent_id != "" && agent_id != "NULL")
                        {
                            string usr = "select First_Name from Gen_UserRegistration_M_Tbl where UserId=@usr";
                            SqlCommand cm = new SqlCommand(usr, conn);
                            cm.Parameters.AddWithValue("@usr", agent_id);
                            DataSet dst = new DataSet();
                            SqlDataAdapter dat = new SqlDataAdapter();
                            dat.SelectCommand = cm;
                            dat.Fill(dst);
                            DataTable agentname = dst.Tables[0];
                            com1.Parameters.AddWithValue("@particular", "Agent Transaction - " + agentname.Rows[0]["First_Name"].ToString() + ", UPIID - " + UPIId);

                        }
                        else
                        {
                            com1.Parameters.AddWithValue("@particular", "Agent Transaction");
                        }
                        com1.Parameters.AddWithValue("@balance", NEW_BALANCE);
                        com1.Parameters.AddWithValue("@agentid", agent_id);
                        com1.Parameters.AddWithValue("@acno", account_no);
                        com1.Parameters.AddWithValue("@trnmode", "CASH");
                        com1.Parameters.AddWithValue("@S", "0");
                        com1.Parameters.AddWithValue("@tranid", TRAN_ID);
                        com1.Parameters.AddWithValue("@Glcode", dTable.Rows[0]["Dep_PrincipalAcc"].ToString());
                        com1.Parameters.AddWithValue("@vrno", x);
                        com1.Parameters.AddWithValue("@trfunction", "Deposit");
                        com1.Parameters.AddWithValue("@efdate", DateTime.Now);
                        com1.Parameters.AddWithValue("@tvrno", x);
                        com1.Parameters.AddWithValue("@mid", agent_id);
                        com1.Parameters.AddWithValue("@isib", "N");
                        com1.Parameters.AddWithValue("@mtime", DateTime.Now);
                        com1.Parameters.AddWithValue("@authr", autoAuthorize);
                        com1.Parameters.AddWithValue("@edit", "Y");
                        com1.Parameters.AddWithValue("@name", dTable.Rows[0]["Cust_Name"].ToString());
                        com1.Parameters.AddWithValue("@brcode", dTable.Rows[0]["Br_Code"].ToString());
                        com1.Parameters.AddWithValue("@obrcode", dTable.Rows[0]["Br_Code"].ToString());
                        da.SelectCommand = com1;
                        conn.Open();
                        if (com1.ExecuteNonQuery() > 0)
                        {
                            updateQuery = "UPDATE Gen_NextNo_M_Tbl SET Next_AccNo = @newvrno WHERE Br_Code = @Brcode AND NextType_Code = 'VoucherNo'";
                            SqlCommand updateCommand = new SqlCommand(updateQuery, conn);
                            updateCommand.Parameters.AddWithValue("@newvrno", newvrno);
                            updateCommand.Parameters.AddWithValue("@Brcode", Brcode);
                            updateCommand.ExecuteNonQuery();
                            conn.Close();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    return true;
                }

                else
                {

                    trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)";                                                                                                                                                                                                                                                              

                    if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes" && TrType == "T")
                    {
                        trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)";                                                                                                                                                                                                                                                             
                        trans = trans + " ; " + "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acnoTr, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcodeTr,@GlcodeTr,@vrno,@particular,@trfunction,@efdate,@transubtypeTr,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit);";

                    }
                    else
                    {
                        trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)";                                                                                                                                                                                                                                                 
                    }
                    SqlCommand com1 = new SqlCommand(trans, conn);
                    DataSet dSet1 = new DataSet();
                    if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes" && TrType == "T")
                    {
                        string acnoTr = "", GlcodeTr = "", schcodeTr = "";
                        if (agent_id != "" && agent_id != "NULL")
                        {
                            string usr = "select y.Acc_Agent,gl.Gl_Code,gl.Sch_Code from Gen_UserRegistration_M_Tbl x inner join Hr_Employee_M_Tbl y on x.Employee=y.Emp_Id inner join GeneralAccount_Master_M_Tbl gl on gl.GlobalAccNo=y.Acc_Agent where UserId=@usr";
                            SqlCommand cm = new SqlCommand(usr, conn);
                            cm.Parameters.AddWithValue("@usr", agent_id);
                            DataSet dst = new DataSet();
                            SqlDataAdapter dat = new SqlDataAdapter();
                            dat.SelectCommand = cm;
                            dat.Fill(dst);
                            DataTable agentname = dst.Tables[0];
                            if (agentname.Rows.Count > 0)
                            {
                                acnoTr = agentname.Rows[0]["Acc_Agent"].ToString();
                                GlcodeTr = agentname.Rows[0]["Gl_Code"].ToString();
                                schcodeTr = agentname.Rows[0]["Sch_Code"].ToString();
                            }
                            else
                            {
                                return false;
                            }
                        }

                        com1.Parameters.AddWithValue("@acnoTr", acnoTr);
                        com1.Parameters.AddWithValue("@GlcodeTr", GlcodeTr);
                        com1.Parameters.AddWithValue("@Transfer", amount);
                        com1.Parameters.AddWithValue("@amount", 0);
                        com1.Parameters.AddWithValue("@schcodeTr", schcodeTr);
                        com1.Parameters.AddWithValue("@transubtypeTr", TranSubType == "Cr" ? "Dr" : "Cr");
                        com1.Parameters.AddWithValue("@trantype", "T");
                    }
                    else
                    {
                        com1.Parameters.AddWithValue("@Transfer", 0);
                        com1.Parameters.AddWithValue("@amount", amount);
                        com1.Parameters.AddWithValue("@trantype", TranType);

                    }
                    com1.Parameters.AddWithValue("@Is_AgentTrans", "Y");
                    com1.Parameters.AddWithValue("@schcode", dTable.Rows[0]["Sch_Code"].ToString());
                    com1.Parameters.AddWithValue("@trandate", DateTime.Now);
                    com1.Parameters.AddWithValue("@entrydate", DateTime.Now);
                    com1.Parameters.AddWithValue("@acid", account_no);
                    com1.Parameters.AddWithValue("@transubtype", TranSubType);
                    if (agent_id != "" && agent_id != "NULL")
                    {
                        string usr = "select First_Name from Gen_UserRegistration_M_Tbl where UserId=@usr";
                        SqlCommand cm = new SqlCommand(usr, conn);
                        cm.Parameters.AddWithValue("@usr", agent_id);
                        DataSet dst = new DataSet();
                        SqlDataAdapter dat = new SqlDataAdapter();
                        dat.SelectCommand = cm;
                        dat.Fill(dst);
                        DataTable agentname = dst.Tables[0];
                        com1.Parameters.AddWithValue("@particular", "Agent Transaction - " + agentname.Rows[0]["First_Name"].ToString());

                    }
                    else
                    {
                        com1.Parameters.AddWithValue("@particular", "Agent Transaction");
                    }
                    com1.Parameters.AddWithValue("@balance", NEW_BALANCE);
                    com1.Parameters.AddWithValue("@agentid", agent_id);
                    com1.Parameters.AddWithValue("@acno", account_no);
                    com1.Parameters.AddWithValue("@trnmode", "CASH");
                    com1.Parameters.AddWithValue("@S", "0");
                    com1.Parameters.AddWithValue("@tranid", TRAN_ID);
                    com1.Parameters.AddWithValue("@Glcode", dTable.Rows[0]["Dep_PrincipalAcc"].ToString());
                    com1.Parameters.AddWithValue("@vrno", x);
                    com1.Parameters.AddWithValue("@trfunction", "Deposit");
                    com1.Parameters.AddWithValue("@efdate", DateTime.Now);
                    com1.Parameters.AddWithValue("@tvrno", x);
                    com1.Parameters.AddWithValue("@mid", agent_id);
                    com1.Parameters.AddWithValue("@isib", "N");
                    com1.Parameters.AddWithValue("@mtime", DateTime.Now);
                    com1.Parameters.AddWithValue("@authr", autoAuthorize);
                    com1.Parameters.AddWithValue("@edit", "Y");
                    com1.Parameters.AddWithValue("@name", dTable.Rows[0]["Cust_Name"].ToString());
                    com1.Parameters.AddWithValue("@brcode", dTable.Rows[0]["Br_Code"].ToString());
                    com1.Parameters.AddWithValue("@obrcode", dTable.Rows[0]["Br_Code"].ToString());
                    da.SelectCommand = com1;
                    conn.Open();
                    if (com1.ExecuteNonQuery() > 0)
                    {
                        updateQuery = "UPDATE Gen_NextNo_M_Tbl SET Next_AccNo = @newvrno WHERE Br_Code = @Brcode AND NextType_Code = 'VoucherNo'";
                        SqlCommand updateCommand = new SqlCommand(updateQuery, conn);
                        updateCommand.Parameters.AddWithValue("@newvrno", newvrno);
                        updateCommand.Parameters.AddWithValue("@Brcode", Brcode);
                        updateCommand.ExecuteNonQuery();
                        conn.Close();
                        return true;
                    }

                    else
                        return false;
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);  
                return false;
            }
            
        }

        //****************************************************************
        public bool TransactonAdss(string TRAN_ID, string account_no, string amount, string TranSubType, string TranType, string purticular, double NEW_BALANCE, string agent_id, string vrno, string _Sch_Code)
        {
            string autoAuthorize = "Y";
            int newvrno = 0;
            string trans = "";
            string Vr_No = "";
            string updateQuery = "";
            string Sch_Code = _Sch_Code == null ? "" : _Sch_Code;
            string acc = "SELECT g.*,c.Cust_Name,s.Dep_PrincipalAcc FROM Gen_GlobalAccNo_M_Tbl g inner join Cust_Master_M_Tbl c on g.Cust_Id=c.Cust_Id inner join Gen_Scheme_Deposit_P_Tbl s on g.Sch_Code=s.Sch_Code  where g.Global_Acc_No=@x ";
            SqlConnection conn = cc.getConnection();
            SqlCommand com = new SqlCommand(acc, conn);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = com;
            com.Parameters.AddWithValue("@x", account_no);
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];

            //**********************************athira start ******************************************
            string Brcode = dTable.Rows[0]["Br_Code"].ToString(); // Get Brcode from dTable1
            conn.Open();
            string sqlVrNo = "select Next_AccNo from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='VoucherNo'";
            SqlCommand commVrNo = new SqlCommand(sqlVrNo, conn);
            commVrNo.Parameters.AddWithValue("@Brcode", Brcode);
            object voucherNoObj = commVrNo.ExecuteScalar();
            int x = Convert.ToInt32(voucherNoObj);
            conn.Close();
            newvrno = x + 1;
            //**********************************athira End ******************************************
            if (WebConfigurationManager.AppSettings["AutoAuthorize"].ToString() == "Yes")
            {
                autoAuthorize = "Y";
            }
            else
            {
                autoAuthorize = "N";

            }
            if (purticular == "BY TRANSFER")
            {
                trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Cash,Tran_No,Acc_No, Tr_Date, Agent_Code, Transfer, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Cash,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";
                SqlCommand comT = new SqlCommand(trans, conn);
                DataSet dSetT = new DataSet();
                comT.Parameters.AddWithValue("@Is_AgentTrans", "Y");
                comT.Parameters.AddWithValue("@Cash", 0);
                comT.Parameters.AddWithValue("@trandate", DateTime.Now);
                comT.Parameters.AddWithValue("@entrydate", DateTime.Now);
                comT.Parameters.AddWithValue("@acid", account_no);
                comT.Parameters.AddWithValue("@amount", amount);
                comT.Parameters.AddWithValue("@trantype", TranType);
                comT.Parameters.AddWithValue("@transubtype", TranSubType);
                comT.Parameters.AddWithValue("@particular", purticular);
                comT.Parameters.AddWithValue("@balance", NEW_BALANCE);
                comT.Parameters.AddWithValue("@agentid", agent_id);
                comT.Parameters.AddWithValue("@acno", account_no);
                comT.Parameters.AddWithValue("@trnmode", "CASH");
                comT.Parameters.AddWithValue("@S", "0");
                comT.Parameters.AddWithValue("@tranid", TRAN_ID);
                comT.Parameters.AddWithValue("@schcode", dTable.Rows[0]["Sch_Code"].ToString());
                comT.Parameters.AddWithValue("@Glcode", dTable.Rows[0]["Dep_PrincipalAcc"].ToString());
                comT.Parameters.AddWithValue("@vrno", x);
                comT.Parameters.AddWithValue("@trfunction", "Deposit");
                comT.Parameters.AddWithValue("@efdate", DateTime.Now);
                comT.Parameters.AddWithValue("@tvrno", x);
                comT.Parameters.AddWithValue("@mid", agent_id);
                comT.Parameters.AddWithValue("@isib", "N");
                comT.Parameters.AddWithValue("@mtime", DateTime.Now);
                comT.Parameters.AddWithValue("@authr", autoAuthorize);
                comT.Parameters.AddWithValue("@edit", "Y");
                comT.Parameters.AddWithValue("@name", dTable.Rows[0]["Cust_Name"].ToString());
                comT.Parameters.AddWithValue("@brcode", dTable.Rows[0]["Br_Code"].ToString());
                comT.Parameters.AddWithValue("@obrcode", dTable.Rows[0]["Br_Code"].ToString());
                //comT.Parameters.AddWithValue("@solid", dTable.Rows[0]["Br_Code"].ToString());
                //comT.Parameters.AddWithValue("@acctype", dTable.Rows[0]["ACC_TYPE"].ToString());
                da.SelectCommand = comT;
                conn.Open();

                if (comT.ExecuteNonQuery() > 0)
                {

                    return true;
                }
                else
                {
                    return false;
                }

            }

            trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");

            if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes")
            {
                trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");
                trans = trans + " ; " + "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acnoTr, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcodeTr,@GlcodeTr,@vrno,@particular,@trfunction,@efdate,@transubtypeTr,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit);";

            }
            else
            {
                trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");


            }
            SqlCommand com1 = new SqlCommand(trans, conn);
            DataSet dSet1 = new DataSet();

            if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes")
            {
                string acnoTr = "", GlcodeTr = "", schcodeTr = "";
                if (agent_id != "" && agent_id != "NULL")
                {
                    string usr = "select y.Acc_Agent,gl.Gl_Code,gl.Sch_Code from Gen_UserRegistration_M_Tbl x inner join Hr_Employee_M_Tbl y on x.Employee=y.Emp_Id inner join GeneralAccount_Master_M_Tbl gl on gl.GlobalAccNo=y.Acc_Agent where UserId=@usr";
                    SqlCommand cm = new SqlCommand(usr, conn);
                    cm.Parameters.AddWithValue("@usr", agent_id);
                    DataSet dst = new DataSet();
                    SqlDataAdapter dat = new SqlDataAdapter();
                    dat.SelectCommand = cm;
                    dat.Fill(dst);
                    DataTable agentname = dst.Tables[0];
                    if (agentname.Rows.Count > 0)
                    {
                        acnoTr = agentname.Rows[0]["Acc_Agent"].ToString();
                        GlcodeTr = agentname.Rows[0]["Gl_Code"].ToString();
                        schcodeTr = agentname.Rows[0]["Sch_Code"].ToString();
                    }
                    else
                    {
                        return false;
                    }

                }

                com1.Parameters.AddWithValue("@acnoTr", acnoTr);
                com1.Parameters.AddWithValue("@GlcodeTr", GlcodeTr);
                com1.Parameters.AddWithValue("@Transfer", amount);
                com1.Parameters.AddWithValue("@amount", 0);
                com1.Parameters.AddWithValue("@schcodeTr", schcodeTr);
                com1.Parameters.AddWithValue("@transubtypeTr", TranSubType == "Cr" ? "Dr" : "Cr");
                com1.Parameters.AddWithValue("@trantype", "T");
            }
            else
            {
                com1.Parameters.AddWithValue("@Transfer", 0);
                com1.Parameters.AddWithValue("@amount", amount);
                com1.Parameters.AddWithValue("@trantype", TranType);

            }
            com1.Parameters.AddWithValue("@Is_AgentTrans", "Y");
            com1.Parameters.AddWithValue("@schcode", dTable.Rows[0]["Sch_Code"].ToString());
            com1.Parameters.AddWithValue("@trandate", DateTime.Now);
            com1.Parameters.AddWithValue("@entrydate", DateTime.Now);
            com1.Parameters.AddWithValue("@acid", account_no);
            com1.Parameters.AddWithValue("@transubtype", TranSubType);
            //com1.Parameters.AddWithValue("@particular", purticular);
            if (agent_id != "" && agent_id != "NULL")
            {
                string usr = "select First_Name from Gen_UserRegistration_M_Tbl where UserId=@usr";
                SqlCommand cm = new SqlCommand(usr, conn);
                cm.Parameters.AddWithValue("@usr", agent_id);
                DataSet dst = new DataSet();
                SqlDataAdapter dat = new SqlDataAdapter();
                dat.SelectCommand = cm;
                dat.Fill(dst);
                DataTable agentname = dst.Tables[0];
                com1.Parameters.AddWithValue("@particular", "Agent Transaction - " + agentname.Rows[0]["First_Name"].ToString());
            }
            else
            {
                com1.Parameters.AddWithValue("@particular", "Agent Transaction");
            }
            com1.Parameters.AddWithValue("@balance", NEW_BALANCE);
            com1.Parameters.AddWithValue("@agentid", agent_id);
            com1.Parameters.AddWithValue("@acno", account_no);
            com1.Parameters.AddWithValue("@trnmode", "CASH");
            com1.Parameters.AddWithValue("@S", "0");
            com1.Parameters.AddWithValue("@tranid", TRAN_ID);
            com1.Parameters.AddWithValue("@Glcode", dTable.Rows[0]["Dep_PrincipalAcc"].ToString());
            com1.Parameters.AddWithValue("@vrno", x);
            com1.Parameters.AddWithValue("@trfunction", "Deposit");
            com1.Parameters.AddWithValue("@efdate", DateTime.Now);
            com1.Parameters.AddWithValue("@tvrno", x);
            com1.Parameters.AddWithValue("@mid", agent_id);
            com1.Parameters.AddWithValue("@isib", "N");
            com1.Parameters.AddWithValue("@mtime", DateTime.Now);
            com1.Parameters.AddWithValue("@authr", autoAuthorize);
            com1.Parameters.AddWithValue("@edit", "Y");

            //ACCT_NAME
            com1.Parameters.AddWithValue("@name", dTable.Rows[0]["Cust_Name"].ToString());
            com1.Parameters.AddWithValue("@brcode", dTable.Rows[0]["Br_Code"].ToString());
            com1.Parameters.AddWithValue("@obrcode", dTable.Rows[0]["Br_Code"].ToString());
            //com1.Parameters.AddWithValue("@solid", dTable.Rows[0]["SOL_ID"].ToString());
            //com1.Parameters.AddWithValue("@acctype", dTable.Rows[0]["ACC_TYPE"].ToString());
            da.SelectCommand = com1;
            conn.Open();
            if (com1.ExecuteNonQuery() > 0)
            {
                // ***************************athira start*********************************
                updateQuery = "UPDATE Gen_NextNo_M_Tbl SET Next_AccNo = @newvrno WHERE Br_Code = @Brcode AND NextType_Code = 'VoucherNo'";
                SqlCommand updateCommand = new SqlCommand(updateQuery, conn);
                updateCommand.Parameters.AddWithValue("@newvrno", newvrno);
                updateCommand.Parameters.AddWithValue("@Brcode", Brcode);
                updateCommand.ExecuteNonQuery();
                conn.Close();
                // ***************************athira End*********************************
                return true;
            }

            else
                return false;
        }

        public bool Transacton1(string TRAN_ID, string account_no, string amount, string TranSubType, string TranType, string purticular, double NEW_BALANCE, string agent_id, string vrno, string _Sch_Code)
        {
            string autoAuthorize = "Y";
            int newvrno = 0;
            string trans = "";
            string Sch_Code = _Sch_Code == null ? "" : _Sch_Code;
            string acc = "SELECT g.*,c.Cust_Name,s.Dep_PrincipalAcc FROM Gen_GlobalAccNo_M_Tbl g inner join Cust_Master_M_Tbl c on g.Cust_Id=c.Cust_Id inner join Gen_Scheme_Deposit_P_Tbl s on g.Sch_Code=s.Sch_Code  where g.Global_Acc_No=@x ";
            SqlConnection conn = cc.getConnection();
            SqlCommand com = new SqlCommand(acc, conn);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = com;
            com.Parameters.AddWithValue("@x", account_no);
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            newvrno = Convert.ToInt32(vrno);
            newvrno += 1;
            int x = newvrno + 1;
            if (WebConfigurationManager.AppSettings["AutoAuthorize"].ToString() == "Yes")
            {
                autoAuthorize = "Y";
            }
            else
            {
                autoAuthorize = "N";

            }
            if (purticular == "Agent Transaction")
            {
                trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Cash,Tran_No,Acc_No, Tr_Date, Agent_Code, Transfer, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Cash,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";
                SqlCommand comT = new SqlCommand(trans, conn);
                DataSet dSetT = new DataSet();
                comT.Parameters.AddWithValue("@Is_AgentTrans", "Y");
                comT.Parameters.AddWithValue("@Cash", 0);
                comT.Parameters.AddWithValue("@trandate", DateTime.Now);
                comT.Parameters.AddWithValue("@entrydate", DateTime.Now);
                comT.Parameters.AddWithValue("@acid", account_no);
                comT.Parameters.AddWithValue("@amount", amount);
                comT.Parameters.AddWithValue("@trantype", TranType);
                comT.Parameters.AddWithValue("@transubtype", TranSubType);
                //comT.Parameters.AddWithValue("@particular", purticular);
                if (agent_id != "" || agent_id != "NULL")
                {
                    string usr = "select First_Name from Gen_UserRegistration_M_Tbl where UserId=@usr";
                    SqlCommand cm = new SqlCommand(usr, conn);
                    cm.Parameters.AddWithValue("@usr", agent_id);
                    DataSet dst = new DataSet();
                    SqlDataAdapter dat = new SqlDataAdapter();
                    dat.SelectCommand = cm;
                    dat.Fill(dst);
                    DataTable agentname = dst.Tables[0];
                    comT.Parameters.AddWithValue("@particular", "Agent Transaction - " + agentname.Rows[0]["First_Name"].ToString());
                }
                else
                {
                    comT.Parameters.AddWithValue("@particular", purticular);
                }
                comT.Parameters.AddWithValue("@balance", NEW_BALANCE);
                comT.Parameters.AddWithValue("@agentid", agent_id);
                comT.Parameters.AddWithValue("@acno", account_no);
                comT.Parameters.AddWithValue("@trnmode", "CASH");
                comT.Parameters.AddWithValue("@S", "0");
                comT.Parameters.AddWithValue("@tranid", TRAN_ID);
                comT.Parameters.AddWithValue("@schcode", dTable.Rows[0]["Sch_Code"].ToString());
                comT.Parameters.AddWithValue("@Glcode", dTable.Rows[0]["Dep_PrincipalAcc"].ToString());
                comT.Parameters.AddWithValue("@vrno", x);
                comT.Parameters.AddWithValue("@trfunction", "Deposit");
                comT.Parameters.AddWithValue("@efdate", DateTime.Now);
                comT.Parameters.AddWithValue("@tvrno", x);
                comT.Parameters.AddWithValue("@mid", agent_id);
                comT.Parameters.AddWithValue("@isib", "N");
                comT.Parameters.AddWithValue("@mtime", DateTime.Now);
                comT.Parameters.AddWithValue("@authr", autoAuthorize);
                comT.Parameters.AddWithValue("@edit", "Y");


                comT.Parameters.AddWithValue("@name", dTable.Rows[0]["Cust_Name"].ToString());
                comT.Parameters.AddWithValue("@brcode", dTable.Rows[0]["Br_Code"].ToString());
                comT.Parameters.AddWithValue("@obrcode", dTable.Rows[0]["Br_Code"].ToString());
                //comT.Parameters.AddWithValue("@solid", dTable.Rows[0]["Br_Code"].ToString());
                //comT.Parameters.AddWithValue("@acctype", dTable.Rows[0]["ACC_TYPE"].ToString());
                da.SelectCommand = comT;
                conn.Open();

                if (comT.ExecuteNonQuery() > 0)
                    return true;
                else
                    return false;
            }
            trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");
            SqlCommand com1 = new SqlCommand(trans, conn);
            DataSet dSet1 = new DataSet();
            com1.Parameters.AddWithValue("@Is_AgentTrans", "Y");
            com1.Parameters.AddWithValue("@Transfer", 0);
            com1.Parameters.AddWithValue("@trandate", DateTime.Now);
            com1.Parameters.AddWithValue("@entrydate", DateTime.Now);
            com1.Parameters.AddWithValue("@acid", account_no);
            com1.Parameters.AddWithValue("@amount", amount);
            com1.Parameters.AddWithValue("@trantype", TranType);
            com1.Parameters.AddWithValue("@transubtype", TranSubType);
            com1.Parameters.AddWithValue("@particular", purticular);
            //if (agent_id != "" || agent_id != "NULL")
            //{
            //    string usr = "select First_Name from Gen_UserRegistration_M_Tbl where UserId=@usr";
            //    SqlCommand cm = new SqlCommand(usr, conn);
            //    cm.Parameters.AddWithValue("@usr", agent_id);
            //    DataSet dst = new DataSet();
            //    SqlDataAdapter dat = new SqlDataAdapter();
            //    dat.SelectCommand = cm;
            //    dat.Fill(dst);
            //    DataTable agentname = dst.Tables[0];
            //    com1.Parameters.AddWithValue("@particular", "Agent Transaction - " +  agentname.Rows[0]["First_Name"].ToString());
            //}
            //else
            //{
            //    com1.Parameters.AddWithValue("@particular", "Agent Transaction");
            //}
            com1.Parameters.AddWithValue("@balance", NEW_BALANCE);
            com1.Parameters.AddWithValue("@agentid", agent_id);
            com1.Parameters.AddWithValue("@acno", account_no);
            com1.Parameters.AddWithValue("@trnmode", "CASH");
            com1.Parameters.AddWithValue("@S", "0");
            com1.Parameters.AddWithValue("@tranid", TRAN_ID);
            com1.Parameters.AddWithValue("@schcode", dTable.Rows[0]["Sch_Code"].ToString());
            com1.Parameters.AddWithValue("@Glcode", dTable.Rows[0]["Dep_PrincipalAcc"].ToString());
            com1.Parameters.AddWithValue("@vrno", x);
            com1.Parameters.AddWithValue("@trfunction", "Deposit");
            com1.Parameters.AddWithValue("@efdate", DateTime.Now);
            com1.Parameters.AddWithValue("@tvrno", x);
            com1.Parameters.AddWithValue("@mid", agent_id);
            com1.Parameters.AddWithValue("@isib", "N");
            com1.Parameters.AddWithValue("@mtime", DateTime.Now);
            com1.Parameters.AddWithValue("@authr", autoAuthorize);
            com1.Parameters.AddWithValue("@edit", "Y");

            //ACCT_NAME
            com1.Parameters.AddWithValue("@name", dTable.Rows[0]["Cust_Name"].ToString());
            com1.Parameters.AddWithValue("@brcode", dTable.Rows[0]["Br_Code"].ToString());
            com1.Parameters.AddWithValue("@obrcode", dTable.Rows[0]["Br_Code"].ToString());
            //com1.Parameters.AddWithValue("@solid", dTable.Rows[0]["SOL_ID"].ToString());
            //com1.Parameters.AddWithValue("@acctype", dTable.Rows[0]["ACC_TYPE"].ToString());
            da.SelectCommand = com1;
            conn.Open();
            if (com1.ExecuteNonQuery() > 0)
                return true;
            else
                return false;
        }

        public bool Transacton2(string TRAN_ID, string account_no, string amount, string TranSubType, string TranType, string purticular, double NEW_BALANCE, string agent_id, string vrno, string _Sch_Code)
        {
            string autoAuthorize = "Y";
            int newvrno = 0;
            string trans = "";
            //string Sch_Code = _Sch_Code == null ? "" : _Sch_Code;
            string acc = "SELECT g.*,c.Cust_Name,s.Dep_PrincipalAcc FROM Gen_GlobalAccNo_M_Tbl g inner join Cust_Master_M_Tbl c on g.Cust_Id=c.Cust_Id inner join Gen_Scheme_Deposit_P_Tbl s on g.Sch_Code=s.Sch_Code  where g.Global_Acc_No=@x ";
            SqlConnection conn = cc.getConnection();
            SqlCommand com = new SqlCommand(acc, conn);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = com;
            com.Parameters.AddWithValue("@x", account_no);
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            newvrno = Convert.ToInt32(vrno);
            newvrno += 1;
            int x = newvrno + 1;
            string Sch_Code;
            string Glcode;
            string CustName;
            string brcode;
            if (WebConfigurationManager.AppSettings["AutoAuthorize"].ToString() == "Yes")
            {
                autoAuthorize = "Y";
            }
            else
            {
                autoAuthorize = "N";

            }
            string acct = "select * from Gen_UserRegistration_M_Tbl u inner join Gen_GlobalAccNo_M_Tbl g on u.Suspense_Acc_No=g.Global_Acc_No where u.UserId=@x ";
                //SqlConnection conn = cc.getConnection();
                SqlCommand cm1 = new SqlCommand(acct, conn);
                DataSet dst1 = new DataSet();
                SqlDataAdapter dat1 = new SqlDataAdapter();
                dat1.SelectCommand = cm1;
                cm1.Parameters.AddWithValue("@x", agent_id);
                dat1.Fill(dst1);
                DataTable dtbl = dst1.Tables[0];
                //brcode = dtbl.Rows.[0]["Br_Code"].ToString();

             Sch_Code = (dTable.Rows.Count > 0) ? dTable.Rows[0]["Sch_Code"].ToString() : _Sch_Code;
             Glcode = (dTable.Rows.Count > 0) ? dTable.Rows[0]["Dep_PrincipalAcc"].ToString() : "0000";
             CustName = (dTable.Rows.Count > 0) ? dTable.Rows[0]["Cust_Name"].ToString() : "AGENT";
             brcode = (dTable.Rows.Count > 0) ? dTable.Rows[0]["Br_Code"].ToString() : dtbl.Rows[0]["Br_Code"].ToString();


            if (purticular == "Agent Transaction")
            {
                trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Cash,Tran_No,Acc_No, Tr_Date, Agent_Code, Transfer, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Cash,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";
                SqlCommand comT = new SqlCommand(trans, conn);
                DataSet dSetT = new DataSet();
                comT.Parameters.AddWithValue("@Is_AgentTrans", "Y");
                comT.Parameters.AddWithValue("@Cash", 0);
                comT.Parameters.AddWithValue("@trandate", DateTime.Now);
                comT.Parameters.AddWithValue("@entrydate", DateTime.Now);
                comT.Parameters.AddWithValue("@acid", account_no);
                comT.Parameters.AddWithValue("@amount", amount);
                comT.Parameters.AddWithValue("@trantype", TranType);
                comT.Parameters.AddWithValue("@transubtype", TranSubType);
                //comT.Parameters.AddWithValue("@particular", purticular);
                if (agent_id != "" || agent_id != "NULL")
                {
                    string usr = "select First_Name from Gen_UserRegistration_M_Tbl where UserId=@usr";
                    SqlCommand cm = new SqlCommand(usr, conn);
                    cm.Parameters.AddWithValue("@usr", agent_id);
                    DataSet dst = new DataSet();
                    SqlDataAdapter dat = new SqlDataAdapter();
                    dat.SelectCommand = cm;
                    dat.Fill(dst);
                    DataTable agentname = dst.Tables[0];
                    comT.Parameters.AddWithValue("@particular", "Agent Transaction - " + agentname.Rows[0]["First_Name"].ToString());
                }
                else
                {
                    comT.Parameters.AddWithValue("@particular", purticular);
                }
                comT.Parameters.AddWithValue("@balance", NEW_BALANCE);
                comT.Parameters.AddWithValue("@agentid", agent_id);
                comT.Parameters.AddWithValue("@acno", account_no);
                comT.Parameters.AddWithValue("@trnmode", "CASH");
                comT.Parameters.AddWithValue("@S", "0");
                comT.Parameters.AddWithValue("@tranid", TRAN_ID);
                comT.Parameters.AddWithValue("@schcode", Sch_Code);
                comT.Parameters.AddWithValue("@Glcode", Glcode);
                comT.Parameters.AddWithValue("@vrno", x);
                comT.Parameters.AddWithValue("@trfunction", "Deposit");
                comT.Parameters.AddWithValue("@efdate", DateTime.Now);
                comT.Parameters.AddWithValue("@tvrno", x);
                comT.Parameters.AddWithValue("@mid", agent_id);
                comT.Parameters.AddWithValue("@isib", "N");
                comT.Parameters.AddWithValue("@mtime", DateTime.Now);
                comT.Parameters.AddWithValue("@authr", autoAuthorize);
                comT.Parameters.AddWithValue("@edit", "Y");


                comT.Parameters.AddWithValue("@name", CustName);
                comT.Parameters.AddWithValue("@brcode", brcode);
                comT.Parameters.AddWithValue("@obrcode", brcode);
                //comT.Parameters.AddWithValue("@solid", dTable.Rows[0]["Br_Code"].ToString());
                //comT.Parameters.AddWithValue("@acctype", dTable.Rows[0]["ACC_TYPE"].ToString());
                da.SelectCommand = comT;
                conn.Open();

                if (comT.ExecuteNonQuery() > 0)
                    return true;
                else
                    return false;
            }
            trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");
            SqlCommand com1 = new SqlCommand(trans, conn);
            DataSet dSet1 = new DataSet();
            com1.Parameters.AddWithValue("@Is_AgentTrans", "Y");
            com1.Parameters.AddWithValue("@Transfer", 0);
            com1.Parameters.AddWithValue("@trandate", DateTime.Now);
            com1.Parameters.AddWithValue("@entrydate", DateTime.Now);
            com1.Parameters.AddWithValue("@acid", account_no);
            com1.Parameters.AddWithValue("@amount", amount);
            com1.Parameters.AddWithValue("@trantype", TranType);
            com1.Parameters.AddWithValue("@transubtype", TranSubType);
            com1.Parameters.AddWithValue("@particular", purticular);
            //if (agent_id != "" || agent_id != "NULL")
            //{
            //    string usr = "select First_Name from Gen_UserRegistration_M_Tbl where UserId=@usr";
            //    SqlCommand cm = new SqlCommand(usr, conn);
            //    cm.Parameters.AddWithValue("@usr", agent_id);
            //    DataSet dst = new DataSet();
            //    SqlDataAdapter dat = new SqlDataAdapter();
            //    dat.SelectCommand = cm;
            //    dat.Fill(dst);
            //    DataTable agentname = dst.Tables[0];
            //    com1.Parameters.AddWithValue("@particular", "Agent Transaction - " +  agentname.Rows[0]["First_Name"].ToString());
            //}
            //else
            //{
            //    com1.Parameters.AddWithValue("@particular", "Agent Transaction");
            //}
            com1.Parameters.AddWithValue("@balance", NEW_BALANCE);
            com1.Parameters.AddWithValue("@agentid", agent_id);
            com1.Parameters.AddWithValue("@acno", account_no);
            com1.Parameters.AddWithValue("@trnmode", "CASH");
            com1.Parameters.AddWithValue("@S", "0");
            com1.Parameters.AddWithValue("@tranid", TRAN_ID);
            com1.Parameters.AddWithValue("@schcode", dTable.Rows[0]["Sch_Code"].ToString());
            com1.Parameters.AddWithValue("@Glcode", dTable.Rows[0]["Dep_PrincipalAcc"].ToString());
            com1.Parameters.AddWithValue("@vrno", x);
            com1.Parameters.AddWithValue("@trfunction", "Deposit");
            com1.Parameters.AddWithValue("@efdate", DateTime.Now);
            com1.Parameters.AddWithValue("@tvrno", x);
            com1.Parameters.AddWithValue("@mid", agent_id);
            com1.Parameters.AddWithValue("@isib", "N");
            com1.Parameters.AddWithValue("@mtime", DateTime.Now);
            com1.Parameters.AddWithValue("@authr", autoAuthorize);
            com1.Parameters.AddWithValue("@edit", "Y");

            //ACCT_NAME
            com1.Parameters.AddWithValue("@name", dTable.Rows[0]["Cust_Name"].ToString());
            com1.Parameters.AddWithValue("@brcode", dTable.Rows[0]["Br_Code"].ToString());
            com1.Parameters.AddWithValue("@obrcode", dTable.Rows[0]["Br_Code"].ToString());
            //com1.Parameters.AddWithValue("@solid", dTable.Rows[0]["SOL_ID"].ToString());
            //com1.Parameters.AddWithValue("@acctype", dTable.Rows[0]["ACC_TYPE"].ToString());
            da.SelectCommand = com1;
            conn.Open();
            if (com1.ExecuteNonQuery() > 0)
                return true;
            else
                return false;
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
        public object makedepositaction(string t, string u, string v, string w, string x, string y, string z, string bank_acc_no,string TranType,string UPIId)
        {
            if (t != null)
            {
                bool ownaccounttransfer = false;
                string k = "1000";
                string time = "0";
                string balance = "0";
                double newbalance = 0;
                string TranSubType = "";
                string Sch_Code = "";
                string Vr_No = "";
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                SqlDataAdapter da = new SqlDataAdapter();
                DataTable balTable = new DataTable();
                string sql1 = "SELECT g.*,c.Cust_Name,a.Add_Mobile FROM Gen_GlobalAccNo_M_Tbl g inner join Cust_Master_M_Tbl c on g.Cust_Id=c.Cust_Id inner join Cust_Address_M_Tbl a on g.Cust_Id= a.Cust_Id  where g.Authorised='Y' and g.Status is null and g.Global_Acc_No = @acid";
                SqlCommand comm1 = new SqlCommand(sql1, connection);
                comm1.Parameters.AddWithValue("@acid", t);
                DataSet dset1 = new DataSet();
                da.SelectCommand = comm1;
                da.Fill(dset1);
                DataTable dTable1 = dset1.Tables[0];
                if (dTable1.Rows.Count > 0)
                {
                    string sql2 = "SELECT c.*,a.Add_Mobile FROM Cust_Master_M_Tbl c inner join Cust_Address_M_Tbl a on c.Cust_Id= a.Cust_Id WHERE c.Cust_Id=@custid";
                    SqlCommand comm2 = new SqlCommand(sql2, connection);
                    comm2.Parameters.AddWithValue("@custid", dTable1.Rows[0]["Cust_Id"].ToString());
                    DataSet dset2 = new DataSet();
                    da.SelectCommand = comm2;
                    da.Fill(dset2);
                    DataTable dTable2 = dset2.Tables[0];
                    time = DateTime.Now.ToString("yyyyMMddHHmmss")+"-"+ ComManagerClass.getRandomNo();
                    if (dTable2.Rows.Count > 0)
                    {
                        string sqlbal = "select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                        SqlCommand combal = new SqlCommand(sqlbal, connection);
                        combal.Parameters.AddWithValue("@acno", t);
                        DataSet balset = new DataSet();
                        da.SelectCommand = combal;
                        da.Fill(balset);
                        balTable = balset.Tables[0];
                    }
                    if (balTable.Rows.Count > 0)
                    {
                        balance = balTable.Rows[0]["Balance"].ToString();
                        k = dTable2.Rows[0]["Cust_Id"].ToString();
                    }
                    newbalance = Double.Parse(balance) + Double.Parse(u);                  
                    ownaccounttransfer = Transfer(time, t, u, "Cr","C", "BY CASH DEPOSIT", newbalance, y, k, Sch_Code,bank_acc_no,TranType,UPIId);            
                    string sql = "select * from Gen_Tran_T_Tbl AT where Authorised='Y' and Acc_No = @acid order by Sl_No desc";
                    SqlCommand comm = new SqlCommand(sql, connection);
                    comm.Parameters.AddWithValue("@acid", t);
                    DataSet set = new DataSet();
                    da.SelectCommand = comm;
                    da.Fill(set);
                    DataTable dTable = set.Tables[0];                   
                    if (ownaccounttransfer)
                    {
                                //*************************athira start*****************************
                        string Brcode = dTable1.Rows[0]["Br_Code"].ToString(); // Get Brcode from dTable1
                        connection.Open();
                        string sqlVrNo = "select Next_AccNo from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='VoucherNo'";
                        SqlCommand commVrNo = new SqlCommand(sqlVrNo, connection);
                        commVrNo.Parameters.AddWithValue("@Brcode", Brcode);
                        object voucherNoObj = commVrNo.ExecuteScalar();
                        Vr_No = voucherNoObj.ToString();
                             //*************************athira End*****************************
                        string b = "xxxxxx" + dTable1.Rows[0]["Global_Acc_No"].ToString();
                        var dic = new Dictionary<string, object>();
                        dic.Add("ACC_NO", "xxxxxxxx" + b.Substring(8, 4));
                        dic.Add("TRAN_ID", time);
                        dic.Add("NAME", dTable1.Rows[0]["Cust_Name"].ToString() );
                        dic.Add("MOBILE", "xxxxxx" + (dTable1.Rows[0]["Add_Mobile"].ToString().Length >= 10 ? dTable1.Rows[0]["Add_Mobile"].ToString().Substring(7, 3) : ""));
                        dic.Add("OLD_BALANCE", balance);
                        dic.Add("DEPOSIT_AMOUNT", u);
                        dic.Add("CURRENT_BALANCE", newbalance);
                        dic.Add("DEPOSIT_DATE", DateTime.Now.ToString("dd-MM-yyyy hh:mm tt"));
                        dic.Add("status", "1");
                        SMS sms = new SMS();
                        DateTime date = new DateTime();
                        string formattedDate = date.ToString("dd/MM/yyyy");
                        b = "xxxxxx" + dTable1.Rows[0]["Global_Acc_No"].ToString();                      
                        return dic;
                    }
                    else
                        return 1;
                }
                else
                    return 1;
            }
            else
                return 2;
        }
        //*********************************Cash Deposit Adss **********************************************
        public object makedepositactionadss(string t, string u, string v, string w, string x, string y, string z)
        {
            if (t != null)
            {
                bool ownaccounttransfer = false;
                string k = "1000";
                string time = "0";
                string balance = "0";
                double newbalance = 0;
                string TranSubType = "";
                string Sch_Code = "";
                string Vr_No = "";
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                SqlDataAdapter da = new SqlDataAdapter();
                DataTable balTable = new DataTable();
                string sql1 = "SELECT g.*,c.Cust_Name,a.Add_Mobile FROM Gen_GlobalAccNo_M_Tbl g inner join Cust_Master_M_Tbl c on g.Cust_Id=c.Cust_Id inner join Cust_Address_M_Tbl a on g.Cust_Id= a.Cust_Id  where g.Authorised='Y' and g.Status is null and g.Global_Acc_No = @acid";
                //SELECT* FROM[AdssDigicob].[dbo].Gen_GlobalAccNo_M_Tbl where Global_Acc_No = @acid
                SqlCommand comm1 = new SqlCommand(sql1, connection);
                comm1.Parameters.AddWithValue("@acid", t);
                DataSet dset1 = new DataSet();
                da.SelectCommand = comm1;
                da.Fill(dset1);
                DataTable dTable1 = dset1.Tables[0];
                if (dTable1.Rows.Count > 0)
                {
                    string sql2 = "SELECT c.*,a.Add_Mobile FROM Cust_Master_M_Tbl c inner join Cust_Address_M_Tbl a on c.Cust_Id= a.Cust_Id WHERE c.Cust_Id=@custid";
                    //SELECT* FROM[AdssDigicob].[dbo].Cust_Master_M_Tbl WHERE Cust_Id=@custid
                    SqlCommand comm2 = new SqlCommand(sql2, connection);
                    comm2.Parameters.AddWithValue("@custid", dTable1.Rows[0]["Cust_Id"].ToString());
                    DataSet dset2 = new DataSet();
                    da.SelectCommand = comm2;
                    da.Fill(dset2);
                    DataTable dTable2 = dset2.Tables[0];
                    time = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ComManagerClass.getRandomNo();
                    //time = time.Substring(0, 10);
                    if (dTable2.Rows.Count > 0)
                    {
                        //string sqlbal = "SELECT top 1 * FROM Gen_Tran_T_Tbl where Authorised='Y' and Acc_No=@acno ORDER BY Sl_No DESC";
                        string sqlbal = "select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                        //string sqlbal = pm.getprocessqrystring("cashdeposit_bal");
                        SqlCommand combal = new SqlCommand(sqlbal, connection);
                        combal.Parameters.AddWithValue("@acno", t);
                        DataSet balset = new DataSet();
                        da.SelectCommand = combal;
                        da.Fill(balset);
                        balTable = balset.Tables[0];
                    }
                    if (balTable.Rows.Count > 0)
                    {
                        balance = balTable.Rows[0]["Balance"].ToString();
                        k = dTable2.Rows[0]["Cust_Id"].ToString();
                    }
                    newbalance = Double.Parse(balance) + Double.Parse(u);
                    //TranSubType


                    ownaccounttransfer = TransactonAdss(time, t, u, "Cr", "C", "BY CASH DEPOSIT", newbalance, y, k, Sch_Code);
                    //New Query Start

                    string sql = "select * from Gen_Tran_T_Tbl AT where Authorised='Y' and Acc_No = @acid order by Sl_No desc";
                    SqlCommand comm = new SqlCommand(sql, connection);
                    comm.Parameters.AddWithValue("@acid", t);
                    DataSet set = new DataSet();
                    da.SelectCommand = comm;
                    da.Fill(set);
                    DataTable dTable = set.Tables[0];
                    //New Query End
                    if (ownaccounttransfer)
                    {
                        //*************************athira start*****************************
                        string Brcode = dTable1.Rows[0]["Br_Code"].ToString(); // Get Brcode from dTable1
                        connection.Open();
                        string sqlVrNo = "select Next_AccNo from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='VoucherNo'";
                        SqlCommand commVrNo = new SqlCommand(sqlVrNo, connection);
                        commVrNo.Parameters.AddWithValue("@Brcode", Brcode);
                        object voucherNoObj = commVrNo.ExecuteScalar();
                        Vr_No = voucherNoObj.ToString();
                        //*************************athira End*****************************
                        string b = "xxxxxx" + dTable1.Rows[0]["Global_Acc_No"].ToString();
                        var dic = new Dictionary<string, object>();
                        dic.Add("ACC_NO", "xxxxxxxx" + b.Substring(8, 4));
                        dic.Add("TRAN_ID", time);
                        dic.Add("NAME", dTable1.Rows[0]["Cust_Name"].ToString());
                        dic.Add("MOBILE", "xxxxxx" + (dTable1.Rows[0]["Add_Mobile"].ToString().Length >= 10 ? dTable1.Rows[0]["Add_Mobile"].ToString().Substring(7, 3) : ""));
                        dic.Add("OLD_BALANCE", balance);
                        dic.Add("DEPOSIT_AMOUNT", u);
                        dic.Add("CURRENT_BALANCE", newbalance);
                        dic.Add("DEPOSIT_DATE", DateTime.Now.ToString("dd-MM-yyyy hh:mm tt"));
                        dic.Add("status", "1");
                        SMS sms = new SMS();
                        DateTime date = new DateTime();
                        string formattedDate = date.ToString("dd/MM/yyyy");
                        b = "xxxxxx" + dTable1.Rows[0]["Global_Acc_No"].ToString();
                        return dic;
                    }
                    else
                        return 1;
                }
                else
                    return 1;
            }
            else
                return 2;
        }
        //*************************************END***************************************8
        public string addWrongPasswordCount(string username, string usertype)
        {
            string msg;
            DataTable dTable;
            DataTable dTable1;
            int count = 0;
        
            switch (usertype)
            {
                case "user":
                    {
                        string x = "select * from Gen_UserRegistration_M_Tbl WHERE User_Name =@username";
                        ConnectionClass cc = new ConnectionClass();
                        SqlConnection connection = cc.getConnection();
                        connection.Open();
                        SqlCommand comm = new SqlCommand(x, connection);
                        comm.Parameters.AddWithValue("@username", username);
                        SqlDataAdapter da = new SqlDataAdapter();
                        DataSet dSet = new DataSet();
                        da.SelectCommand = comm;
                        da.Fill(dSet);
                        dTable = dSet.Tables[0];
                        if (dTable.Rows[0]["Password_Wrong_Count"].ToString() == "")
                        {
                            //dTable.Rows[0]["Password_Wrong_Count"] = 0;
                            count = 0;
                        }
                        else
                        {
                            count = int.Parse(dTable.Rows[0]["Password_Wrong_Count"].ToString());
                            //count = Convert.ToInt32(dTable.Rows[0]["Password_Wrong_Count"].ToString());
                        }
                        if (WebConfigurationManager.AppSettings["count"].ToString() == count.ToString())
                        {
                            string blk = "UPDATE Gen_UserRegistration_M_Tbl SET Is_Locked = @lock,Status = @status WHERE UserId = @id";
                            SqlCommand blkcmd = new SqlCommand(blk, connection);
                            blkcmd.Parameters.AddWithValue("@lock", 1);
                            blkcmd.Parameters.AddWithValue("@status", 1);
                            blkcmd.Parameters.AddWithValue("@id", dTable.Rows[0]["UserId"].ToString());
                            SqlDataAdapter blkda = new SqlDataAdapter();
                            DataSet blkdSet = new DataSet();
                            blkcmd.ExecuteNonQuery();
                            return msg = "your account has been deactivated";
                        }
                        else
                        {
                            count = count + 1;
                            int c = int.Parse(WebConfigurationManager.AppSettings["count"].ToString());
                            string ussql = "UPDATE Gen_UserRegistration_M_Tbl SET Password_Wrong_Date=@date,Password_Wrong_Count=@count WHERE UserId=@id";
                            SqlCommand uspass = new SqlCommand(ussql, connection);
                            uspass.Parameters.AddWithValue("@date", DateTime.Now);
                            uspass.Parameters.AddWithValue("@count", count);
                            uspass.Parameters.AddWithValue("@id", dTable.Rows[0]["UserId"].ToString());
                            SqlDataAdapter usda = new SqlDataAdapter();
                            uspass.ExecuteNonQuery();
                            return msg = "Wrong Password! You are left with " + (c - count) + " more attempts";
                            //return msg = "Wrong password";
                        }
                    }
                case "cust":
                    {
                        string x = "select cm.*,ur.User_Name from Cust_Master_M_Tbl cm inner join Gen_UserRegistration_M_Tbl ur on cm.Br_Code=ur.Branch WHERE ur.User_Name = @username";
                        //SELECT* FROM customer_master WHERE USERNAME = @username
                        ConnectionClass dc = new ConnectionClass();
                        SqlConnection connection = dc.getConnection();
                        connection.Open();
                        SqlCommand comm = new SqlCommand(x, connection);
                        comm.Parameters.AddWithValue("@username", username);
                        SqlDataAdapter da = new SqlDataAdapter();
                        DataSet dSet = new DataSet();
                        da.SelectCommand = comm;
                        da.Fill(dSet);
                        dTable1 = dSet.Tables[0];
                        count = int.Parse(dTable1.Rows[0]["Password_Wrong_Count"].ToString());
                        if (count == 3)
                        {

                            string blk = "UPDATE Gen_UserRegistration_M_Tbl SET Is_Locked = @lock,Status = @status WHERE UserId = @id";
                            SqlCommand blkcmd = new SqlCommand(blk, connection);
                            blkcmd.Parameters.AddWithValue("@lock", 1);
                            blkcmd.Parameters.AddWithValue("@status", 1);
                            blkcmd.Parameters.AddWithValue("@id", username);
                            SqlDataAdapter blkda = new SqlDataAdapter();
                            DataSet blkdSet = new DataSet();
                            blkcmd.ExecuteNonQuery();
                            return msg = "your account has been deactivated";
                        }
                        else
                        {
                            count += 1;
                            string cussql = "UPDATE Gen_UserRegistration_M_Tbl SET Password_Wrong_Date=@date,Password_Wrong_Count=@count WHERE UserId=@id";
                            SqlCommand cuspass = new SqlCommand(cussql, connection);
                            cuspass.Parameters.AddWithValue("@date", DateTime.Now);
                            cuspass.Parameters.AddWithValue("@count", count);
                            cuspass.Parameters.AddWithValue("@id", username);
                            SqlDataAdapter cusda = new SqlDataAdapter();
                            cuspass.ExecuteNonQuery();
                            return msg = "You are left with" + (3 - count) + " more attempts";
                        }
                    }
            }
            return msg = "Something somewhere somehow!";
        }
        public int CheckDuplicate(Dictionary<string, object> dic)
        {

            ConnectionClass dc = new ConnectionClass();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlConnection connection = dc.getConnection();

            string emailsql = "select ID from customer_master where EMAIL_ID=@emailid";
            SqlCommand comm1 = new SqlCommand(emailsql, connection);
            comm1.Parameters.AddWithValue("@emailid", dic["EMAIL"]);
            DataSet dSet1 = new DataSet();
            da.SelectCommand = comm1;
            da.Fill(dSet1);
            DataTable dTable1 = dSet1.Tables[0];
            if (dTable1.Rows.Count > 0)
                return 1;
            //return Json(new { status = "0", msg = "E-mail already exist!" });

            string mobsql = "select * from customer_master where MOBILE_NO=@MOBILE";
            SqlCommand comm2 = new SqlCommand(mobsql, connection);
            comm2.Parameters.AddWithValue("@MOBILE", dic["MOBILE"]);
            DataSet dSet2 = new DataSet();
            da.SelectCommand = comm2;
            da.Fill(dSet2);
            DataTable dTable2 = dSet2.Tables[0];
            if (dTable2.Rows.Count > 0)
                return 2;
            //return Json(new { status = "0", msg = "Mobile number already exist!" });

            string custsql = "select ID from customer_master  where CUSTOMER_NAME like @CUSTOMER_NAME and DOB=@DOB /*and PERM_ADDRESS1=@PERM_ADDRESS1 and PERM_ADDRESS2=@PERM_ADDRESS2*/";
            SqlCommand comm3 = new SqlCommand(custsql, connection);
            comm3.Parameters.AddWithValue("@CUSTOMER_NAME", dic["NAME"]);
            comm3.Parameters.AddWithValue("@DOB", dic["DOB"]);
            //comm3.Parameters.AddWithValue("@PERM_ADDRESS1", dic["PERM_ADDR1"] );
            //comm3.Parameters.AddWithValue("@PERM_ADDRESS2", dic["PERM_ADDR2"] );
            DataSet dSet3 = new DataSet();
            da.SelectCommand = comm3;
            da.Fill(dSet3);
            DataTable dTable3 = dSet3.Tables[0];
            if (dTable3.Rows.Count > 0)
                return 3;
            //return Json(new { status = "0", msg = "Customer already exist!" });

            string addresssql = "select ID from customer_master  where ADDRESS_PROOF_NO=@ADDRESS_PROOF_NO and ADDRESS_PROOF_ISSUE_DATE=@ADDRESS_PROOF_ISSUE_DATE /*and PROOF_OF_ADDRESS=@PROOF_OF_ADDRESS*/";
            SqlCommand comm4 = new SqlCommand(addresssql, connection);
            comm4.Parameters.AddWithValue("@ADDRESS_PROOF_NO", dic["ADDR_NO"]);
            comm4.Parameters.AddWithValue("@ADDRESS_PROOF_ISSUE_DATE", dic["ADDR_ISSUE_DATE"]);
            //comm4.Parameters.AddWithValue("@PROOF_OF_ADDRESS", dic["ADDR_TYPE"]);
            DataSet dSet4 = new DataSet();
            da.SelectCommand = comm4;
            da.Fill(dSet4);
            DataTable dTable4 = dSet4.Tables[0];
            if (dTable4.Rows.Count > 0)
                return 4;
            //return Json(new { status = "0", msg = "ID proof document duplication!" });

            string birthsql = "select ID from customer_master  where DOB_PROOF=@DOB_PROOF and DOB_PROOF_ISSUE_DATE=@DOB_PROOF_ISSUE_DATE and DOB_PROOF_NO=@DOB_PROOF_NO";
            SqlCommand comm5 = new SqlCommand(birthsql, connection);
            comm5.Parameters.AddWithValue("@DOB_PROOF", dic["BIRTH_TYPE"]);
            comm5.Parameters.AddWithValue("@DOB_PROOF_ISSUE_DATE", dic["BIRTH_ISSUE_DATE"]);
            comm5.Parameters.AddWithValue("@DOB_PROOF_NO", dic["BIRTH_NO"]);
            DataSet dSet5 = new DataSet();
            da.SelectCommand = comm5;
            da.Fill(dSet5);
            DataTable dTable5 = dSet5.Tables[0];
            if (dTable5.Rows.Count > 0)
                return 5;
            //return Json(new { status = "0", msg = "Address proof document duplication!" });

            string IDsql = "select ID from customer_master  where /*IDENTITY_PROOF_NO=@IDENTITY_PROOF and */IDENTITY_PROOF_ISSUE_DATE=@IDENTITY_PROOF_ISSUE_DATE and IDENTITY_PROOF_NO=@IDENTITY_PROOF_NO";
            SqlCommand comm6 = new SqlCommand(IDsql, connection);
            //comm6.Parameters.AddWithValue("@IDENTITY_PROOF", dic["ID_TYPE"]);
            comm6.Parameters.AddWithValue("@IDENTITY_PROOF_ISSUE_DATE", dic["ID_ISSUE_DATE"]);
            comm6.Parameters.AddWithValue("@IDENTITY_PROOF_NO", dic["ID_NO"]);
            DataSet dSet6 = new DataSet();
            da.SelectCommand = comm6;
            da.Fill(dSet6);
            DataTable dTable6 = dSet6.Tables[0];
            if (dTable6.Rows.Count > 0)
                return 6;
            //return Json(new { status = "0", msg = "Birth proof Document duplication!" });

            return 0;
        }
    }
}
