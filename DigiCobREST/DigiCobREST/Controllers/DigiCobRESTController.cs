using System;
using System.Collections.Generic;
using System.Web.Http;
using DigiCobREST.Models;
using System.Data.SqlClient;
using System.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DigiCobREST;
using System.Text;
using System.Security.Cryptography;
using System.Net;
using System.IO;
using System.Threading;
using System.Web.Http.Cors;
using System.Web.Configuration;
using System.Configuration;
using System.Text.RegularExpressions;
using DigiCobREST.API_Support_Class;
using System.Drawing.Printing;

namespace DigiCob.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class DigiCobRESTController : ApiController
    {
        DigiCobRESTDataModel db = new DigiCobRESTDataModel();
        processManager pm = new processManager();

        public string acc_number ; 
        public string tran_Number ;

        //...........................................................AccBankTest.....................................................................................................................

        // POST api/Account/AccBankTest
        [Route("AccBankTest")]
        //...........................Agent wise all transaction show getdate start...................................................................................................................................
        // POST api/Account/AgentWiseTransactionDaily
        [Route("AgentWiseTransactionDaily")]
        [HttpPost]
        public object AgentWiseTransactionDailyAction(AgentWiseTransactionDailyRequest request)
        {

            Translists lists = new Translists();
            try
            {
                string AGENT = request.agentId;
                string DATE = request.date;
                string sqlfinal = "";
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                sqlfinal = @"select distinct t.Tran_No as TRAN_NO,
                t.Acc_No as ACCOUNT_NO,
                (select cm.Cust_Name from Gen_GlobalAccNo_M_Tbl g inner join Cust_Master_M_Tbl cm on g.Cust_Id=cm.Cust_Id where g.Global_Acc_No=t.Acc_No) as CUSTOMER_NAME,
                (select top 1 ca.Add_Mobile from Gen_GlobalAccNo_M_Tbl g inner join Cust_Address_M_Tbl ca on g.Cust_Id=ca.Cust_Id where g.Global_Acc_No=t.Acc_No) as MOBILE,
                t.Vr_No as VOUCHER_NO,
                convert(nvarchar(10),t.Tr_Date,105) as TRASACTION_DATE,
                convert(nvarchar(10),t.Effective_Date,105) as EFFECTIVE_DATE,
                convert(nvarchar(500),(t.Cash+t.Transfer)) as AMOUNT,
               (case when t.Tran_Type='C' then 'Cash' when t.Tran_Type='T' then 'Transfer' end) as TYPE,
               (case when t.Sub_TranType='Dr' then 'Debit' when t.Sub_TranType='Cr' then 'Credit' end) as MODE
               from Gen_Tran_T_Tbl t where  t.Is_Reversal='N'  and t.Is_Cancelled is null and t.Is_AgentTrans='Y' and t.Agent_Code!='' and Transacted_Date=@DATE";

                if (!string.IsNullOrEmpty(AGENT) && AGENT != "null")
                    sqlfinal = sqlfinal + " and t.Agent_Code like @AGENT";


                SqlCommand comm = new SqlCommand(sqlfinal, connection);
                comm.Parameters.AddWithValue("@AGENT", AGENT);
                comm.Parameters.AddWithValue("@DATE", DATE);

                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                DataTable DTable = dSet.Tables[0];
                System.Diagnostics.Debug.WriteLine(dSet.Tables[0].Rows.Count);
                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { Transaction_list = new { status = 0, error = "No Transactions found!", data = lists } });
                List<Translists> Translists = new List<Translists>();
                for (int i = 0; i < dSet.Tables[0].Rows.Count; i++)
                {
                    Translists trans = new Translists();
                    trans.TRAN_NO = DTable.Rows[i]["TRAN_NO"].ToString();
                    trans.ACCOUNT_NO = DTable.Rows[i]["ACCOUNT_NO"].ToString();
                    trans.CUSTOMER_NAME = DTable.Rows[i]["CUSTOMER_NAME"].ToString();
                    trans.MOBILE = DTable.Rows[i]["MOBILE"].ToString();
                    trans.VOUCHER_NO = DTable.Rows[i]["VOUCHER_NO"].ToString();
                    trans.EFFECTIVE_DATE = DTable.Rows[i]["EFFECTIVE_DATE"].ToString();
                    trans.AMOUNT = DTable.Rows[i]["AMOUNT"].ToString();
                    trans.TYPE = DTable.Rows[i]["TYPE"].ToString();
                    trans.MODE = DTable.Rows[i]["MODE"].ToString();
                    Translists.Add(trans);
                }
                return Json(new { Transaction_list = new { status = 1, error = "", data = Translists } });
            }
            catch (Exception ex)
            {
                return Json(new { Transaction_list = new { status = 0, error = ex.Message, data = lists } });

            }
            return Json(new { Transaction_list = new { status = 0, error = "Warning, Check database!", data = lists } });
        }
        public class AgentWiseTransactionDailyRequest
        {
            public string agentId { get; set; }
            public string date { get; set; }

        }
        public class Translists
        {
            public string TRAN_NO;
            public string ACCOUNT_NO;
            public string CUSTOMER_NAME;
            public string MOBILE;
            public string VOUCHER_NO;
            public string TRASACTION_DATE;
            public string EFFECTIVE_DATE;
            public string AMOUNT;
            public string TYPE;
            public string MODE;
        }

        //...........................Agent wise all transaction show getdate End...............................................................................................................................................

        //...........................................................BCReport........................................................................................................................

        // POST api/Account/BCReport
        [Route("BCReport")]
        [HttpPost]
        public object BCReportAction(BCReportRequest request)
        {
            string agent_id = request.agent_id;
            string date_from = request.date_from;
            string date_to = request.date_to;
            string type = request.type;
            int i = 0;
            int NoTransAmt = 0;
            int NoTransactions = 0;
            int NoDebitedAmt = 0;
            int NoCreditedAmt = 0;
            float creditamt = 0;
            float Transamt = 0;
            float debitamt = 0;

            int loanNoTransAmt = 0;
            int loanNoTransactions = 0;
            int loanNoDebitedAmt = 0;
            int loanNoCreditedAmt = 0;
            float loanCreditamt = 0;
            float loanTransamt = 0;
            float loanDebitamt = 0;
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet dataset = new DataSet();
            DataSet loanDataset = new DataSet();
            if (type == "D")
            {
                date_from = DateTime.Now.ToString("yyyy-MM-dd");
                date_to = DateTime.Now.ToString("yyyy-MM-dd");
            }
            if (agent_id != "")
            {
                string sqldate = "SELECT * FROM Gen_Tran_T_Tbl t inner join Gen_SchemeMaster_P_Tbl s on s.Sch_Code=t.Sch_Code  WHERE Transacted_Date >= @from AND Transacted_Date <= @to AND Agent_Code = @agent_id and s.Sch_Type='DEP'";
                //string sqldate = "SELECT  * FROM Gen_Tran_T_Tbl WHERE Transacted_Date >= @from AND Transacted_Date <= @to AND Agent_Code=@agent_id";
                //string sqldate = pm.getprocessqrystring("bcreportdate");
                SqlCommand comdate = new SqlCommand(sqldate, connection);
                comdate.Parameters.AddWithValue("@from", date_from);
                comdate.Parameters.AddWithValue("@to", date_to);
                comdate.Parameters.AddWithValue("@agent_id", agent_id);
                da.SelectCommand = comdate;
                da.Fill(dataset);
                DataTable dataTable = dataset.Tables[0];




                System.Diagnostics.Debug.WriteLine(dataTable.Rows.Count);
                if (dataTable.Rows.Count > 0)
                {
                    for (i = 0; i < dataTable.Rows.Count; i++)
                    {
                        if (dataTable.Rows[i]["Tran_Type"].ToString() == "C")
                        {
                            switch (dataTable.Rows[i]["Sub_TranType"].ToString())
                            {
                                case "Cr":
                                    creditamt = creditamt + float.Parse(dataTable.Rows[i]["Cash"].ToString());
                                    NoCreditedAmt = NoCreditedAmt + 1;
                                    NoTransactions = NoTransactions + 1;
                                    break;
                                case "Dr":
                                    debitamt += float.Parse(dataTable.Rows[i]["Cash"].ToString());
                                    NoDebitedAmt = NoDebitedAmt + 1;
                                    NoTransactions = NoTransactions + 1;
                                    break;
                                default:
                                    break;
                            }
                        }
                        else
                            if (dataTable.Rows[i]["Tran_Type"].ToString() == "T")
                        {
                            NoTransAmt = NoTransAmt + 1;
                            NoTransactions = NoTransactions + 1;
                            Transamt += float.Parse(dataTable.Rows[i]["Transfer"].ToString());
                        }
                    }


                    string sql1 = "SELECT * FROM Gen_Tran_T_Tbl t inner join Gen_SchemeMaster_P_Tbl s on s.Sch_Code=t.Sch_Code  WHERE Transacted_Date >= @from AND Transacted_Date <= @to AND Agent_Code = @agent_id and s.Sch_Type='LON'";
                    SqlCommand comdate1 = new SqlCommand(sql1, connection);
                    comdate1.Parameters.AddWithValue("@from", date_from);
                    comdate1.Parameters.AddWithValue("@to", date_to);
                    comdate1.Parameters.AddWithValue("@agent_id", agent_id);
                    da.SelectCommand = comdate1;
                    da.Fill(loanDataset);
                    DataTable dt = loanDataset.Tables[0];

                    System.Diagnostics.Debug.WriteLine(dt.Rows.Count);
                    if (dt.Rows.Count > 0)
                    {
                        for (i = 0; i < dt.Rows.Count; i++)
                        {
                            if (dt.Rows[i]["Tran_Type"].ToString() == "C")
                            {
                                switch (dt.Rows[i]["Sub_TranType"].ToString())
                                {
                                    case "Cr":
                                        loanCreditamt = loanCreditamt + float.Parse(dt.Rows[i]["Cash"].ToString());
                                        loanNoCreditedAmt = loanNoCreditedAmt + 1;
                                        loanNoTransactions = loanNoTransactions + 1;
                                        break;
                                    case "Dr":
                                        loanDebitamt += float.Parse(dt.Rows[i]["Cash"].ToString());
                                        loanNoDebitedAmt = loanNoDebitedAmt + 1;
                                        loanNoTransactions = loanNoTransactions + 1;
                                        break;
                                    default:
                                        break;
                                }
                            }
                            else
                                if (dt.Rows[i]["Tran_Type"].ToString() == "T")
                            {
                                loanNoTransAmt = loanNoTransAmt + 1;
                                loanNoTransactions = loanNoTransactions + 1;
                                loanTransamt += float.Parse(dt.Rows[i]["Transfer"].ToString());
                            }
                        }
                    }
                    //string sqlbal = "select isnull(SUM((ISNULL(Cash, 0) * (case when Tran_Type = @type then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Agent_Code= @agent_id and Tr_Date >= @datefrom and Tr_Date <= @dateto  ";
                    string sqlbal = " select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Agent_Code= @agent_id and Tr_Date >= @datefrom and Tr_Date <= @dateto and Authorised = 'Y'";
                    //string sqlbal = pm.getprocessqrystring("bcreportbal");
                    SqlCommand combal = new SqlCommand(sqlbal, connection);
                    combal.Parameters.AddWithValue("@agent_id", agent_id);
                    //combal.Parameters.AddWithValue("@type", "C");
                    combal.Parameters.AddWithValue("@datefrom", date_from);
                    combal.Parameters.AddWithValue("@dateto", date_to);
                    DataSet balset = new DataSet();
                    da.SelectCommand = combal;
                    da.Fill(balset);
                    DataTable balTable = balset.Tables[0];
                    var Reportdata = new Dictionary<string, string>();
                    Reportdata.Add("REPORT_GENERATED_DATE", DateTime.Now.ToString("dd-MM-yyyy"));
                    Reportdata.Add("NO_OF_DEPOSITS", NoCreditedAmt.ToString());
                    Reportdata.Add("TOTAL_DEPOSITS", creditamt.ToString());
                    Reportdata.Add("NO_OF_LOANS", loanNoCreditedAmt.ToString());
                    Reportdata.Add("TOTAL_LOAN_COLLECTED", loanCreditamt.ToString());
                    Reportdata.Add("NO_OF_WITHDRAWAL", NoDebitedAmt.ToString());
                    Reportdata.Add("TOTAL_WITHDRAWAL", debitamt.ToString());
                    Reportdata.Add("NO_OF_TRANSFER", NoTransAmt.ToString());
                    Reportdata.Add("TOTAL_TRANSFER", (Transamt / 2).ToString() + "Dr" + "| |" + (Transamt / 2).ToString() + "Cr");
                    Reportdata.Add("NO_OF_TRANSACTIONS", (NoCreditedAmt + loanNoCreditedAmt).ToString());
                    Reportdata.Add("NO_OF_CUST_CREATED", "0");
                    Reportdata.Add("NO_OF_ACC_CREATED", "0");
                    Reportdata.Add("NO_OF_CHEQUES_COLLECTED", "0");
                    Reportdata.Add("CASH_IN_HAND", balTable.Rows[0]["Balance"].ToString());
                    return Json(new { bc_report = new { data = Reportdata } });
                }
                return Json(new { bc_report = new { error = "No Transactions Found!", TXN_DATE = DateTime.Now.ToString("yyyy-MM-dd") } });
            }
            return Json(new { bc_report = new { error = "Agent ID is missing!" } });
        }
        public class BCReportRequest
        {
            public string agent_id { get; set; }
            public string date_from { get; set; }
            public string date_to { get; set; }
            public string type { get; set; }
        }
        //.........................................................CreateCategory.....................................................................................................................

        // POST api/Account/CreateCategory
        [Route("CreateCategory")]
        [HttpPost]
        public object CreateCategoryAction(CreateCategoryRequest request)
        {
            string CATEGORY_CODE = request.CATEGORY_CODE;
            string CATEGORY_NAME = request.CATEGORY_NAME;
            string CREATED_BY = request.USER_ID;
            string CATEGORY_STATUS = request.CATEGORY_STATUS;
            string CREATED_DATE = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            processManager pm = new processManager();
            SqlConnection connection = pm.con;
            string sql = pm.getprocessqrystring("CreateCategory");//"INSERT INTO [DigiCob].[dbo].[category_master]([CAT_CODE],[CAT_NAME],[CREATED_BY],[STATUS],[CREATED_DATE]) VALUES (@CATEGORY_CODE,@CATEGORY_NAME,@CREATED_BY,@CATEGORY_STATUS,@CREATED_DATE)";
            ConnectionClass cc = new ConnectionClass();
            SqlCommand comm = new SqlCommand(sql, connection);
            connection.Open();
            comm.Parameters.AddWithValue("@CATEGORY_CODE", CATEGORY_CODE);
            comm.Parameters.AddWithValue("@CATEGORY_NAME", CATEGORY_NAME);
            comm.Parameters.AddWithValue("@CREATED_BY", CREATED_BY);
            comm.Parameters.AddWithValue("@CATEGORY_STATUS", CATEGORY_STATUS);
            comm.Parameters.AddWithValue("@CREATED_DATE", CREATED_DATE);
            int i = comm.ExecuteNonQuery();
            connection.Close();
            if (i >= 1)
                return Json(new { data = new { status = 1, msg = "Category successfully created!" } });
            else
                return Json(new { data = new { status = 0, msg = "Category creation failed!" } });
        }
        public class CreateCategoryRequest
        {
            public string CATEGORY_NAME { get; set; }
            public string CATEGORY_CODE { get; set; }
            public string USER_ID { get; set; }
            public string CATEGORY_STATUS { get; set; }
        }
        //........................................................CreateFieldMasters....................................................................................................

        // POST api/Account/CreateFieldMasters
        [Route("CreateFieldMasters")]
        [HttpPost]
        public object CreateFieldMastersAction(CreateFieldMastersRequest request)
        {
            string FIELD_CATEGORY = request.FIELD_CATEGORY;
            string FIELD_NAME = request.FIELD_NAME;
            string FIELD_SNAME = request.FIELD_SNAME;
            string FIELD_CODE = request.FIELD_CODE;
            string FIELD_STATUS = request.FIELD_STATUS;
            string USER_ID = request.USER_ID;
            string CREATED_DATE = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            processManager pm = new processManager();
            SqlConnection connection = pm.con;
            string sql = pm.getprocessqrystring("CreateFieldMasters");// "INSERT INTO [DigiCob].[dbo].[masters]([CODE],[SHORT_NAME],[MASTER_NAME],[CATEGORY],[CREATED_BY],[CREATED_DATE],[STATUS]) VALUES (@FIELD_CODE,@FIELD_SNAME,@FIELD_NAME,@FIELD_CATEGORY,@USER_ID,@CREATED_DATE,@FIELD_STATUS)";
            ConnectionClass cc = new ConnectionClass();
            SqlCommand comm = new SqlCommand(sql, connection);
            connection.Open();
            comm.Parameters.AddWithValue("@FIELD_CATEGORY", FIELD_CATEGORY);
            comm.Parameters.AddWithValue("@FIELD_NAME", FIELD_NAME);
            comm.Parameters.AddWithValue("@FIELD_SNAME", FIELD_SNAME);
            comm.Parameters.AddWithValue("@FIELD_CODE", FIELD_CODE);
            comm.Parameters.AddWithValue("@FIELD_STATUS", FIELD_STATUS);
            comm.Parameters.AddWithValue("@USER_ID", USER_ID);
            int i = comm.ExecuteNonQuery();
            connection.Close();

            if (i >= 1)
                return Json(new { data = new { status = 1, msg = "Field successfully created!" } });
            else
                return Json(new { data = new { status = 0, msg = "Field creation failed!" } });
        }
        public class CreateFieldMastersRequest
        {
            public string FIELD_CATEGORY { get; set; }
            public string FIELD_NAME { get; set; }
            public string FIELD_SNAME { get; set; }
            public string FIELD_CODE { get; set; }
            public string FIELD_STATUS { get; set; }
            public string USER_ID { get; set; }
        }
        //........................................................CreateMenuItem....................................................................................................

        // POST api/Account/CreateMenuItem
        [Route("CreateMenuItem")]

        //.........................................................CustBankTest....................................................................................................

        // POST api/Account/CustBankTest
        [Route("CustBankTest")]

        //......................................................CustomersActivation....................................................................................................

        // POST api/Account/CustomersActivation
        [Route("CustomersActivation")]
        [HttpPost]
        public object CustomersActivationAction(CustomersActivationRequest request)
        {
            string custrefid = request.CUST_REF_ID;
            string userrefid = request.APPR_USER_ID;
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            string sql = "SELECT * FROM customer_master where REFNO=@ref";
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();
            connection.Open();
            login_manager lm = new login_manager();
            SMS sms = new SMS();
            SqlCommand cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@ref", custrefid);
            cmd.ExecuteNonQuery();
            connection.Close();
            da.SelectCommand = cmd;
            da.Fill(ds);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
                if (dt.Rows[0]["STATUS"].ToString() == "1")
                    return Json(new { customer_activation = new { status = 0, msg = "Already verified" } });
                else
                {
                    int custId = 30000 + int.Parse(dt.Rows[0]["ID"].ToString());
                    int acc_no = 1000000 + int.Parse(dt.Rows[0]["ID"].ToString());
                    string FOR_ACCT_ID = dt.Rows[0]["ACCOUNTTYPE"].ToString() + acc_no.ToString();
                    string ACID = dt.Rows[0]["BRANCH_CODE"].ToString() + acc_no.ToString();
                    string sqlact = "UPDATE customer_master SET PRIMARY_ACC_NO=@acno,CUST_ID=@custid,STATUS=@status,CBS_STATUS=@cbsstatus,APP_USAGE_APPROVED=@apprvd,VERIFIED_BY=@userid,VERIFIED_DATE=@date where REFNO=@refno";
                    SqlCommand cmdact = new SqlCommand(sqlact, connection);
                    connection.Open();
                    cmdact.Parameters.AddWithValue("@status", 1);
                    cmdact.Parameters.AddWithValue("@cbsstatus", "ACTIVE");
                    cmdact.Parameters.AddWithValue("@apprvd", 1);
                    cmdact.Parameters.AddWithValue("@userid", userrefid);
                    cmdact.Parameters.AddWithValue("@date", DateTime.Now);
                    cmdact.Parameters.AddWithValue("@custid", custId.ToString());
                    cmdact.Parameters.AddWithValue("@acno", ACID);
                    cmdact.Parameters.AddWithValue("@refno", custrefid);
                    cmdact.ExecuteNonQuery();
                    connection.Close();
                    string sqlinsrt = "INSERT INTO acc_master (ACCT_OPN_DATE,SOL_ID,CUST_ID,ACCT_NAME,MODE_OF_OPER_CODE,PHONE_NUM,ACCT_STATUS,PROD_CODE,ACC_TYPE,CUST_REF_ID,CREATED_BY,EMP_ID,VERIFIED_BY,VERIFIED_DATE,FORACID,ACID,ACNO) values (@ACCT_OPN_DATE,@BRANCH_CODE,@CUST_ID,@CUSTOMER_NAME,@MODE_OPERATION,@PHONE_NUM,@ACCT_STATUS,@PROD_CODE,@ACCOUNTTYPE,@REFNO,@CREATED_BY,@EMP_ID,@VERIFIED_BY,@VERIFIED_DATE,@FORACID,@ACID,@ACNO)";
                    SqlCommand cmdinsrt = new SqlCommand(sqlinsrt, connection);
                    connection.Open();
                    cmdinsrt.Parameters.AddWithValue("@BRANCH_CODE", dt.Rows[0]["BRANCH_CODE"].ToString());
                    cmdinsrt.Parameters.AddWithValue("@CUST_ID", custId.ToString());
                    cmdinsrt.Parameters.AddWithValue("@CUSTOMER_NAME", dt.Rows[0]["CUSTOMER_NAME"].ToString());
                    cmdinsrt.Parameters.AddWithValue("@MODE_OPERATION", dt.Rows[0]["MODE_OPERATION"].ToString());
                    cmdinsrt.Parameters.AddWithValue("@PHONE_NUM", dt.Rows[0]["MOBILE_NO"].ToString());
                    cmdinsrt.Parameters.AddWithValue("@ACCT_STATUS", "ACTIVE");
                    cmdinsrt.Parameters.AddWithValue("@PROD_CODE", "");
                    cmdinsrt.Parameters.AddWithValue("@ACCOUNTTYPE", dt.Rows[0]["ACCOUNTTYPE"].ToString());
                    cmdinsrt.Parameters.AddWithValue("@REFNO", dt.Rows[0]["REFNO"].ToString());
                    cmdinsrt.Parameters.AddWithValue("@CREATED_BY", dt.Rows[0]["CREATED_BY"].ToString());
                    cmdinsrt.Parameters.AddWithValue("@EMP_ID", "N");
                    cmdinsrt.Parameters.AddWithValue("@VERIFIED_BY", userrefid);
                    cmdinsrt.Parameters.AddWithValue("@VERIFIED_DATE", DateTime.Now);
                    cmdinsrt.Parameters.AddWithValue("@FORACID", FOR_ACCT_ID);
                    cmdinsrt.Parameters.AddWithValue("@ACID", ACID);
                    cmdinsrt.Parameters.AddWithValue("@ACNO", ACID);
                    cmdinsrt.Parameters.AddWithValue("@ACCT_OPN_DATE", DateTime.Now);
                    cmdinsrt.ExecuteNonQuery();
                    connection.Close();
                    //sms.sendSMS("ACT", "xxxxxxx" + acc_no.ToString().Substring(3, 4), dt.Rows[0]["CUSTOMER_NAME"].ToString(), dt.Rows[0]["MOBILE_NO"].ToString());
                    return Json(new { customer_activation = new { status = 1, data = new { account_no = ACID, acc_name = dt.Rows[0]["CUSTOMER_NAME"].ToString(), CUST_ID = custId } } });
                }
            return Json(new { customer_activation = new { status = 0, msg = "Please verify customer refernce id" } });
        }
        public class CustomersActivationRequest
        {
            public string CUST_REF_ID { get; set; }
            public string APPR_USER_ID { get; set; }
        }
        //.........................................................DeleteCustomer...............................................................................................................

        // POST api/Account/DeleteCustomer
        [Route("DeleteCustomer")]
        [HttpPost]
        public object DeleteCustomerAction(DeleteCustomerRequest request)
        {
            string no = request.CUST_REF_ID;
            processManager pm = new processManager();
            string sql = /*pm.getprocessqrystring("DeleteCustomer");*/ "UPDATE [dbo].[customer_master]  SET [DEL_FLAG]=1  where [REFNO]=@no ";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@no", no);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            if (dSet.Tables[0].Rows.Count <= 0)
                return Json(new { customer_list = new { status = 0, error = "Not found!" } });
            else
                return Json(new { customer_list = new { status = 1, error = "Deleted successfully!" } });
        }
        public class DeleteCustomerRequest
        {
            public string CUST_REF_ID { get; set; }
        }
        //.........................................................GetCurrentBalance..........................................................................................................

        // POST api/Account/GetCurrentBalance
        [Route("GetCurrentBalance")]

        //........................................................JLGLoanMaster.............................................................................................................

        // POST api/Account/JLGLoanMaster
        [Route("LoanMaster")]
        [HttpPost]
        public object LoanMasterAction(LoanMasterRequest request)
        {
            //DataTable CoApplicant = request.CoApplicant;
            processManager pm = new processManager();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            //connection.Open();
            DataSet ds = new DataSet();
            //--------------------------------------------------------------------------------
            //string output = JsonConvert.SerializeObject(request);
            //string qry = "INSERT INTO [dbo].[ErrorManager_M_Tbl]([Sp_Name],[ErrorMsg],[SystemDate])VALUES ('test',@ErrorMsg,getdate())";
            //SqlCommand cmd23 = new SqlCommand(qry, connection);
            //cmd23.Parameters.AddWithValue("@ErrorMsg", output);
            //connection.Open();
            //int i1 = cmd23.ExecuteNonQuery();
            //connection.Close();
            //--------------------------------------------------------------------------------

            SqlCommand cmd = new SqlCommand("JLG_Loan_Master_Manager_Sp", connection);
            cmd.Parameters.AddWithValue("@Schcode", request.Schcode);
            cmd.Parameters.AddWithValue("@Brcode", request.Brcode);
            cmd.Parameters.AddWithValue("@ApplSlno", request.ApplSlno);
            cmd.Parameters.AddWithValue("@LoanType", request.LoanType);
            cmd.Parameters.AddWithValue("@Custid", request.Custid);
            cmd.Parameters.AddWithValue("@ShrBrCode", request.ShrBrCode);
            cmd.Parameters.AddWithValue("@ShrSchCode", request.ShrSchCode);
            cmd.Parameters.AddWithValue("@LoanAmount", request.LoanAmount);
            cmd.Parameters.AddWithValue("@LoanDate", request.LoanDate);
            cmd.Parameters.AddWithValue("@Period", request.Period);
            cmd.Parameters.AddWithValue("@PeriodType", request.PeriodType);
            cmd.Parameters.AddWithValue("@IntRate", request.IntRate);
            cmd.Parameters.AddWithValue("@PenalRate", request.PenalRate);
            cmd.Parameters.AddWithValue("@InstallmentNo", request.InstallmentNo);
            cmd.Parameters.AddWithValue("@InstallmentAmount", request.InstallmentAmount);
            cmd.Parameters.AddWithValue("@MoratoriumPeriod", request.MoratoriumPeriod);
            cmd.Parameters.AddWithValue("@ApprID", request.ApprID);
            cmd.Parameters.AddWithValue("@Mainpurpose", request.Mainpurpose);
            cmd.Parameters.AddWithValue("@Subpurpose", request.Subpurpose);
            cmd.Parameters.AddWithValue("@ResNo", request.ResNo);
            cmd.Parameters.AddWithValue("@LotNo", request.LotNo);
            cmd.Parameters.AddWithValue("@CollectionDay", request.CollectionDay);
            cmd.Parameters.AddWithValue("@AgentId", request.CollectionStaff);
            cmd.Parameters.AddWithValue("@ResDate", request.ResDate);
            cmd.Parameters.AddWithValue("@Remarks", request.Remarks);
            cmd.Parameters.AddWithValue("@Bank_Acc_No", request.Bank_Acc_No);
            cmd.Parameters.AddWithValue("@Group_Id", request.Group_Id);
            cmd.Parameters.AddWithValue("@flag", request.flag);
            cmd.Parameters.AddWithValue("@Authorised", "N");
            cmd.Parameters.AddWithValue("@EmiType", request.EmiType);
            cmd.Parameters.AddWithValue("@TranMode", request.TranMode);
            cmd.Parameters.AddWithValue("@OptionType", request.OptionType);
            //if (request.OptionType == "Disbursement")
            //    cmd.Parameters.AddWithValue("@OptionType", "Amount");
            //else
            //    cmd.Parameters.AddWithValue("@OptionType", "Product");

            string CoApplicant = request.CoApplicant;

            //string json = JsonConvert.SerializeObject(CoApplicant);
            DataTable data = (DataTable)JsonConvert.DeserializeObject(CoApplicant, (typeof(DataTable)));


            DataTable dat = new DataTable();
            dat.Columns.Add("SlNo");
            dat.Columns.Add("Cust_Id");
            dat.Columns.Add("CustName");
            dat.Columns.Add("Product_Id");
            dat.Columns.Add("Amount");
            dat.Columns.Add("CoApName");
            dat.Columns.Add("CoAppAdd");
            dat.Columns.Add("CoAppPhon");
            dat.Columns.Add("ProcessingFee");
            dat.Columns.Add("ApplicationFee");
            dat.Columns.Add("SecurityFee");
            dat.Columns.Add("SGST");
            dat.Columns.Add("Cess");
            dat.Columns.Add("DisbursementAmt");

            DataRow rw;
            for (int y = (data.Rows.Count - 1); y >= 0; y--)
            {
                rw = dat.NewRow();
                rw["SlNo"] = data.Rows[y]["Slno"];
                rw["Cust_Id"] = data.Rows[y]["CustID"];
                rw["CustName"] = data.Rows[y]["Customer Name"];
                rw["Product_Id"] = data.Rows[y]["ConsumerGoods"];
                rw["Amount"] = data.Rows[y]["Amount"];
                rw["CoApName"] = data.Rows[y]["CoApplicant"];
                rw["CoAppAdd"] = data.Rows[y]["Address"];
                rw["CoAppPhon"] = data.Rows[y]["Mobile"];
                rw["ProcessingFee"] = data.Rows[y]["Insurance Fee"];
                rw["ApplicationFee"] = data.Rows[y]["Documentation Fee"];
                rw["SecurityFee"] = data.Rows[y]["CGST"];
                rw["SGST"] = data.Rows[y]["SGST"];
                rw["Cess"] = data.Rows[y]["Cess"];
                rw["DisbursementAmt"] = data.Rows[y]["Disbursement Amount"];
                dat.Rows.Add(rw);
            }

            cmd.Parameters.AddWithValue("@AdditionalLoaneeTable", dat);

            SqlParameter returnParameter = cmd.Parameters.Add("@ReturnID", SqlDbType.NVarChar, 50);
            returnParameter.Direction = ParameterDirection.Output;
            SqlParameter returnParameter1 = cmd.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 100);
            returnParameter1.Direction = ParameterDirection.Output;
            SqlParameter returnParameter2 = cmd.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 2);
            returnParameter2.Direction = ParameterDirection.Output;
            SqlParameter returnParameter3 = cmd.Parameters.Add("@ReturnIsSplit", SqlDbType.NVarChar, 2);
            returnParameter3.Direction = ParameterDirection.Output;

            cmd.CommandType = CommandType.StoredProcedure;
            connection.Open();
            int i = cmd.ExecuteNonQuery();

            string ReturnMessage = returnParameter1.Value == null ? "" : (string)returnParameter1.Value;
            string ReturnID = returnParameter.Value == null ? "" : (string)returnParameter.Value;
            string ReturnStatus = returnParameter2.Value == null ? "" : (string)returnParameter2.Value;
            //connection.Close();

            SqlCommand cmd1 = new SqlCommand("View_Message_Sp", connection);
            cmd1.Parameters.AddWithValue("@AccNo", ReturnID);
            cmd1.Parameters.AddWithValue("@Flag", "JLGLoan");

            SqlParameter returnParameter4 = cmd1.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 50);
            returnParameter4.Direction = ParameterDirection.Output;
            SqlParameter returnParameter5 = cmd1.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 100);
            returnParameter5.Direction = ParameterDirection.Output;
            SqlParameter returnParameter6 = cmd1.Parameters.Add("@ReturnId", SqlDbType.NVarChar, 2);
            returnParameter6.Direction = ParameterDirection.Output;

            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd1;
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.Fill(dSet);

            //DataTable tb = dSet.Tables[0];
            //DataTable tb1 = dSet.Tables[1];
            //DataTable tb2 = dSet.Tables[2];
            DataTable dt = dSet.Tables[0];
            DataTable dt1 = dSet.Tables[1];
            DataTable dt2 = dSet.Tables[2];

            cmd.CommandType = CommandType.StoredProcedure;
            //connection.Open();
            int j = cmd1.ExecuteNonQuery();

            string ReturnMessage1 = returnParameter4.Value == null ? "" : (string)returnParameter1.Value;
            string ReturnID1 = returnParameter6.Value == null ? "" : (string)returnParameter.Value;
            string ReturnStatus1 = returnParameter5.Value == null ? "" : (string)returnParameter2.Value;
            connection.Close();

            //if (request.IsSplitAcc == "Y")
            //{
            //    DataTable dt = new DataTable();
            //    dt.Columns.Add("Loan Type");
            //    dt.Columns.Add("Scheme");
            //    dt.Columns.Add("Group ID");
            //    dt.Columns.Add("Loan Amount");
            //    dt.Columns.Add("Loan Date");
            //    dt.Columns.Add("Period");
            //    dt.Columns.Add("Period Type");
            //    dt.Columns.Add("Due Date");
            //    dt.Columns.Add("Interest Rate");
            //    dt.Columns.Add("Penal Interest Rate");

            //    DataRow dr;
            //    for (int y = (tb.Rows.Count - 1); y >= 0; y--)
            //    {
            //        dr = dt.NewRow();
            //        dr["Loan Type"] = tb.Rows[y]["Loan Type"];
            //        dr["Scheme"] = tb.Rows[y]["Scheme"];
            //        dr["Group ID"] = tb.Rows[y]["Group ID"];
            //        dr["Loan Amount"] = tb.Rows[y]["Loan Amount"];
            //        dr["Loan Date"] = tb.Rows[y]["Loan Date"];
            //        dr["Period"] = tb.Rows[y]["Period"];
            //        dr["Period Type"] = tb.Rows[y]["Period Type"];
            //        dr["Due Date"] = tb.Rows[y]["Due Date"];
            //        dr["Interest Rate"] = tb.Rows[y]["Interest Rate"];
            //        dr["Penal Interest Rate"] = tb.Rows[y]["Penal Interest Rate"];
            //        dt.Rows.Add(dr);
            //    }

            //    if (i <= 1)
            //        return Json(new { status = 1, msg = ReturnMessage, AccountNo = ReturnID, dt });
            //}
            //else if(request.IsSplitAcc=="N")
            //{
            //    DataTable dt = new DataTable();
            //    dt.Columns.Add("Loan Type");
            //    dt.Columns.Add("Scheme");
            //    dt.Columns.Add("Group ID");
            //    dt.Columns.Add("Loan Amount");
            //    dt.Columns.Add("Loan Date");
            //    dt.Columns.Add("Period");
            //    dt.Columns.Add("Period Type");
            //    dt.Columns.Add("Due Date");
            //    dt.Columns.Add("Interest Rate");
            //    dt.Columns.Add("Penal Interest Rate");

            //    DataRow dr;
            //    for (int y = (tb.Rows.Count - 1); y >= 0; y--)
            //    {
            //        dr = dt.NewRow();
            //        dr["Loan Type"] = tb.Rows[y]["Loan Type"];
            //        dr["Scheme"] = tb.Rows[y]["Scheme"];
            //        dr["Group ID"] = tb.Rows[y]["Group ID"];
            //        dr["Loan Amount"] = tb.Rows[y]["Loan Amount"];
            //        dr["Loan Date"] = tb.Rows[y]["Loan Date"];
            //        dr["Period"] = tb.Rows[y]["Period"];
            //        dr["Period Type"] = tb.Rows[y]["Period Type"];
            //        dr["Due Date"] = tb.Rows[y]["Due Date"];
            //        dr["Interest Rate"] = tb.Rows[y]["Interest Rate"];
            //        dr["Penal Interest Rate"] = tb.Rows[y]["Penal Interest Rate"];
            //        dt.Rows.Add(dr);
            //    }

            //    DataTable dt1 = new DataTable();
            //    dt1.Columns.Add("Transaction No");
            //    dt1.Columns.Add("Scheme");
            //    dt1.Columns.Add("Account No");
            //    dt1.Columns.Add("Gl");
            //    dt1.Columns.Add("Transaction Date");
            //    dt1.Columns.Add("Effective Date");
            //    dt1.Columns.Add("Voucher No");
            //    dt1.Columns.Add("Tran Type");
            //    //dt1.Columns.Add("Interest Rate");
            //    //dt1.Columns.Add("Penal Interest Rate");
            //    DataRow dr1;
            //    for (int y = (tb1.Rows.Count - 1); y >= 0; y--)
            //    {
            //        dr1 = dt1.NewRow();
            //        dr1["Transaction No"] = tb1.Rows[y]["Transaction No"];
            //        dr1["Scheme"] = tb1.Rows[y]["Scheme"];
            //        dr1["Account No"] = tb1.Rows[y]["Account No"];
            //        dr1["Gl"] = tb1.Rows[y]["Gl"];
            //        dr1["Transaction Date"] = tb1.Rows[y]["Transaction Date"];
            //        dr1["Effective Date"] = tb1.Rows[y]["Effective Date"];
            //        dr1["Voucher No"] = tb1.Rows[y]["Voucher No"];
            //        dr1["Tran Type"] = tb1.Rows[y]["Tran Type"];
            //        dt1.Rows.Add(dr1);
            //    }

            //    DataTable dt2 = new DataTable();
            //    dt2.Columns.Add("AccNo");
            //    dt2.Columns.Add("Glcode");
            //    dt2.Columns.Add("Displayname");
            //    dt2.Columns.Add("Sub_TranType");
            //    dt2.Columns.Add("Cash");
            //    dt2.Columns.Add("Transfer");

            //    DataRow dr2;
            //    for (int y = (tb2.Rows.Count - 1); y >= 0; y--)
            //    {
            //        dr2 = dt2.NewRow();
            //        dr2["AccNo"] = tb2.Rows[y]["AccNo"];
            //        dr2["Glcode"] = tb2.Rows[y]["Glcode"];
            //        dr2["Displayname"] = tb2.Rows[y]["Displayname"];
            //        dr2["Sub_TranType"] = tb2.Rows[y]["Sub_TranType"];
            //        dr2["Cash"] = tb2.Rows[y]["Cash"];
            //        dr2["Transfer"] = tb2.Rows[y]["Transfer"];
            //        dt2.Rows.Add(dr2);
            //    }

            //    if (i <= 1)
            //        return Json(new { status = 1, msg = ReturnMessage, AccountNo = ReturnID, dt, dt1, dt2 });
            //}

            if (i <= 1)
                return Json(new { status = 1, msg = ReturnMessage, AccountNo = ReturnID, dt, dt1, dt2 });

            return Json(new { status = 0, msg = "Failed!" });

        }
        public class LoanMasterRequest
        {
            public string Schcode { get; set; } = null;
            public string Brcode { get; set; } = null;
            public string ApplSlno { get; set; } = null;
            public string LoanType { get; set; } = null;
            public string Custid { get; set; } = null;
            public string Group_Id { get; set; } = null;
            public string ShrBrCode { get; set; } = null;
            public string ShrSchCode { get; set; } = null;

            public float LoanAmount { get; set; } = 0;

            public DateTime? LoanDate { get; set; }
            //public string LoanDate { get; set; } = null;
            public float Period { get; set; } = 0;
            public string PeriodType { get; set; } = null;

            public float IntRate { get; set; } = 0;
            public float PenalRate { get; set; } = 0;
            public int InstallmentNo { get; set; } = 0;
            public float InstallmentAmount { get; set; } = 0;
            public int MoratoriumPeriod { get; set; } = 0;

            public int ApprID { get; set; } = 0;
            public string Mainpurpose { get; set; } = null;
            public string Subpurpose { get; set; } = null;

            public string ResNo { get; set; } = null;
            public DateTime? ResDate { get; set; }
            //public string ResDate { get; set; } = null;
            public int LotNo { get; set; } = 0;
            public string CollectionDay { get; set; } = null;
            public string CollectionStaff { get; set; } = null;

            public string Remarks { get; set; } = null;

            public string Bank_Acc_No { get; set; } = null;

            public string EmiType { get; set; } = null;
            public string flag { get; set; } = null;

            public string TranMode { get; set; } = null;
            public string OptionType { get; set; } = null;
            public string IsSplitAcc { get; set; } = null;

            //public DataTable CoApplicant { get; set; }
            public string CoApplicant { get; set; } = null;


        }

        //.........................................................JLGLoanTransaction.........................................................................................................

        [Route("JLGLoanTransaction")]                              //JLG normal and split transactions
        [HttpPost]
        public object JLGLoanTransactionAction(JLGTransactionRequest request)
        {
            //try
            //{
            processManager pm = new processManager();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            //connection.Open();
            DataSet ds = new DataSet();

            // --------------------------------------------------------------------------------
            //string output = JsonConvert.SerializeObject(request);
            //string qry = "INSERT INTO [dbo].[ErrorManager_M_Tbl]([Sp_Name],[ErrorMsg],[SystemDate])VALUES ('test',@ErrorMsg,getdate())";
            //SqlCommand cmd23 = new SqlCommand(qry, connection);
            //cmd23.Parameters.AddWithValue("@ErrorMsg", output);
            //connection.Open();
            //int i1 = cmd23.ExecuteNonQuery();
            //connection.Close();
            // --------------------------------------------------------------------------------

            SqlCommand cmd = new SqlCommand("JLG_Tran_Manager_Sp", connection);
            cmd.Parameters.AddWithValue("@Brcode", request.Brcode);
            cmd.Parameters.AddWithValue("@Tran_no", request.Tran_no);
            cmd.Parameters.AddWithValue("@Schcode", request.Schcode);
            cmd.Parameters.AddWithValue("@Accno", request.Accno);
            cmd.Parameters.AddWithValue("@Trdate", request.Trdate);
            cmd.Parameters.AddWithValue("@Transacteddate", request.Transacteddate);
            cmd.Parameters.AddWithValue("@Effectivedate", request.Effectivedate);
            cmd.Parameters.AddWithValue("@TranType", request.TranType);
            cmd.Parameters.AddWithValue("@SubTranType", request.SubTranType);
            cmd.Parameters.AddWithValue("@Amount", request.Amount);
            cmd.Parameters.AddWithValue("@TransferAccNo", request.TransferAccNo);
            cmd.Parameters.AddWithValue("@Narration", request.Narration);
            cmd.Parameters.AddWithValue("@InstrumentNo", request.InstrumentNo);
            cmd.Parameters.AddWithValue("@InstrumentDate", request.InstrumentDate);
            cmd.Parameters.AddWithValue("@InstrumentType", request.InstrumentType);
            cmd.Parameters.AddWithValue("@MakerId", request.MakerId);
            cmd.Parameters.AddWithValue("@Makingtime", DateTime.Now);
            cmd.Parameters.AddWithValue("@CheckerId", DateTime.Now);
            cmd.Parameters.AddWithValue("@Checkingtime", DateTime.Now);
            cmd.Parameters.AddWithValue("@flag", request.flag);
            cmd.Parameters.AddWithValue("@IsClosing", request.IsClosing);

            string AccountDetails = request.AccountDetails;
            string Charge = request.Charge;
            if (Charge == "[]")
            {
                Charge = "";
            }
            DataTable data = (DataTable)JsonConvert.DeserializeObject(AccountDetails, (typeof(DataTable)));
            DataTable dtCharge = (DataTable)JsonConvert.DeserializeObject(Charge, (typeof(DataTable)));

            if (request.Ln_Type == "SPLIT" && request.SubTranType == "Cr")
            {
                DataTable SplitCr = new DataTable();
                SplitCr.Columns.Add("AccNo");
                SplitCr.Columns.Add("Cust_Id");
                SplitCr.Columns.Add("Principal");
                SplitCr.Columns.Add("Interest");
                SplitCr.Columns.Add("PenalInterest");
                SplitCr.Columns.Add("TotalInterest");
                SplitCr.Columns.Add("Remittance");
                SplitCr.Columns.Add("IsClosing");

                DataRow rw;
                for (int x = (data.Rows.Count - 1); x >= 0; x--)
                {
                    rw = SplitCr.NewRow();
                    rw["AccNo"] = data.Rows[x]["AccountNo"];
                    rw["Cust_Id"] = data.Rows[x]["CustId"];
                    rw["Principal"] = data.Rows[x]["PrincipalBlnc"];
                    rw["Interest"] = data.Rows[x]["Interest"];
                    rw["PenalInterest"] = data.Rows[x]["PenalInterest"];
                    rw["TotalInterest"] = data.Rows[x]["TotalInterest"];
                    rw["Remittance"] = data.Rows[x]["Remittance"];
                    rw["IsClosing"] = data.Rows[x]["Closing"];
                    SplitCr.Rows.Add(rw);
                }
                cmd.Parameters.AddWithValue("@SplitAccTable", SplitCr);      //8columns
                cmd.Parameters.AddWithValue("@ChargeTable", dtCharge);                //7columns
            }

            else if (request.Ln_Type == "SPLIT" && request.SubTranType == "Dr")
            {
                DataTable SplitDr = new DataTable();
                SplitDr.Columns.Add("AccNo");
                SplitDr.Columns.Add("Cust_Id");
                SplitDr.Columns.Add("Amount");

                DataRow rw;
                for (int x = (data.Rows.Count - 1); x >= 0; x--)
                {
                    rw = SplitDr.NewRow();
                    rw["AccNo"] = data.Rows[x]["AccNo"];
                    rw["Cust_Id"] = data.Rows[x]["Cust_Id"];
                    rw["Amount"] = data.Rows[x]["Amount"];
                    SplitDr.Rows.Add(rw);
                }

                cmd.Parameters.AddWithValue("@SplitPayTable", SplitDr);      //3Columns
            }

            else
            {
                DataTable Normal = new DataTable();
                Normal.Columns.Add("Cust_Id");
                Normal.Columns.Add("Principal");
                Normal.Columns.Add("Interest");
                Normal.Columns.Add("PenalInterest");
                Normal.Columns.Add("TotalInterest");
                Normal.Columns.Add("Remittance");
                Normal.Columns.Add("IsClosing");

                DataRow rw;
                for (int x = (data.Rows.Count - 1); x >= 0; x--)
                {
                    rw = Normal.NewRow();
                    rw["Cust_Id"] = data.Rows[x]["CustId"];
                    rw["Principal"] = data.Rows[x]["PrincipalBlnc"];
                    rw["Interest"] = data.Rows[x]["Interest"];
                    rw["PenalInterest"] = data.Rows[x]["PenalInterest"];
                    rw["TotalInterest"] = data.Rows[x]["TotalInterest"];
                    rw["Remittance"] = data.Rows[x]["Remittance"];
                    rw["IsClosing"] = data.Rows[x]["Closing"];
                    Normal.Rows.Add(rw);
                }

                cmd.Parameters.AddWithValue("@RemittanceTable", Normal);    //7columns
            }


            SqlParameter returnParameter = cmd.Parameters.Add("@ReturnID", SqlDbType.NVarChar, 50);
            returnParameter.Direction = ParameterDirection.Output;
            SqlParameter returnParameter1 = cmd.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 100);
            returnParameter1.Direction = ParameterDirection.Output;
            SqlParameter returnParameter2 = cmd.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 2);
            returnParameter2.Direction = ParameterDirection.Output;

            cmd.CommandType = CommandType.StoredProcedure;
            connection.Open();
            int i = cmd.ExecuteNonQuery();

            string ReturnMessage = returnParameter1.Value == null ? "" : (string)returnParameter1.Value;
            string ReturnID = returnParameter.Value == null ? "" : (string)returnParameter.Value;
            string ReturnStatus = returnParameter2.Value == null ? "" : (string)returnParameter2.Value;
            string msg = "Transaction Successfull";
            //connection.Close();  

            SqlCommand cmd1 = new SqlCommand("View_Message_Sp", connection);
            cmd1.Parameters.AddWithValue("@AccNo", request.Accno);
            cmd1.Parameters.AddWithValue("@Flag", "JLGTransaction");
            cmd1.Parameters.AddWithValue("@Tran_Id", ReturnID);

            SqlParameter returnParameter4 = cmd1.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 50);
            returnParameter4.Direction = ParameterDirection.Output;
            SqlParameter returnParameter5 = cmd1.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 100);
            returnParameter5.Direction = ParameterDirection.Output;
            SqlParameter returnParameter6 = cmd1.Parameters.Add("@ReturnId", SqlDbType.NVarChar, 2);
            returnParameter6.Direction = ParameterDirection.Output;

            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd1;
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.Fill(dSet);
            DataTable dt = dSet.Tables[0];
            //DataTable dt1 = dSet.Tables[1];
            //DataTable dt2 = dSet.Tables[2];
            //DataTable dt3 = dSet.Tables[3];

            cmd.CommandType = CommandType.StoredProcedure;
            //connection.Open();
            int j = cmd1.ExecuteNonQuery();

            string ReturnMessage1 = returnParameter4.Value == null ? "" : (string)returnParameter1.Value;
            string ReturnID1 = returnParameter6.Value == null ? "" : (string)returnParameter.Value;
            string ReturnStatus1 = returnParameter5.Value == null ? "" : (string)returnParameter2.Value;
            connection.Close();

            if (i <= 1)
                return Json(new { status = 1, msg = msg, Id = ReturnID, dt });
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            return Json(new { status = 0, msg = "Failed!" });
        }

        public class JLGTransactionRequest
        {
            public string Ln_Type { get; set; }
            public string Brcode { get; set; } = null;
            public string Tran_no { get; set; } = null;
            public string Schcode { get; set; } = null;
            public string Accno { get; set; } = null;
            public DateTime? Trdate { get; set; }
            public DateTime? Transacteddate { get; set; }
            public DateTime? Effectivedate { get; set; }
            public string TranType { get; set; } = null;
            public string SubTranType { get; set; } = null;
            public float Amount { get; set; } = 0;
            public string TransferAccNo { get; set; } = null;
            public string Narration { get; set; } = null;
            public string InstrumentNo { get; set; } = null;
            public DateTime? InstrumentDate { get; set; }
            public string InstrumentType { get; set; } = null;
            public string MakerId { get; set; } = null;
            public DateTime? Makingtime { get; set; }
            public string CheckerId { get; set; } = null;
            public DateTime? Checkingtime { get; set; }
            public string flag { get; set; } = null;
            public string IsClosing { get; set; } = null;
            //public DataTable table { get; set; } = null;
            //public DataTable AccountDetails { get; set; } = null;                   

            //public DataTable Charge { get; set; } = null;
            public string AccountDetails { get; set; } = null;

            public string Charge { get; set; } = null;

        }

        //.........................................................JLGSplitTransaction........................................................................................................

        [Route("JLGSplitTransaction")]                             //not using
        [HttpPost]
        public object JLGSplitTransactionAction(JLGSplitTransactionRequest request)
        {
            //try
            //{
            processManager pm = new processManager();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            //connection.Open();
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand("JLG_Tran_Manager_Sp", connection);
            cmd.Parameters.AddWithValue("@Brcode", request.Brcode);
            cmd.Parameters.AddWithValue("@Tran_no", request.Tran_no);
            cmd.Parameters.AddWithValue("@Schcode", request.Schcode);
            cmd.Parameters.AddWithValue("@Accno", request.Accno);
            cmd.Parameters.AddWithValue("@Trdate", request.Trdate);
            cmd.Parameters.AddWithValue("@Transacteddate", request.Transacteddate);
            cmd.Parameters.AddWithValue("@Effectivedate", request.Effectivedate);
            cmd.Parameters.AddWithValue("@TranType", request.TranType);
            cmd.Parameters.AddWithValue("@SubTranType", request.SubTranType);
            cmd.Parameters.AddWithValue("@Amount", request.Amount);
            cmd.Parameters.AddWithValue("@TransferAccNo", request.TransferAccNo);
            cmd.Parameters.AddWithValue("@Narration", request.Narration);
            cmd.Parameters.AddWithValue("@InstrumentNo", request.InstrumentNo);
            cmd.Parameters.AddWithValue("@InstrumentDate", request.InstrumentDate);
            cmd.Parameters.AddWithValue("@InstrumentType", request.InstrumentType);
            cmd.Parameters.AddWithValue("@MakerId", request.MakerId);
            cmd.Parameters.AddWithValue("@Makingtime", DateTime.Now);
            cmd.Parameters.AddWithValue("@CheckerId", DateTime.Now);
            cmd.Parameters.AddWithValue("@Checkingtime", DateTime.Now);
            cmd.Parameters.AddWithValue("@flag", request.flag);
            cmd.Parameters.AddWithValue("@IsClosing", request.IsClosing);

            cmd.Parameters.AddWithValue("@SplitAccTable", request.Cr);      //8columns
            cmd.Parameters.AddWithValue("@SplitPayTable", request.Dr);      //3Columns
            cmd.Parameters.AddWithValue("@ChargeTable", request.table2);    //7columns

            SqlParameter returnParameter = cmd.Parameters.Add("@ReturnID", SqlDbType.NVarChar, 50);
            returnParameter.Direction = ParameterDirection.Output;
            SqlParameter returnParameter1 = cmd.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 100);
            returnParameter1.Direction = ParameterDirection.Output;
            SqlParameter returnParameter2 = cmd.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 2);
            returnParameter2.Direction = ParameterDirection.Output;

            cmd.CommandType = CommandType.StoredProcedure;
            connection.Open();
            int i = cmd.ExecuteNonQuery();

            string ReturnMessage = returnParameter1.Value == null ? "" : (string)returnParameter1.Value;
            string ReturnID = returnParameter.Value == null ? "" : (string)returnParameter.Value;
            string ReturnStatus = returnParameter2.Value == null ? "" : (string)returnParameter2.Value;
            string msg = "Transaction Successfull";
            connection.Close();
            if (i <= 1)
                return Json(new { status = 1, msg = msg, Id = ReturnID, Status = ReturnStatus });
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            return Json(new { status = 0, msg = "Failed!" });
        }

        public class JLGSplitTransactionRequest
        {
            public string Brcode { get; set; } = null;
            public string Tran_no { get; set; } = null;
            public string Schcode { get; set; } = null;
            public string Accno { get; set; } = null;
            public DateTime? Trdate { get; set; }
            public DateTime? Transacteddate { get; set; }
            public DateTime? Effectivedate { get; set; }
            public string TranType { get; set; } = null;
            public string SubTranType { get; set; } = null;
            public float Amount { get; set; } = 0;
            public string TransferAccNo { get; set; } = null;
            public string Narration { get; set; } = null;
            public string InstrumentNo { get; set; } = null;
            public DateTime? InstrumentDate { get; set; }
            public string InstrumentType { get; set; } = null;
            public string MakerId { get; set; } = null;
            public DateTime? Makingtime { get; set; }
            public string CheckerId { get; set; } = null;
            public DateTime? Checkingtime { get; set; }
            public string flag { get; set; } = null;
            public string IsClosing { get; set; } = null;
            public DataTable Cr { get; set; }
            public DataTable Dr { get; set; } = null;
            public DataTable table2 { get; set; } = null;
        }

        //.........................................................HouseVisitChecklist........................................................................................................


        [Route("HouseVisitChecklist")]
        [HttpPost]
        public object HouseVisitChecklistAction(HouseVisitRequest request)
        {
            try
            {
                //DataTable HouseVisitChild = request.HouseVisitChild;
                DataTable HouseVisitChild = new DataTable();
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                SqlCommand cmd = new SqlCommand("JLG_House_Visit_Checklist_Sp", connection);
                cmd.Parameters.AddWithValue("@BranchId", request.Brcode);
                cmd.Parameters.AddWithValue("@JLG_CenterCode", request.CenterCode);
                cmd.Parameters.AddWithValue("@JLG_GroupCode", request.GroupCode);
                cmd.Parameters.AddWithValue("@Area", request.Area);
                cmd.Parameters.AddWithValue("@Making_Time", DateTime.Now);
                cmd.Parameters.AddWithValue("@Date", request.Date);
                cmd.Parameters.AddWithValue("@CGT_Day1_Date", request.CGTDay1);
                cmd.Parameters.AddWithValue("@CGT_Day2_Date", request.CGTDay2);
                cmd.Parameters.AddWithValue("@House_Visit_Date", request.HouseVisitDate);
                cmd.Parameters.AddWithValue("@GRT_Date", request.GRTDate);

                string physical_verfctn = request.physical_verfctn;
                string kyc_verfctn = request.kyc_verfctn;
                string purpose_of_loan = request.purpose_of_loan;
                string occuptn_Income_verfctn = request.occuptn_Income_verfctn;
                string group_guarantee = request.group_guarantee;
                string outside_borrowings = request.outside_borrowings;
                string ClientList = request.ClientList;

                string[] pv1 = physical_verfctn.Split(',');
                string[] kv1 = kyc_verfctn.Split(',');
                string[] pl1 = purpose_of_loan.Split(',');
                string[] iv1 = occuptn_Income_verfctn.Split(',');
                string[] gg1 = group_guarantee.Split(',');
                string[] ob1 = outside_borrowings.Split(',');
                string[] cl1 = ClientList.Split(',');

                //DataTable pv1 = (DataTable)JsonConvert.DeserializeObject(physical_verfctn, (typeof(DataTable)));
                //DataTable kv1 = (DataTable)JsonConvert.DeserializeObject(kyc_verfctn, (typeof(DataTable)));
                //DataTable pl1 = (DataTable)JsonConvert.DeserializeObject(purpose_of_loan, (typeof(DataTable)));
                //DataTable iv1 = (DataTable)JsonConvert.DeserializeObject(occuptn_Income_verfctn, (typeof(DataTable)));
                //DataTable gg1 = (DataTable)JsonConvert.DeserializeObject(group_guarantee, (typeof(DataTable)));
                //DataTable ob1 = (DataTable)JsonConvert.DeserializeObject(outside_borrowings, (typeof(DataTable)));
                //DataTable cl1 = (DataTable)JsonConvert.DeserializeObject(ClientList, (typeof(DataTable)));

                HouseVisitChild.Columns.Add("physical_verfctn", typeof(string));
                HouseVisitChild.Columns.Add("kyc_verfctn", typeof(string));
                HouseVisitChild.Columns.Add("purpose_of_loan", typeof(string));
                HouseVisitChild.Columns.Add("occuptn_Income_verfctn", typeof(string));
                HouseVisitChild.Columns.Add("group_guarantee", typeof(string));
                HouseVisitChild.Columns.Add("outside_borrowings", typeof(string));
                //string[] physical_verfctn = request.physical_verfctn.Split(',');
                //string[] kyc_verfctn = request.kyc_verfctn.Split(',');
                //string[] purpose_of_loan = request.purpose_of_loan.Split(',');
                //string[] occuptn_Income_verfctn = request.occuptn_Income_verfctn.Split(',');
                //string[] group_guarantee = request.group_guarantee.Split(',');
                //string[] outside_borrowings = request.outside_borrowings.Split(',');
                //string[] ClientList = request.ClientList.Split(',');

                string Y = "Y";
                string N = "N";

                DataRow rw;

                for (int p = 0, q = 0, r = 0, s = 0, t = 0, u = 0; p < pv1.Length || q < kv1.Length || r < pl1.Length || s < iv1.Length || t < gg1.Length || u < ob1.Length; p++, q++, r++, s++, t++, u++)
                //for (int p = 0, q = 0, r = 0, s = 0, t = 0, u = 0; p < pv1.Rows.Count || q < kv1.Rows.Count || r < pl1.Rows.Count || s < iv1.Rows.Count || t < gg1.Rows.Count || u < ob1.Rows.Count; p++, q++, r++, s++, t++, u++)
                {
                    rw = HouseVisitChild.NewRow();
                    if (p >= pv1.Length)
                    //if (p >= pv1.Rows.Count)
                    {
                        rw["physical_verfctn"] = null;

                    }
                    else
                        rw["physical_verfctn"] = Regex.Replace(pv1[p].ToString(), "[^0-9]", "");
                    //rw["physical_verfctn"] = pv1.Rows[p]["Cust_Id"].ToString();

                    if (q >= kv1.Length)
                    //if (q >= kv1.Rows.Count)
                    {
                        rw["kyc_verfctn"] = null;

                    }
                    else
                        rw["kyc_verfctn"] = Regex.Replace(kv1[q].ToString(), "[^0-9]", "");
                    //rw["kyc_verfctn"] = kv1.Rows[q]["Cust_Id"].ToString();

                    if (r >= pl1.Length)
                    //if (r >= pl1.Rows.Count)
                    {
                        rw["purpose_of_loan"] = null;

                    }
                    else
                        rw["purpose_of_loan"] = Regex.Replace(pl1[r].ToString(), "[^0-9]", "");
                    //rw["purpose_of_loan"] = pl1.Rows[r]["Cust_Id"].ToString();

                    if (s >= iv1.Length)
                    //if (s >= iv1.Rows.Count)
                    {
                        rw["occuptn_Income_verfctn"] = null;

                    }
                    else
                        rw["occuptn_Income_verfctn"] = Regex.Replace(iv1[s].ToString(), "[^0-9]", "");
                    //rw["occuptn_Income_verfctn"] = iv1.Rows[s]["Cust_Id"].ToString();

                    if (t >= gg1.Length)
                    //if (t >= gg1.Rows.Count)
                    {
                        rw["group_guarantee"] = null;

                    }
                    else
                        rw["group_guarantee"] = Regex.Replace(gg1[t].ToString(), "[^0-9]", "");
                    //rw["group_guarantee"] = gg1.Rows[t]["Cust_Id"].ToString();

                    if (u >= ob1.Length)
                    //if (u >= ob1.Rows.Count)
                    {
                        rw["outside_borrowings"] = null;

                    }
                    else
                        rw["outside_borrowings"] = Regex.Replace(ob1[u].ToString(), "[^0-9]", "");
                    //rw["outside_borrowings"] = ob1.Rows[u]["Cust_Id"].ToString();

                    HouseVisitChild.Rows.Add(rw);
                }

                DataTable dt = new DataTable();
                dt.Columns.Add("Cust_Id");
                dt.Columns.Add("House_Verification");
                dt.Columns.Add("KYC_Verification");
                dt.Columns.Add("New_Loan_Purpose");
                dt.Columns.Add("Verify_Occup_Income");
                dt.Columns.Add("Group_Gurantee");
                dt.Columns.Add("Outside_Borrowings");

                DataRow row;
                for (int x = 0; x < cl1.Length; x++)
                //for (int x = 0; x < cl1.Rows.Count; x++)
                {
                    //string cl2 = Regex.Replace(cl1[x].ToString(), "[^0-9]", "");
                    row = dt.NewRow();
                    row["Cust_Id"] = Regex.Replace(cl1[x].ToString(), "[^0-9]", "");
                    //row["Cust_Id"] = cl1.Rows[x]["Cust_Id"].ToString();
                    row["House_Verification"] = N;
                    row["KYC_Verification"] = N;
                    row["New_Loan_Purpose"] = N;
                    row["Verify_Occup_Income"] = N;
                    row["Group_Gurantee"] = N;
                    row["Outside_Borrowings"] = N;
                    dt.Rows.Add(row);
                }

                for (int y = (HouseVisitChild.Rows.Count - 1); y >= 0; y--)
                {
                    string pv = HouseVisitChild.Rows[y]["physical_verfctn"].ToString();
                    string kv = HouseVisitChild.Rows[y]["kyc_verfctn"].ToString();
                    string pl = HouseVisitChild.Rows[y]["purpose_of_loan"].ToString();
                    string iv = HouseVisitChild.Rows[y]["occuptn_Income_verfctn"].ToString();
                    string gg = HouseVisitChild.Rows[y]["group_guarantee"].ToString();
                    string ob = HouseVisitChild.Rows[y]["outside_borrowings"].ToString();
                    if (pv != "")
                    {
                        foreach (DataRow row1 in dt.Rows)
                        {
                            if (row1["Cust_Id"].ToString() == pv)
                            {
                                row1["House_Verification"] = Y;
                            }
                        }
                    }
                    if (kv != "")
                    {
                        foreach (DataRow row1 in dt.Rows)
                        {
                            if (row1["Cust_Id"].ToString() == kv)
                            {
                                row1["KYC_Verification"] = Y;
                            }
                        }
                    }
                    if (pl != "")
                    {
                        foreach (DataRow row1 in dt.Rows)
                        {
                            if (row1["Cust_Id"].ToString() == pl)
                            {
                                row1["New_Loan_Purpose"] = Y;
                            }
                        }
                    }
                    if (iv != "")
                    {
                        foreach (DataRow row1 in dt.Rows)
                        {
                            if (row1["Cust_Id"].ToString() == iv)
                            {
                                row1["Verify_Occup_Income"] = Y;
                            }
                        }
                    }
                    if (gg != "")
                    {
                        foreach (DataRow row1 in dt.Rows)
                        {
                            if (row1["Cust_Id"].ToString() == gg)
                            {
                                row1["Group_Gurantee"] = Y;
                            }
                        }
                    }
                    if (ob != "")
                    {
                        foreach (DataRow row1 in dt.Rows)
                        {
                            if (row1["Cust_Id"].ToString() == ob)
                            {
                                row1["Outside_Borrowings"] = Y;
                            }
                        }
                    }
                }
                //dt = (DataTable)JsonConvert.DeserializeObject(HouseVisitRequest, (typeof(DataTable)));
                //DataTable dt1 = (DataTable)JsonConvert.DeserializeObject(json, (typeof(DataTable)));

                cmd.Parameters.AddWithValue("@HouseVisitChild", dt);
                cmd.Parameters.AddWithValue("@flag", "INSERT");

                SqlParameter returnParameter = cmd.Parameters.Add("@ReturnID", SqlDbType.NVarChar, 50);
                returnParameter.Direction = ParameterDirection.Output;
                SqlParameter returnParameter1 = cmd.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 100);
                returnParameter1.Direction = ParameterDirection.Output;
                SqlParameter returnParameter2 = cmd.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 2);
                returnParameter2.Direction = ParameterDirection.Output;

                cmd.CommandType = CommandType.StoredProcedure;
                connection.Open();
                int i = cmd.ExecuteNonQuery();

                string ReturnMessage = returnParameter1.Value == null ? "" : (string)returnParameter1.Value;
                string ReturnID = returnParameter.Value == null ? "" : (string)returnParameter.Value;
                string ReturnStatus = returnParameter2.Value == null ? "" : (string)returnParameter2.Value;

                connection.Close();
                if (i <= 1)
                    return Json(new { status = 1, Id = ReturnID, Status = ReturnStatus, msg = ReturnMessage });

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(new { status = 0, msg = "Error, Unable to Save Data!" });
        }

        public class HouseVisitRequest
        {
            public string Brcode { get; set; } = null;
            public string Area { get; set; } = null;
            public string CenterCode { get; set; } = null;
            public string GroupCode { get; set; } = null;
            public DateTime? Date { get; set; }
            public DateTime? CGTDay1 { get; set; }
            public DateTime? CGTDay2 { get; set; }
            public DateTime? HouseVisitDate { get; set; }
            public DateTime? GRTDate { get; set; }
            //public DataTable HouseVisitChild { get; set; } = null;
            public string physical_verfctn { get; set; } = null;
            public string kyc_verfctn { get; set; } = null;
            public string purpose_of_loan { get; set; } = null;
            public string occuptn_Income_verfctn { get; set; } = null;
            public string group_guarantee { get; set; } = null;
            public string outside_borrowings { get; set; } = null;
            public string ClientList { get; set; } = null;

        }

        //.........................................................JLGHouseVisitList..........................................................................................................

        [Route("JLGHouseVisitList")]
        [HttpGet]
        public object JLGHouseVisitListAction()
        {

            processManager pm = new processManager();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            string sql = "select Cust_Id,House_Verification,KYC_Verification,New_Loan_Purpose,Verify_Occup_Income,Group_Gurantee,Outside_Borrowings from JLG_HouseVisit_Checklist_C_Tbl";
            SqlCommand comm = new SqlCommand(sql, connection);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            if (dTable.Rows.Count > 0)
                return Json(new { status = 1, data = dTable });

            return Json(new { status = 0, msg = "No Data's Found!" });
        }


        //.........................................................JLGLoanClosing.............................................................................................................

        //[Route("JLGClosing")]
        //[HttpPost]
        //public object JLGClosingAction(JLGClosingRequest request)
        //{
        //    //try
        //    //{
        //        processManager pm = new processManager();
        //        ConnectionClass cc = new ConnectionClass();
        //        SqlConnection connection = cc.getConnection();
        //        SqlCommand cmd = new SqlCommand("JLG_Closing_Manager_Sp", connection);
        //        cmd.Parameters.AddWithValue("@Accno", request.Accno);
        //        cmd.Parameters.AddWithValue("@Closingdate", DateTime.Now);
        //        cmd.Parameters.AddWithValue("@flag", "Is_Closing");
        //        cmd.Parameters.AddWithValue("@Branch", request.Brcode);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        connection.Open();
        //        int i = cmd.ExecuteNonQuery();
        //        string msg = "Account Closed";
        //        connection.Close();
        //        if (i >= 1)
        //            return Json(new { status = 1, msg = msg });
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    throw ex;
        //    //}
        //    return Json(new { status = 0, msg = "Failed!" });
        //}

        //public class JLGClosingRequest
        //{
        //    public string Accno { get; set; } = null;
        //    public DateTime? ClosingDate { get; set; }
        //    //public string flag { get; set; } = null;
        //    public string Brcode { get; set; } = null;
        //}

        //.........................................................JLGPending.................................................................................................................

        [Route("JLGPending")]
        [HttpPost]
        public object JLGPendingAction(JLGPendingRequest request)
        {
            try
            {
                if (request.BranchCode != "")
                {
                    processManager pm = new processManager();
                    ConnectionClass cc = new ConnectionClass();
                    SqlConnection connection = cc.getConnection();
                    //string sql = "select j.Ln_GlobalAccNo as 'AccountNo',j.Ln_Type,b.Branch_Name,j.Ln_PeriodType,j.Ln_Mainpurpose,j.Ln_Subpurpose,g.JLG_GroupName from JLG_Loan_Master_M_Tbl j inner join Gen_BranchRegistration_M_Tbl b on j.Br_Code=b.Branch_Code inner join JLG_Group_M_Tbl g on j.Group_Id=g.JLG_GroupCode where j.Authorised='N' and j.Ln_Status is null and j.Br_Code=@Br_code";
                    //SqlCommand comm = new SqlCommand(sql, connection);
                    SqlCommand comm = new SqlCommand("JLG_Loan_Master_Manager_View_Sp", connection);
                    comm.Parameters.AddWithValue("@Br_code", request.BranchCode);
                    comm.Parameters.AddWithValue("@Flag", "ByBranch");
                    comm.Parameters.AddWithValue("@UserRole", "AIU");
                    DataSet dSet = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = comm;
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.Fill(dSet);
                    DataTable dTable = dSet.Tables[0];
                    dTable.Columns.Remove("FromPage");
                    if (dTable.Rows.Count > 0)
                        return Json(new { status = 1, data = dTable });

                    return Json(new { status = 0, msg = "The Pending List is Empty!" });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(new { status = 0, msg = "BranchCode Cannot be Empty!" });
        }

        public class JLGPendingRequest
        {
            public string BranchCode { get; set; } = null;
        }

        //.........................................................JLGLoanRemove..............................................................................................................

        [Route("JLGLoanRemove")]
        [HttpPost]
        public object JLGLoanRemoveAction(JLGLoanRemoveRequest request)
        {
            try
            {
                if (request.BranchCode != "" && request.Acc_No != "")
                {
                    processManager pm = new processManager();
                    ConnectionClass cc = new ConnectionClass();
                    SqlConnection connection = cc.getConnection();
                    string sql1 = "select * from JLG_Loan_Master_M_Tbl where Ln_GlobalAccNo=@acno and Br_Code=@brcode";
                    SqlCommand cmd = new SqlCommand(sql1, connection);
                    cmd.Parameters.AddWithValue("@acno", request.Acc_No);
                    cmd.Parameters.AddWithValue("@brcode", request.BranchCode);
                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = cmd;
                    da.Fill(ds);
                    DataTable dTable = ds.Tables[0];

                    connection.Open();
                    string sql = "update JLG_Loan_Master_M_Tbl set Authorised='D' where Ln_GlobalAccNo=@accno and Br_Code=@brcode";
                    SqlCommand comm = new SqlCommand(sql, connection);
                    comm.Parameters.AddWithValue("@brcode", request.BranchCode);
                    comm.Parameters.AddWithValue("@accno", request.Acc_No);
                    int i = comm.ExecuteNonQuery();
                    connection.Close();
                    if (dTable.Rows.Count <= 0)
                        return Json(new { status = 0, msg = "BranchCode or AccNo does not exist!" });
                    if (dTable.Rows[0]["Authorised"].ToString() == "D")
                        return Json(new { status = 0, msg = "This Account is already removed" });

                    if (i >= 1)
                        return Json(new { status = 1, msg = "Account Removed" });

                    return Json(new { status = 0, msg = "BranchCode or AccNo does not exist!" });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Json(new { status = 0, msg = "BranchCode and AccNo Cannot be Empty!" });
        }

        public class JLGLoanRemoveRequest
        {
            public string BranchCode { get; set; } = null;
            public string Acc_No { get; set; } = null;
        }

        //.........................................................JLGTransGroupSelect...................................................................................................................

        [Route("JLGTransGroupSelect")]
        [HttpPost]
        public object JLGTransGroupSelectAction(JLGTransGroupSelectRequest request)
        {
            try
            {
                if (request.Accno != "" && request.SubTranType != "")
                {
                    processManager pm = new processManager();
                    ConnectionClass cc = new ConnectionClass();
                    SqlConnection connection = cc.getConnection();
                    //--------------------------------------------------------------------------------
                    //string output = JsonConvert.SerializeObject(request);
                    //string qry = "INSERT INTO [dbo].[ErrorManager_M_Tbl]([Sp_Name],[ErrorMsg],[SystemDate])VALUES ('test',@ErrorMsg,getdate())";
                    //SqlCommand cmd23 = new SqlCommand(qry, connection);
                    //cmd23.Parameters.AddWithValue("@ErrorMsg", output);
                    //connection.Open();
                    //int i1 = cmd23.ExecuteNonQuery();
                    //connection.Close();
                    //--------------------------------------------------------------------------------
                    SqlCommand cmd = new SqlCommand("JLG_TranAccountNo_Select_Sp", connection);
                    cmd.Parameters.AddWithValue("@Searchkey", request.Accno);
                    //cmd.Parameters.AddWithValue("@Searchkey", request.SearchKey);
                    cmd.Parameters.AddWithValue("@Flag", "JLGFETCH_APP");
                    cmd.Parameters.AddWithValue("@DemandDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@SubTranType", request.SubTranType);
                    //cmd.Parameters.AddWithValue("@Branch", request.Brcode);
                    //cmd.Parameters.AddWithValue("@IsSplitAcc", "N");
                    SqlDataAdapter sdr = new SqlDataAdapter();
                    //DataTable gh = new DataTable();
                    DataSet ds = new DataSet();
                    sdr.SelectCommand = cmd;
                    sdr.SelectCommand.CommandType = CommandType.StoredProcedure;
                    sdr.Fill(ds);
                    DataTable gh = ds.Tables[0];
                    DataTable jh = ds.Tables[1];
                    if (gh.Rows.Count > 0)
                        return Json(new { status = 1, data = gh, dat = jh });

                    return Json(new { status = 0, msg = "Account No does not exist!" });
                }
            }
            catch   //(Exception ex)
            {
                //throw ex;
                return Json(new { status = 0, msg = "Invalid Account!" });
            }
            return Json(new { status = 0, msg = "Account Number and Transaction Type Cannot be empty!" });
        }

        public class JLGTransGroupSelectRequest
        {
            public string Accno { get; set; } = null;
            //public string SearchKey { get; set; } = null;
            //public DateTime? DemandDate { get; set; }
            public string SubTranType { get; set; } = null;
            //public string Brcode { get; set; } = null;
        }

        //.........................................................JLGFetchAccNo..............................................................................................................

        [Route("JLGFetchAccNo")]
        [HttpPost]
        public object JLGFetchAccNoAction(JLGFetchAccNoRequest request)
        {
            try
            {
                if (request.Br_Code != "")
                {
                    processManager pm = new processManager();
                    ConnectionClass cc = new ConnectionClass();
                    SqlConnection connection = cc.getConnection();
                    //string sql = "select j.Ln_GlobalAccNo,g.JLG_GroupCode,g.JLG_GroupName from JLG_Loan_Master_M_Tbl j inner join JLG_Group_M_Tbl g on j.Br_Code=g.Br_Code where j.Br_Code=@Branch";
                    //SqlCommand comm = new SqlCommand(sql, connection);

                    //string sql = "select distinct top 100 gac.Global_Acc_No as 'Ln_GlobalAccNo',(select rf.Name from Gen_RefCode_M_Tbl rf where rf.Code = (select schm.Sch_Type from Gen_SchemeMaster_P_Tbl schm where schm.Sch_Code = gac.Sch_Code)) as 'Type',(select scm.Sch_Name from Gen_SchemeMaster_P_Tbl scm where scm.Sch_Code = gac.Sch_Code) as 'Scheme',g.JLG_GroupCode,g.JLG_GroupName,gac.Sch_Code as 'Scheme code',gac.Br_Code as 'Branch Code',(select scm.Sch_Category from Gen_SchemeMaster_P_Tbl scm where scm.Sch_Code = gac.Sch_Code) as 'Scheme Category' from Gen_GlobalAccNo_M_Tbl gac inner join JLG_Group_C_Tbl j on gac.Cust_Id = j.JLG_GroupCode inner join JLG_Group_M_Tbl g on gac.Cust_Id = g.JLG_GroupCode left join Cust_Master_M_Tbl cm on cm.Cust_Id = j.CustID where gac.Status is null and gac.Authorised = 'Y' and(gac.Global_Acc_No like @Searchkey + '%' or gac.Global_Acc_No like '%' + @Searchkey) and gac.Br_Code=@Branch";
                    string sql = "  select j.Ln_GlobalAccNo,g.Sch_Type as 'Type',g.Sch_Name as 'Scheme',m.JLG_GroupCode,m.JLG_GroupName,j.Sch_Code as 'Scheme code',j.Br_Code as 'Branch Code',g.Sch_Category as 'Scheme Category' from JLG_Loan_Master_M_Tbl j inner join Gen_SchemeMaster_P_Tbl g on j.Sch_Code=g.Sch_Code inner join JLG_Group_M_Tbl m on j.Group_Id=m.JLG_GroupCode where j.Ln_Status is NULL and j.Authorised='Y' and (j.Ln_GlobalAccNo like @Searchkey + '%' or j.Ln_GlobalAccNo like '%' + @Searchkey) or (m.JLG_GroupName like @Searchkey + '%' or m.JLG_GroupName like '%' + @Searchkey) and j.Br_Code=@Branch";
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    //SqlCommand cmd = new SqlCommand("JLG_TranAccountNo_Select_Sp", connection);

                    if (request.Searchkey == "null" || request.Searchkey == "string")
                        request.Searchkey = "";

                    cmd.Parameters.AddWithValue("@Searchkey", request.Searchkey);
                    //cmd.Parameters.AddWithValue("@Searchtype", request.Searchtype);
                    //cmd.Parameters.AddWithValue("@Flag", "JLGSEARCH");
                    //cmd.Parameters.AddWithValue("@DemandDate", DateTime.Now);               
                    cmd.Parameters.AddWithValue("@Branch", request.Br_Code);

                    DataSet dSet = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = cmd;
                    //da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.Fill(dSet);
                    DataTable dTable = dSet.Tables[0];
                    if (dTable.Rows.Count > 0)
                        return Json(new { status = 1, data = dTable });

                    return Json(new { status = 0, msg = "BranchCode does not exist!" });
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //return Json(new { status = 0, msg = "Invalid Account!" });
            }
            return Json(new { status = 0, msg = "BranchCode Cannot be Empty!" });
        }

        public class JLGFetchAccNoRequest
        {
            public string Br_Code { get; set; } = null;
            public string Searchkey { get; set; } = null;
            public string Searchtype { get; set; } = null;
        }

        //.........................................................RefCodeMaster..............................................................................................................

        [Route("RefCodeMaster")]
        [HttpGet]
        public object RefCodeMaster()
        {
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            string sql = " select m.Sch_Code,m.Sch_Name,l.Lnp_IsSplitAcc,l.Lnp_EMIType,l.Lnp_IntCalcType from Gen_SchemeMaster_P_Tbl m inner join Gen_Scheme_Loan_P_Tbl l on m.Sch_Code=l.Sch_Code where m.Sch_Category='JGL' ";
            //select Sch_Code,Sch_Name from Gen_SchemeMaster_P_Tbl where Sch_Category='JGL'
            SqlCommand comm = new SqlCommand(sql, connection);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];

            string sql1 = " select Code,Type_Code,Name from Gen_RefCode_M_Tbl where Type_Code='023' ";
            SqlCommand cmd = new SqlCommand(sql1, connection);
            DataSet ds = new DataSet();
            SqlDataAdapter dat = new SqlDataAdapter();
            dat.SelectCommand = cmd;
            dat.Fill(ds);
            DataTable dt = ds.Tables[0];

            string sql2 = " select Code,Type_Code,Name from Gen_RefCode_M_Tbl where Type_Code='024' ";
            SqlCommand scm = new SqlCommand(sql2, connection);
            DataSet dts = new DataSet();
            SqlDataAdapter data = new SqlDataAdapter();
            data.SelectCommand = scm;
            data.Fill(dts);
            DataTable dtab = dts.Tables[0];

            string sql3 = " select Code,Name from Gen_RefCode_M_Tbl where Type_Code='033' ";
            SqlCommand sqc = new SqlCommand(sql3, connection);
            DataSet dst = new DataSet();
            SqlDataAdapter dr = new SqlDataAdapter();
            dr.SelectCommand = sqc;
            dr.Fill(dst);
            DataTable tbl = dst.Tables[0];

            DataTable dtbl = new DataTable();
            dtbl.Columns.Add("Code");
            dtbl.Rows.Add("C");
            dtbl.Rows.Add("T");
            dtbl.Columns.Add("Name");
            //dtbl.Rows.Add("Cash");
            //dtbl.Rows.Add("Transfer");
            dtbl.Rows[0]["Name"] = "Cash";
            dtbl.Rows[1]["Name"] = "Transfer";

            string sql4 = " select Code,Type_Code,Name from Gen_RefCode_M_Tbl where Type_Code='051' ";
            SqlCommand sq = new SqlCommand(sql4, connection);
            DataSet dse = new DataSet();
            SqlDataAdapter dtr = new SqlDataAdapter();
            dtr.SelectCommand = sq;
            dtr.Fill(dse);
            DataTable tb = dse.Tables[0];

            string sql5 = "select Emp_Id as 'Cust_ID',Emp_Fname as 'Name' from Hr_Employee_M_Tbl where Emp_Designation='AGENT'";
            SqlCommand sq5 = new SqlCommand(sql5, connection);
            DataSet dst1 = new DataSet();
            SqlDataAdapter da1 = new SqlDataAdapter();
            da1.SelectCommand = sq5;
            da1.Fill(dst1);
            DataTable dt1 = dst1.Tables[0];

            string sql6 = "select Gl_Code,Display_Name from Gen_Scheme_Gl_P_Tbl where Sch_Code='26'";
            SqlCommand sq6 = new SqlCommand(sql6, connection);
            DataSet dst2 = new DataSet();
            SqlDataAdapter da2 = new SqlDataAdapter();
            da2.SelectCommand = sq6;
            da2.Fill(dst2);
            DataTable dt2 = dst2.Tables[0];

            DataTable db = new DataTable();
            db.Columns.Add("Code");
            db.Rows.Add("Cr");
            db.Rows.Add("Dr");
            db.Columns.Add("Name");
            //dtbl.Rows.Add("Cash");
            //dtbl.Rows.Add("Transfer");
            db.Rows[0]["Name"] = "Receipt/Credit";
            db.Rows[1]["Name"] = "Payment/Debit";

            if (dSet.Tables[0].Rows.Count <= 0)
                return Json(new { receipt = new { error = new { msg = "Data doesn't exist!" } } });

            return Json(new { status = 1, Sector = dt, Subsector = dtab, Scheme = dTable, Period = tbl, Mode = dtbl, SubTranType = db, InstrumentType = tb, CollectionStaff = dt1, Charges = dt2 });
        }

        //.........................................................JLGLoanPeriod..............................................................................................................

        [Route("JLGLoanPeriod")]
        [HttpPost]
        public object JLGLoanPeriod(JLGLoanPeriodRequest request)
        {
            string Sch_Code = request.Sch_Code;
            if (Sch_Code != "")
            {
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                //string sql = "select distinct Ln_PeriodType,Ln_Period,Ln_IntRate,Ln_PenalRate from JLG_Loan_Master_M_Tbl where Ln_Type='JGL' and Sch_Code=@schcode";
                string sql = "select Im_PeriodType as 'Ln_PeriodType',Im_Periodupto as 'Ln_Period',Im_IntRate 'Ln_IntRate',Im_PenalIntRate as 'Ln_PenalRate' from Gen_IntRateMaster_P_Tbl where Sch_Code=@schcode";
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@schcode", Sch_Code);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                DataTable Period = dSet.Tables[0];

                DataTable ddt = new DataTable();
                DataTable wwt = new DataTable();
                DataTable mmt = new DataTable();

                ddt = Period.Clone();

                foreach (DataRow row1 in Period.Rows)
                {
                    if (row1["Ln_PeriodType"].ToString() == "DD")
                    {
                        ddt.ImportRow(row1);
                    }
                }

                wwt = Period.Clone();

                foreach (DataRow row2 in Period.Rows)
                {
                    if (row2["Ln_PeriodType"].ToString() == "WW")
                    {
                        wwt.ImportRow(row2);
                    }
                }

                mmt = Period.Clone();

                foreach (DataRow row2 in Period.Rows)
                {
                    if (row2["Ln_PeriodType"].ToString() == "MM")
                    {
                        mmt.ImportRow(row2);
                    }
                }

                //            ddt.Rows.Add(Period.Rows[i]["Ln_Period"]);

                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { receipt = new { status = 0, error = new { msg = "Scheme Code Does Not Exist!" } } });

                return Json(new { receipt = new { status = 1, data = new { DD = ddt, WW = wwt, MM = mmt } } });
            }
            return Json(new { account = new { status = 0, msg = "Scheme Code Cannot be Empty!" } });
        }

        public class JLGLoanPeriodRequest
        {
            public string Sch_Code { get; set; }
        }

        //.........................................................JLGSelectProduct..............................................................................................................

        [Route("JLGSelectProduct")]
        [HttpPost]
        public object JLGSelectProduct(JLGSelectProductRequest request)
        {
            string Br_Code = request.Br_Code;
            if (Br_Code != "")
            {
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                string sql = "select Product_Id as 'ProductId',Product_ItemName as 'ProductName',Product_Amount as 'Amount' from ProductCreation_M_Tbl where Br_Code=@brcode";
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@brcode", Br_Code);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                DataTable data = dSet.Tables[0];

                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { status = 0, msg = "Branch Code does not exist!!" });

                return Json(new { status = 1, data });
            }
            return Json(new { status = 0, msg = "Branch Code Cannot be Empty!" });
        }

        public class JLGSelectProductRequest
        {
            public string Br_Code { get; set; }
        }

        //.........................................................JLGGroupSelect.............................................................................................................

        [Route("JLGGroupSelect")]
        [HttpPost]
        public object JLGGroupSelect(JLGGroupSelectRequest request)
        {
            string groupcode = request.groupcode;
            if (groupcode != "")
            {
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                string sql = "select distinct c.Sl_No as 'Co_app_Slno',c.CustID as 'Cust_Id',m.Cust_Name from JLG_Group_C_Tbl c inner join Cust_Master_M_Tbl m on c.CustID=m.Cust_Id where c.JLG_GroupCode=@groupcode";
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@groupcode", groupcode);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                DataTable data = dSet.Tables[0];

                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { status = 0, msg = "Group Code does not exist!!" });

                //return Json(new { receipt = new { data = new { data } } });
                return Json(new { status = 1, data });
            }
            return Json(new { account = new { msg = "Group Code Cannot be Empty!" } });

        }

        public class JLGGroupSelectRequest
        {
            public string groupcode { get; set; }
        }

        //.............................................................GetAllLoanCentre..............................................................................................

        // POST api/Account/GetAllLoanCentreByBranch
        [Route("GetAllLoanCentreByBranch")]
        [HttpPost]
        public object GetAllLoanCentreByBranch(GetAllLoanCentreByBranchRequest request)
        {
            string Brcode = request.Brcode;
            if (Brcode != "")
            {

                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                DataSet ds = new DataSet();
                string sqldate = @"SELECT (SELECT [Branch_Name] FROM [Gen_BranchRegistration_M_Tbl] where [Branch_Code]=b.[Br_Code]) as 'BranchName' 
                ,b.[Br_Code] as 'BranchCode'                
                ,[JLG_CenterCode] 'Center Code'
                ,[JLG_CenterName] 'Center Name'
                ,[Maker_Id] 'Maker Id'
                ,[Making_Time] 'Making Time'
                 FROM [JLG_Center_M_Tbl] b  where b.[Br_Code]=@Brcode";

                SqlCommand cmd = new SqlCommand(sqldate, connection);
                cmd.Parameters.AddWithValue("@Brcode", Brcode);
                //SqlDataAdapter da = new SqlDataAdapter();
                //da.SelectCommand = cmd;
                //da.Fill(ds);
                //DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                da.Fill(ds);
                DataTable data = ds.Tables[0];

                if (ds.Tables[0].Rows.Count <= 0)
                {
                    return Json(new { status = 0, msg = "Branch Code does not exist!!" });

                }
                return Json(new { status = 1, data = data });

            }

            return Json(new { status = 0, msg = "Branch Code Cannot be Empty!" });
        }

        public class GetAllLoanCentreByBranchRequest
        {
            public string Brcode { get; set; }
        }

        //.............................................................JLGGroupCreator..............................................................................................

        // POST api/Account/JLGGroupCreator
        [Route("LoanCentreCreator")]
        [HttpPost]
        public object LoanCentreCreatorAction(LoanCentreCreatorRequest request)
        {

            string Brcode = request.Brcode;
            string CentreCode = request.CentreCode;
            string CentreName = request.CentreName;
            string MakerId = request.MakerId;

            processManager pm = new processManager();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            connection.Open();

            string sql1 = " select * from JLG_Center_M_Tbl";
            SqlCommand cm = new SqlCommand(sql1, connection);
            //cm.Parameters.AddWithValue("@brcode", Brcode);
            DataSet dst = new DataSet();
            SqlDataAdapter dat = new SqlDataAdapter();
            dat.SelectCommand = cm;
            dat.Fill(dst);
            DataTable dt = dst.Tables[0];
            for (int x = (dt.Rows.Count - 1); x >= 0; x--)
            {
                if (CentreCode == dt.Rows[x]["JLG_CenterCode"].ToString())
                {
                    return Json(new { status = 0, msg = "Cannot Add duplicate Centre Code!" });
                }
            }

            DataSet ds = new DataSet();
            string sql = "INSERT INTO [JLG_Center_M_Tbl]([Br_Code],[JLG_CenterCode],[JLG_CenterName],[Maker_Id],[Making_Time])VALUES(@Brcode,@CenterCode,@CenterName,@MakerId,@Date)";
            SqlCommand cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Brcode", Brcode);
            cmd.Parameters.AddWithValue("@CenterCode", CentreCode);
            cmd.Parameters.AddWithValue("@CenterName", CentreName);
            cmd.Parameters.AddWithValue("@MakerId", MakerId);
            cmd.Parameters.AddWithValue("@Date", DateTime.Now);
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i >= 1)
                return Json(new { status = 1, msg = "Successfully Created!" });
            //return Json(new { status = 1, msg = "Failed!" });

            return Json(new { status = 0, msg = "Warning, Check database!" });
        }

        //.............................................................JLGGroupCreator..............................................................................................
        // POST api/Account/LoanCentreUpdater
        [Route("LoanCentreUpdater")]
        [HttpPost]
        public object LoanCentreUpdaterAction(LoanCentreCreatorRequest request)
        {

            string Brcode = request.Brcode;
            string CentreCode = request.CentreCode;
            string CentreName = request.CentreName;
            string MakerId = request.MakerId;

            processManager pm = new processManager();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            connection.Open();
            DataSet ds = new DataSet();
            string sql = "UPDATE [JLG_Center_M_Tbl] SET [Br_Code]=@Brcode,[JLG_CenterName]=@CenterName,[Maker_Id]=@MakerId,[Making_Time]=@Date WHERE [JLG_CenterCode]=@CenterCode";
            SqlCommand cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Brcode", Brcode);
            cmd.Parameters.AddWithValue("@CenterCode", CentreCode);
            cmd.Parameters.AddWithValue("@CenterName", CentreName);
            cmd.Parameters.AddWithValue("@MakerId", MakerId);
            cmd.Parameters.AddWithValue("@Date", DateTime.Now);
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i >= 1)
                return Json(new { status = 1, msg = "Successfully Updated!" });

            return Json(new { status = 0, msg = "Warning, Check database!" });


        }

        public class LoanCentreCreatorRequest
        {
            public string Brcode { get; set; }
            public string CentreCode { get; set; }
            public string MakerId { get; set; }
            public string CentreName { get; set; }
        }

        //.............................................................JLGGroupCreator..............................................................................................
        // POST api/Account/LoanCentreUpdater
        [Route("LoanCentreDelete")]
        [HttpPost]
        public object LoanCentreDeleteAction(LoanCentreDeleteRequest request)
        {

            string Brcode = request.Brcode;
            string CentreCode = request.CentreCode;
            string CentreName = request.CentreName;
            string MakerId = request.MakerId;

            processManager pm = new processManager();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            connection.Open();
            DataSet ds = new DataSet();
            string sql = "DELETE from [JLG_Center_M_Tbl] where [Br_Code]=@Brcode and [JLG_CenterName]=@CenterName and [JLG_CenterCode]=@CenterCode";
            SqlCommand cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Brcode", Brcode);
            cmd.Parameters.AddWithValue("@CenterCode", CentreCode);
            cmd.Parameters.AddWithValue("@CenterName", CentreName);
            cmd.Parameters.AddWithValue("@MakerId", MakerId);
            cmd.Parameters.AddWithValue("@Date", DateTime.Now);
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i >= 1)
                return Json(new { status = 1, msg = "Successfully Removed!" });

            return Json(new { status = 0, msg = "Warning, Check database!" });

        }
        public class LoanCentreDeleteRequest
        {
            public string Brcode { get; set; }
            public string CentreCode { get; set; }
            public string MakerId { get; set; } = null;
            public string CentreName { get; set; }
        }

        //.....................................................................getAccountHolder....................................................................................................
        // POST api/Account/GetAccountHolder
        [Route("getAccountHolderbyCustId")]
        [HttpPost]
        public object getAccountHolderbyCustIdAction(getAccountHolderbyCustIdRequest request)
        {
            string custid = request.custid;
            string balance = "0";
            if (custid != "")
            {

                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                string sql = "select  ga.Global_Acc_No AS 'ACID',c.[Cust_Name] as 'ACCT_NAME',c.Cust_Id,a.[Add_Mobile] as 'PHONE_NUM',CASE WHEN ga.Status='C' THEN 'CLOSED' ELSE 'ACTIVE' END AS 'ACCT_STATUS' from Cust_Master_M_Tbl c inner join Cust_Address_M_Tbl a on c.[Cust_Id]=a.[Cust_Id] INNER JOIN Gen_GlobalAccNo_M_Tbl ga on ga.Cust_Id=c.[Cust_Id] inner join Gen_SchemeMaster_P_Tbl b on ga.Sch_Code= b.Sch_Code where ga.Cust_Id= @custid and b.Sch_Category in(" + ConfigurationManager.AppSettings["DepositType"] + ")";
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@custid", custid);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                DataTable dTable = dSet.Tables[0];
                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { account = new { error = "Customer Id doesn't exist!" } });
                string acno = dTable.Rows[0]["ACID"].ToString();
                string sqlbal = "select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                SqlCommand combal = new SqlCommand(sqlbal, connection);
                combal.Parameters.AddWithValue("@acno", acno);
                DataSet balset = new DataSet();
                da.SelectCommand = combal;
                da.Fill(balset);
                DataTable balTable = balset.Tables[0];
                if (balTable.Rows.Count > 0)
                    balance = balTable.Rows[0]["Balance"].ToString();


                var Accountdict = new Dictionary<string, string>();
                string sub = ("xxxxxxx" + (dTable.Rows[0]["PHONE_NUM"].ToString().Length >= 10 ? dTable.Rows[0]["PHONE_NUM"].ToString().Substring(7, 3) : ""));
                Accountdict.Add("ACNO", dTable.Rows[0]["ACID"].ToString());
                Accountdict.Add("NAME", dTable.Rows[0]["ACCT_NAME"].ToString());
                Accountdict.Add("CUST_ID", dTable.Rows[0]["CUST_ID"].ToString());
                Accountdict.Add("MOBILE", sub);
                Accountdict.Add("CURRENT_BALANCE", balance);
                Accountdict.Add("ACC_STATUS", dTable.Rows[0]["ACCT_STATUS"].ToString());
                var jsonAccountstring = JsonConvert.SerializeObject(Accountdict);
                JObject jsonAccountObject = JObject.Parse(jsonAccountstring);
                var Datadict = new Dictionary<string, JObject>();
                Datadict.Add("data", jsonAccountObject);
                var jsonDatastring = JsonConvert.SerializeObject(Datadict);
                JObject jsonDataObject = JObject.Parse(jsonDatastring);
                var MainAccountdict = new Dictionary<string, JObject>();
                MainAccountdict.Add("account", jsonDataObject);
                var jsonMainObjectstring = JsonConvert.SerializeObject(MainAccountdict);
                JObject jsonMainAccountObject = JObject.Parse(jsonMainObjectstring);
                return jsonMainAccountObject;
            }
            return Json(new { account = new { error = "Customer Id cannot be empty!" } });
        }
        public class getAccountHolderbyCustIdRequest
        {
            public string custid { get; set; }
        }

        //.........................................................JLGLoanGroup...............................................................................................................

        // POST api/Account/JLGLoanGroup
        [Route("JLGLoanGroup")]
        [HttpPost]
        public object JLGLoanGroupAction(JLGLoanGroupRequest request)
        {
            //DataTable Custtable = request.Custtable;
            string custtable = request.Custtable;
            string Brcode = request.Brcode;
            string CenterCode = request.CenterCode;
            string GroupCode = request.GroupCode;
            string GroupName = request.GroupName;
            string MakerId = request.MakerId;
            string MakingTime = request.MakingTime;
            string Flag = request.Flag;

            processManager pm = new processManager();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();

            if (Flag == "ByBranch")
            {
                string sql = "select b.Branch_Name as 'Branch',g.JLG_CenterCode as 'Center Code',g.JLG_GroupCode as 'Group Code',g.JLG_GroupName as 'Group Name',g.Maker_Id as 'Maker Id',g.Making_Time as 'Making Time' from JLG_Group_M_Tbl g inner join Gen_BranchRegistration_M_Tbl b on g.Br_Code=b.Branch_Code where g.Br_Code=@brcode and g.Maker_Id=@makerid";


                //if (!String.IsNullOrEmpty(Custtable))
                //    sql = sql + " and c.CustID = @custid";
                //if (!String.IsNullOrEmpty(CentreName) && CentreName != "null")
                //    sql = sql + " and JLG_CenterName like @CenterName";

                if (!String.IsNullOrEmpty(CenterCode) && CenterCode != "null")
                    sql = sql + " and g.JLG_CenterCode like @centercode ";

                if (!String.IsNullOrEmpty(GroupCode) && GroupCode != "null")
                    sql = sql + " and g.JLG_GroupCode like @groupcode";


                if (!String.IsNullOrEmpty(GroupName) && GroupName != "null")
                    sql = sql + " and g.JLG_GroupName like @groupname";



                //if (!String.IsNullOrEmpty(MakerId) && MakerId != "null")
                //    sql = sql + " and g.Maker_Id like @makerid ";

                if (!String.IsNullOrEmpty(MakingTime) && MakingTime != "null")
                    sql = sql + " and g.Making_Time like @makingtime ";


                SqlCommand comm = new SqlCommand(sql, connection);
                //comm.Parameters.AddWithValue("@custid", Custtable);
                comm.Parameters.AddWithValue("@brcode", Brcode);
                comm.Parameters.AddWithValue("@centercode", CenterCode + "%");
                comm.Parameters.AddWithValue("@groupcode", GroupCode + "%");
                comm.Parameters.AddWithValue("@groupname", GroupName + "%");
                comm.Parameters.AddWithValue("@makerid", MakerId);
                comm.Parameters.AddWithValue("@makingtime", DateTime.Now);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                DataTable data = dSet.Tables[0];
                System.Diagnostics.Debug.WriteLine(dSet.Tables[0].Rows.Count);

                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { status = 0, msg = "No results found!" });
                return Json(new { status = 1, data = data });
            }
            if (Flag == "INSERT")
            {
                string sql2 = " select * from JLG_Group_M_Tbl";
                SqlCommand cm = new SqlCommand(sql2, connection);
                //cm.Parameters.AddWithValue("@brcode", Brcode);
                DataSet dst = new DataSet();
                SqlDataAdapter dat = new SqlDataAdapter();
                dat.SelectCommand = cm;
                dat.Fill(dst);
                DataTable dt = dst.Tables[0];
                for (int x = (dt.Rows.Count - 1); x >= 0; x--)
                {
                    if (GroupCode == dt.Rows[x]["JLG_GroupCode"].ToString())
                    {
                        return Json(new { status = 0, msg = "Cannot Add duplicate Group Code!" });
                    }
                }

                int j = 0;
                connection.Open();
                string sql = "INSERT INTO JLG_Group_M_Tbl([Br_Code],[JLG_CenterCode],[JLG_GroupCode],[JLG_GroupName],[Maker_Id],[Making_Time])VALUES(@Brcode,@CenterCode,@GroupCode,@GroupName,@MakerId,@Date)";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@Brcode", Brcode);
                cmd.Parameters.AddWithValue("@CenterCode", CenterCode);
                cmd.Parameters.AddWithValue("@GroupCode", GroupCode);
                cmd.Parameters.AddWithValue("@GroupName", GroupName);
                cmd.Parameters.AddWithValue("@MakerId", MakerId);
                cmd.Parameters.AddWithValue("@Date", DateTime.Now);
                int i = cmd.ExecuteNonQuery();
                if (i < 1)
                    return Json(new { status = 0, msg = "Failed!" });


                //string json = JsonConvert.SerializeObject(CoApplicant);
                DataTable data = (DataTable)JsonConvert.DeserializeObject(custtable, (typeof(DataTable)));

                for (j = 0; j < data.Rows.Count; j++)
                {
                    //string cust = Regex.Replace(Js[j].ToString(), "[^0-9]", "");
                    string sql1 = "INSERT INTO JLG_Group_C_Tbl([Br_Code],[JLG_GroupCode],[CustID]) Values(@Brcode,@GroupCode,@CustId)";
                    SqlCommand cmd1 = new SqlCommand(sql1, connection);
                    cmd1.Parameters.AddWithValue("@Brcode", Brcode);
                    cmd1.Parameters.AddWithValue("@GroupCode", GroupCode);
                    cmd1.Parameters.AddWithValue("@CustId", data.Rows[j]["Cust_Id"].ToString());

                    int l = cmd1.ExecuteNonQuery();
                    if (l < 1)
                        return Json(new { status = 0, msg = "Failed!" });
                }
                connection.Close();
                return Json(new { status = 1, msg = "Successfully Created!" });
            }

            return Json(new { status = 0, msg = "Warning, Check database!" });

        }
        public class Friends
        {
            public List<FacebookFriend> data { get; set; }
        }
        public class FacebookFriend
        {
            public string id { get; set; }
            public string name { get; set; }
        }

        public class JLGLoanGroupRequest
        {
            //public DataTable Custtable { get; set; }
            public string Custtable { get; set; }
            public string Brcode { get; set; }
            public string CenterCode { get; set; }
            public string GroupCode { get; set; }
            public string GroupName { get; set; }
            public string MakerId { get; set; }
            public string MakingTime { get; set; }
            public string Flag { get; set; }
        }


        //.........................................................LoanCentreSearch...........................................................................................................

        // POST api/Account/LoanCentreSearch
        [Route("LoanCentreSearch")]
        [HttpPost]
        public object LoanCentreSearchAction(LoanCentreSearchRequest request)
        {
            try
            {
                string CentreCode = request.CentreCode;
                string CentreName = request.CentreName;
                string Brcode = request.Brcode;
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection conn = cc.getConnection();
                //conn.Open();


                string sql = @"SELECT (SELECT  [BRANCH_NAME] FROM Gen_BranchRegistration_M_Tbl where [Branch_Code]=b.[Br_Code]) as 'BranchName' 
                ,b.[Br_Code] as 'BranchCode'                
                ,[JLG_CenterCode] 'Center Code'
                ,[JLG_CenterName] 'Center Name'
                ,[Maker_Id] 'Maker Id'
                ,[Making_Time] 'Making Time'
                 FROM [dbo].[JLG_Center_M_Tbl] b  where b.[Br_Code]=@Brcode";

                //if (CentreName != "")
                if (!String.IsNullOrEmpty(CentreName) && CentreName != "null")
                    sql = sql + " and JLG_CenterName like @CenterName";
                //if (CentreCode != "")
                if (!String.IsNullOrEmpty(CentreCode) && CentreCode != "null")
                    sql = sql + " and JLG_CenterCode like @CenterCode";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@CenterCode", CentreCode + "%");
                cmd.Parameters.AddWithValue("@CenterName", CentreName + "%");
                cmd.Parameters.AddWithValue("@Brcode", Brcode);
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                da.Fill(ds);
                DataTable data = ds.Tables[0];
                //conn.Close();
                if (ds.Tables[0].Rows.Count == 0)
                    return Json(new { status = 0, msg = "No Centers found!" });
                return Json(new { status = 1, data = ds.Tables[0] });
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public class LoanCentreSearchRequest
        {
            public string CentreCode { get; set; } = null;
            public string CentreName { get; set; } = null;
            public string Brcode { get; set; } = null;
        }

        //.........................................................getCustUnderAgentbyCustId..................................................................................................

        // POST api/Account/GetCustUnderAgent
        [Route("getCustUnderAgentbyCustId")]
        [HttpPost]
        public object getCustUnderAgentbyCustIdAction(getCustUnderAgentbyCustIdRequest request)
        {
            try
            {
                string agent_id = request.agent_id;
                string branch_id = request.branch_id;
                string custid = request.custid;
                string sqlfinal = "";
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                connection.Open();
                string agentCodeQuery = "SELECT AgentCode FROM Agent_Onboard WHERE AgentName = (SELECT First_Name FROM Gen_UserRegistration_M_Tbl WHERE UserId = @custid)";
                SqlCommand agentCodeCommand = new SqlCommand(agentCodeQuery, connection);
                agentCodeCommand.Parameters.AddWithValue("@custid", agent_id);
                string agentCode = agentCodeCommand.ExecuteScalar()?.ToString(); // Fetch AgentCode
                //sqlfinal = "select  cm.[Cust_Id] as CUST_ID,cm.[Cust_Name] as CUSTOMER_NAME,''  AS REFNO,(select top 1 ca.Add_Mobile from Cust_Address_M_Tbl ca where ca.Cust_Id=cm.Cust_Id order by ca.Add_AddsTypeId) as MOBILE_NO,ISNULL(shm.Shr_GlobalAccNo,'')  as ACID from Cust_Master_M_Tbl cm  LEFT JOIN Share_Master_M_Tbl shm ON shm.[Cust_Id] COLLATE DATABASE_DEFAULT =cm.Cust_Id left join Gen_SchemeMaster_P_Tbl scm on scm.Sch_Code=shm.Shr_Type WHERE cm.Authorised ='Y' and cm.Br_Code=@branch_id";
                sqlfinal = "SELECT DISTINCT cm.[Cust_Id] AS CUST_ID, cm.[Cust_Name] AS CUSTOMER_NAME, '' AS REFNO, " +
           "(SELECT TOP 1 ca.Add_Mobile FROM Cust_Address_M_Tbl ca WHERE ca.Cust_Id = cm.Cust_Id ORDER BY ca.Add_AddsTypeId) AS MOBILE_NO, " +
           "ISNULL(shm.Shr_GlobalAccNo, '') AS ACID " +
           "FROM Cust_Master_M_Tbl cm " +
           "LEFT JOIN Share_Master_M_Tbl shm ON shm.[Cust_Id] COLLATE DATABASE_DEFAULT = cm.Cust_Id " +
           "LEFT JOIN Gen_SchemeMaster_P_Tbl scm ON scm.Sch_Code = shm.Shr_Type " +
           "LEFT JOIN Dep_Master_M_Tbl dm ON dm.Cust_Id = cm.Cust_Id " + // Join with Dep_Master_M_Tbl
           "WHERE cm.Authorised = 'Y' AND cm.Br_Code = @branch_id AND dm.AgentIncentive = @AgentCode";
                //sqlfinal = "SELECT a.CUST_ID,a.ACID,u.REFNO,u.CUSTOMER_NAME,u.MOBILE_NO FROM customer_master u LEFT JOIN acc_master a on a.CUST_ID = u.CUST_ID WHERE u.DEL_FLAG = '0' and u.STATUS = '1' and a.ACID is not null";

                if (!string.IsNullOrEmpty(custid) && custid != "null")
                    sqlfinal = sqlfinal + " and cm.Cust_Id like @custid";
                //if (agent_id != "null")
                //sqlfinal = sqlfinal + pm.getprocessqrystring("CustAgentSelect");
                //if (!string.IsNullOrEmpty(agent_id) && agent_id!="null")
                //    sqlfinal = sqlfinal + " and m.UserId like @agent_id";

                SqlCommand comm = new SqlCommand(sqlfinal, connection);
                comm.Parameters.AddWithValue("@flg", 0);
                comm.Parameters.AddWithValue("@sts", 1);
                comm.Parameters.AddWithValue("@branch_id", branch_id);
                comm.Parameters.AddWithValue("@custid", custid + "%");
                comm.Parameters.AddWithValue("@agent_id", agent_id);
                comm.Parameters.AddWithValue("@AgentCode", agentCode);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                DataTable DTable = dSet.Tables[0];
                System.Diagnostics.Debug.WriteLine(dSet.Tables[0].Rows.Count);
                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { customer_list = new { error = "No results found!" } });
                List<Customerlists> Customerlists = new List<Customerlists>();
                for (int i = 0; i < dSet.Tables[0].Rows.Count; i++)
                {
                    Customerlists lists = new Customerlists();
                    lists.CUST_ID = DTable.Rows[i]["CUST_ID"].ToString();
                    lists.REFNO = DTable.Rows[i]["REFNO"].ToString();
                    lists.CUST_NAME = DTable.Rows[i]["CUSTOMER_NAME"].ToString();
                    lists.ACC_NO = DTable.Rows[i]["ACID"].ToString();
                    lists.MOBILE = DTable.Rows[i]["MOBILE_NO"].ToString();
                    Customerlists.Add(lists);
                }
                return Json(new { customer_list = new { data = Customerlists } });
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(new { customer_list = new { error = "Warning, Check database!" } });
        }
        public class getCustUnderAgentbyCustIdRequest
        {
            public string agent_id { get; set; }
            public string branch_id { get; set; }
            public string custid { get; set; }
        }
        public class Customerlists
        {
            public string CUST_ID;
            public string REFNO;
            public string CUST_NAME;
            public string ACC_NO;
            public string MOBILE;
        }

        //.........................................................SelectGroup................................................................................................................

        // POST api/Account/SelectGroup
        [Route("SelectGroup")]
        [HttpPost]
        public object SelectGroup(SelectGroupRequest request)
        {
            try
            {
                string BrCode = request.BrCode;
                string CenterCode = request.CenterCode;
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection conn = cc.getConnection();

                string sql = "select JLG_GroupCode,JLG_GroupName,Br_Code,JLG_CenterCode from JLG_Group_M_Tbl where Br_Code=@Brcode";

                if (!String.IsNullOrEmpty(CenterCode) && CenterCode != "null")
                    sql = sql + " and JLG_CenterCode like @CenterCode";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@CenterCode", CenterCode + "%");
                cmd.Parameters.AddWithValue("@Brcode", BrCode);
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                da.Fill(ds);
                DataTable data = ds.Tables[0];

                if (ds.Tables[0].Rows.Count == 0)
                    return Json(new { status = 0, msg = "No Groups found!" });
                return Json(new { status = 1, data = ds.Tables[0] });
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public class SelectGroupRequest
        {
            public string BrCode { get; set; }
            public string CenterCode { get; set; }
        }

        //.........................................................CoApplicantDetails.........................................................................................................

        // POST api/Account/SelectGroup
        [Route("CoApplicantDetails")]
        [HttpPost]
        public object CoApplicantDetails(CoApplicantDetailsRequest request)
        {
            try
            {
                string GroupCode = request.GroupCode;

                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();

                string sql = "select distinct c.Sl_No as 'SlNo',c.CustID as 'CustID',m.Cust_Name as 'CustName' from JLG_Group_C_Tbl c inner join Cust_Master_M_Tbl m on c.CustID=m.Cust_Id where c.JLG_GroupCode=@groupcode";
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@groupcode", GroupCode);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                DataTable data = dSet.Tables[0];


                if (dSet.Tables[0].Rows.Count == 0)
                    return Json(new { status = 0, msg = "No Groups found!" });
                return Json(new { status = 1, data = dSet.Tables[0] });
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public class CoApplicantDetailsRequest
        {
            public string GroupCode { get; set; }
        }


        //.........................................................LoanReceiptCash............................................................................................................

        //.........................................................LoanReceiptCash............................................................................................................
        // POST api/Account/LoanReceiptCash
        [Route("LoanReceiptCash")]
        public object LoanReceiptCash(LoanReceiptCashRequest request)
        {
            
            string acno = request.account_no;
            string deposit_amount = request.deposit_amount;
            string bank_account_no = request.bank_account_no;
            string TranType = request.TranType;

            if (deposit_amount == "")
                return Json(new { receipt = new { error = new { status = "N", msg = "Enter Deposit Amount!" } } });
            int dep = Convert.ToInt32(deposit_amount);
            string ReturnMessage;
            string ReturnID;
            string ReturnStatus;
            double tempamt = 0;
            double.TryParse(deposit_amount, out tempamt);
            int pbal = 0;
            int ibal = 0;
            int pibal = 0;
            string Time;
            string Date;
            string ac;
            string AccNo;
            string trans;


            if (acno != "")
            {
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                string sql = "select * from Loan_Master_M_Tbl l inner join Gen_SchemeMaster_P_Tbl g on l.Sch_Code=g.Sch_Code where g.Sch_Type='LON' and l.Ln_GlobalAccNo=@acno";
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@acno", acno);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { receipt = new { error = new { status = "N", msg = "Account Number Does Not Exist!" } } });
                DataTable dtbl = dSet.Tables[0];
                DataTable gltable = new DataTable();
                try
                {
                    SqlCommand cmm = new SqlCommand();
                    cmm = new SqlCommand("Gen_TranAccountNo_Select_Sp", connection);
                    cmm.Parameters.AddWithValue("@Scheme", dtbl.Rows[0]["Sch_Code"].ToString());
                    cmm.Parameters.AddWithValue("@AccNo", acno);
                    cmm.Parameters.AddWithValue("@Subtrantype", "Cr");
                    cmm.Parameters.AddWithValue("@Type", dtbl.Rows[0]["Ln_Type"].ToString());
                    cmm.Parameters.AddWithValue("@Flag", "Glcode_App");

                    SqlDataAdapter sdr = new SqlDataAdapter();
                    sdr.SelectCommand = cmm;
                    sdr.SelectCommand.CommandType = CommandType.StoredProcedure;
                    sdr.Fill(gltable);

                    //gltable.Columns.Add("SlNo", typeof(string));

                    //// Populate SlNo column with "One", "Two", "Three", etc.
                    //string[] numberWords = { "1", "2", "3", "4" }; // Extend as needed
                    //for (int i = 0; i < gltable.Rows.Count; i++)
                    //{
                    //    gltable.Rows[i]["SlNo"] = (i < numberWords.Length) ? numberWords[i] : (i + 1).ToString();
                    //}

                }
                catch (Exception ex)
                {
                    throw ex;
                }

                DataTable dt = new DataTable();
                SqlCommand sq = new SqlCommand();
                sq = new SqlCommand("Loan_Calculation_Manager_Sp", connection);
                sq.Parameters.AddWithValue("@Accno", acno);
                sq.Parameters.AddWithValue("@Demanddate", DateTime.Now);
                sq.Parameters.AddWithValue("@flag", null);
                SqlDataAdapter sd = new SqlDataAdapter();
                sd.SelectCommand = sq;
                sd.SelectCommand.CommandType = CommandType.StoredProcedure;
                sd.Fill(dt);
                string sql1 = "select p.Lnp_PrincipalAcc,p.Lnp_InterestAcc,p.Lnp_PenalInterestAcc,p.Lnp_IntRebateAcc from Gen_Scheme_Loan_P_Tbl p inner join Loan_Master_M_Tbl m on p.Sch_Code=m.Sch_Code where m.Ln_GlobalAccNo=@acno";
                SqlCommand sqc = new SqlCommand(sql1, connection);
                sqc.Parameters.AddWithValue("@acno", acno);
                DataSet dst = new DataSet();
                SqlDataAdapter da1 = new SqlDataAdapter();
                da1.SelectCommand = sqc;
                da1.Fill(dst);
                DataTable dt4 = dst.Tables[0];
                string Principal = dt4.Rows[0]["Lnp_PrincipalAcc"].ToString();
                string Interest = dt4.Rows[0]["Lnp_InterestAcc"].ToString();
                string Penal = dt4.Rows[0]["Lnp_PenalInterestAcc"].ToString();
                string IntRebate = dt4.Rows[0]["Lnp_IntRebateAcc"].ToString();
                for (int i = (dt.Rows.Count - 1); i >= 0; i--)
                {
                    double temppayable = 0;

                    double.TryParse(dt.Rows[i]["Balance"].ToString() == null ? "0" : dt.Rows[i]["Balance"].ToString(), out temppayable);
                    if (tempamt >= temppayable)
                    {
                        if (temppayable >= 0)
                        {
                            dt.Rows[i]["Current Receipt"] = dt.Rows[i]["Balance"];
                            //...............................
                            for (int k = (gltable.Rows.Count - 1); k >= 0; k--)
                            {
                                string glcode = gltable.Rows[k]["Glcode"].ToString();
                                string particular = dt.Rows[i]["Particular"].ToString();

                                if (particular == "Principal Amount")
                                {
                                    if (glcode == Principal)
                                    {
                                        gltable.Rows[k]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }
                                else if (particular == "Interest")
                                {
                                    if (glcode == Interest)
                                    {
                                        gltable.Rows[k]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }
                                else if (particular == "Penal Interest")
                                {
                                    if (glcode == Penal)
                                    {
                                        gltable.Rows[k]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }
                            }
                            //...............................
                            //gltable.Rows[i]["Cash"] = dt.Rows[i]["Balance"];
                            tempamt = tempamt - temppayable;
                        }
                        else
                        {
                            dt.Rows[i]["Current Receipt"] = 0;

                        }
                    }
                    else if (tempamt <= temppayable && tempamt >= 0)
                    {
                        if (temppayable >= 0)
                        {

                            dt.Rows[i]["Current Receipt"] = tempamt;

                            //.......................
                            for (int j = (gltable.Rows.Count - 1); j >= 0; j--)
                            {
                                string glcode = gltable.Rows[j]["Glcode"].ToString();
                                string particular = dt.Rows[i]["Particular"].ToString();

                                if (particular == "Principal Amount")
                                {
                                    if (glcode == Principal)
                                    {
                                        gltable.Rows[j]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }
                                else if (particular == "Interest")
                                {
                                    if (glcode == Interest)
                                    {
                                        gltable.Rows[j]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }
                                else if (particular == "Penal Interest")
                                {
                                    if (glcode == Penal)
                                    {
                                        gltable.Rows[j]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }

                            }
                            //......................................

                            //gltable.Rows[i]["Cash"] = tempamt;
                            tempamt = tempamt - tempamt;
                        }
                        else
                        {
                            dt.Rows[i]["Current Receipt"] = 0;

                        }
                    }
                    else
                    {
                        dt.Rows[i]["Current Receipt"] = 0;

                    }
                }
                int pb = Convert.ToInt32(dt.Rows[0]["Balance"]);
                int pcr = Convert.ToInt32(dt.Rows[0]["Current Receipt"]);
                pbal = pb - pcr;
                int ib = Convert.ToInt32(dt.Rows[1]["Balance"]);
                int icr = Convert.ToInt32(dt.Rows[1]["Current Receipt"]);
                ibal = ib - icr;

                int pib = Convert.ToInt32(dt.Rows[2]["Balance"]);
                int picr = Convert.ToInt32(dt.Rows[2]["Current Receipt"]);
                pibal = pib - picr;

                DataTable dat = new DataTable();
                dat.Columns.Add("Particular");
             
                //dat.Rows.Add("");
                //dat.Rows.Add("");
                //dat.Rows.Add("");
                //dat.Rows.Add("");
               

                for (int  i = (dt.Rows.Count - 1); i >= 0 ; i--)
                {
                    dat.Rows.Add("");
                    if (i == dt.Rows.Count - 1 )  
                    {
                         dat.Columns.Add("Current Receipt");
                    }
                }



                for (int i = (dt.Rows.Count - 1); i >= 0; i--)
                {
                    //dat.Rows.Add("");
                    
                    //if (i == dt.Rows.Count - 1 )  
                    //{
                    //     dat.Columns.Add("Current Receipt");
                    //}

                    string tmp;
                    string prc;
                    tmp = dt.Rows[i]["Current Receipt"].ToString();
                    dat.Rows[i]["Current Receipt"] = tmp;
                    prc = dt.Rows[i]["Particular"].ToString();
                    dat.Rows[i]["Particular"] = prc;
                }

                if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes" && TranType == "T")
                {
                    string VrNo = "", Temp_VrNo = "";
                    string getVno = "select  (select [Next_AccNo]  from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='VoucherNo') as 'Vrno',(select [Next_AccNo]  from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='TempVoucherNo') as 'TempVrNo'";
                    SqlCommand Vcm = new SqlCommand(getVno, connection);
                    Vcm.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                    DataSet V_dst = new DataSet();
                    SqlDataAdapter dat_V = new SqlDataAdapter();
                    dat_V.SelectCommand = Vcm;
                    dat_V.Fill(V_dst);
                    DataTable VrNoTbl = V_dst.Tables[0];
                    if (VrNoTbl.Rows.Count > 0)
                    {
                        VrNo = VrNoTbl.Rows[0]["Vrno"].ToString();
                        Temp_VrNo = VrNoTbl.Rows[0]["TempVrNo"].ToString();
                    }

                    string GLCODE = "";
                    for (int n = 0; gltable.Rows.Count > n; n++)
                    {
                        float cash = float.Parse(gltable.Rows[n]["Cash"].ToString());
                        if (cash > 0)
                            GLCODE = gltable.Rows[n]["Glcode"].ToString();
                    }

                    trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");
                    trans = trans + " ; " + "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acnoTr, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcodeTr,@GlcodeTr,@vrno,@particular,@trfunction,@efdate,@transubtypeTr,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)";

                    SqlCommand com_T = new SqlCommand(trans, connection);

                    string acnoTr = "", GlcodeTr = "", schcodeTr = "", agent_id = request.Agent_Id;
                    string TranNo = "", TranNo_T = "";
                    if (agent_id != "" && agent_id != "NULL")
                    {
                        string usr = "select y.Acc_Agent,gl.Gl_Code,gl.Sch_Code from Gen_UserRegistration_M_Tbl x inner join Hr_Employee_M_Tbl y on x.Employee=y.Emp_Id inner join GeneralAccount_Master_M_Tbl gl on gl.GlobalAccNo=y.Acc_Agent where UserId=@usr";
                        SqlCommand cm = new SqlCommand(usr, connection);
                        cm.Parameters.AddWithValue("@usr", agent_id);
                        DataSet T_dst = new DataSet();
                        SqlDataAdapter dat_T = new SqlDataAdapter();
                        dat_T.SelectCommand = cm;
                        dat_T.Fill(T_dst);
                        DataTable agentname = T_dst.Tables[0];
                        if (agentname.Rows.Count > 0)
                        {
                            acnoTr = agentname.Rows[0]["Acc_Agent"].ToString();
                            GlcodeTr = agentname.Rows[0]["Gl_Code"].ToString();
                            schcodeTr = agentname.Rows[0]["Sch_Code"].ToString();
                        }
                    }

                    TranNo = "LONM" + "-" + ComManagerClass.getRandomNo() + "-" + dtbl.Rows[0]["Br_Code"].ToString() + "-" + dtbl.Rows[0]["Sch_Code"].ToString();
                   
                    tran_Number = TranNo;
                    com_T.Parameters.AddWithValue("@Is_AgentTrans", "Y");
                    com_T.Parameters.AddWithValue("@Transfer", deposit_amount);
                    com_T.Parameters.AddWithValue("@tranid", TranNo);
                    com_T.Parameters.AddWithValue("@tranid_T", "");
                    com_T.Parameters.AddWithValue("@acno", acno);
                    com_T.Parameters.AddWithValue("@trandate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@agentid", agent_id);
                    com_T.Parameters.AddWithValue("@amount", 0);
                    com_T.Parameters.AddWithValue("@entrydate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@balance", pbal);
                    com_T.Parameters.AddWithValue("@brcode", dtbl.Rows[0]["Br_Code"].ToString());
                    com_T.Parameters.AddWithValue("@trantype", "T");
                    com_T.Parameters.AddWithValue("@schcode", dtbl.Rows[0]["Sch_Code"].ToString());
                    com_T.Parameters.AddWithValue("@Glcode", GLCODE); //?
                    com_T.Parameters.AddWithValue("@vrno", VrNo); //?
                    com_T.Parameters.AddWithValue("@particular", "");
                    com_T.Parameters.AddWithValue("@trfunction", "TRAN");
                    com_T.Parameters.AddWithValue("@efdate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@transubtype", "Cr"); // Cr Dr
                    com_T.Parameters.AddWithValue("@tvrno", Temp_VrNo); //?
                    com_T.Parameters.AddWithValue("@obrcode", dtbl.Rows[0]["Br_Code"].ToString());
                    com_T.Parameters.AddWithValue("@mid", agent_id);
                    com_T.Parameters.AddWithValue("@isib", "N");
                    com_T.Parameters.AddWithValue("@mtime", DateTime.Now);
                    com_T.Parameters.AddWithValue("@authr", "Y");
                    com_T.Parameters.AddWithValue("@edit", "Y");
                    com_T.Parameters.AddWithValue("@acnoTr", acnoTr);
                    com_T.Parameters.AddWithValue("@schcodeTr", schcodeTr);
                    com_T.Parameters.AddWithValue("@GlcodeTr", GlcodeTr);
                    com_T.Parameters.AddWithValue("@transubtypeTr", "Dr");
                    connection.Open();
                    int i = com_T.ExecuteNonQuery();
                    connection.Close();
                    if (i > 0)
                    {
                        string update_vr = "UPDATE Gen_NextNo_M_Tbl SET Next_AccNo=(@Voucherno+1) where NextType_Code='VoucherNo' and Br_Code=@Brcode";
                        update_vr = update_vr + " ; " + " UPDATE Gen_NextNo_M_Tbl SET Next_AccNo = (@Tempvrno + 1) where NextType_Code = 'TempVoucherNo' and Br_Code = @Brcode";
                        SqlCommand com_update_vr = new SqlCommand(update_vr, connection);
                        com_update_vr.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                        com_update_vr.Parameters.AddWithValue("@Voucherno", VrNo);
                        com_update_vr.Parameters.AddWithValue("@Tempvrno", Temp_VrNo);
                          connection.Open();
                        com_update_vr.ExecuteNonQuery();
                          connection.Close();
                    }
                    Date = DateTime.Now.ToString("dd-MM-yyyy");
                    Time = DateTime.Now.ToString("hh:mm:ss");
                    ac = "xxxx" + acno;
                    AccNo = "xxxx" + ac.Substring((ac.Length - 4), 4);
                    acc_number = AccNo;

                }
                else
                {
                    if (TranType == "Transfer")
                    {
                        try
                        {
                            string drGlCode = "";
                            string crGlCode = "";
                            string drSchCode = "";
                            string crSchCode = "";
                            if (dtbl.Rows.Count > 0)
                            {
                                crSchCode = dtbl.Rows[0]["Sch_Code"].ToString();
                            }

                            string scheme = "SELECT Sch_Code FROM Inv_Master_M_Tbl WHERE Global_AccNo = @BankAccNo";
                            SqlCommand cm = new SqlCommand(scheme, connection);
                            cm.Parameters.AddWithValue("@BankAccNo", request.bank_account_no);

                            SqlDataAdapter dat_T = new SqlDataAdapter(cm);
                            DataSet T_dst = new DataSet();
                            dat_T.Fill(T_dst);

                            string sch_code = string.Empty; // Default value

                            if (T_dst.Tables.Count > 0 && T_dst.Tables[0].Rows.Count > 0)
                            {
                                drSchCode = T_dst.Tables[0].Rows[0]["Sch_Code"].ToString();
                            }

                            // Now you have the Sch_Code in sch_code variable


                            // Initialize Amount Table
                            DataTable AmountTable = new DataTable();
                            AmountTable.Columns.Add("Sl_No", typeof(int));
                            AmountTable.Columns.Add("SubTranType", typeof(string));
                            AmountTable.Columns.Add("SubTranTypeCode", typeof(string));
                            AmountTable.Columns.Add("Acc_No", typeof(string));
                            AmountTable.Columns.Add("Scheme", typeof(string));
                            AmountTable.Columns.Add("Particulars", typeof(string));
                            AmountTable.Columns.Add("Instrument_Type", typeof(string));
                            AmountTable.Columns.Add("Instrument_TypeCode", typeof(string));
                            AmountTable.Columns.Add("Instrument_No", typeof(string));
                            AmountTable.Columns.Add("InstrumentDate", typeof(DateTime));
                            AmountTable.Columns.Add("Amount", typeof(float));
                            AmountTable.Columns.Add("Share_No", typeof(int));
                            AmountTable.Rows.Add(1, "Payment/Debit", "Dr", bank_account_no, dtbl.Rows[0]["Sch_Code"].ToString(), "", "Voucher", "VOU", "", DateTime.Today, (float)Convert.ToDecimal(deposit_amount), 0);
                            AmountTable.Rows.Add(2, "Receipt/Credit", "Cr", acno, dtbl.Rows[0]["Sch_Code"].ToString(), "", "Voucher", "VOU", "", DateTime.Today, (float)Convert.ToDecimal(deposit_amount), 0);

                            string getGLDetails = "SELECT a.GL_Code, a.GL_Name FROM Gen_GLHeadMaster_M_Tbl a " +
                                                  "INNER JOIN Inv_Master_M_Tbl b ON a.GL_Code = b.Gl_Code " +
                                                  "WHERE b.Global_AccNo = @BankAccNo";

                            SqlCommand glCmd = new SqlCommand(getGLDetails, connection);
                            glCmd.Parameters.AddWithValue("@BankAccNo", bank_account_no);
                            DataSet glDataSet = new DataSet();
                            SqlDataAdapter glAdapter = new SqlDataAdapter(glCmd);
                            glAdapter.Fill(glDataSet);

                            DataTable GlSlnoTable = new DataTable();
                            GlSlnoTable.Columns.Add("Sl_No", typeof(int));
                            GlSlnoTable.Columns.Add("Gl_Code", typeof(string));
                            GlSlnoTable.Columns.Add("Gl_Name", typeof(string));
                            GlSlnoTable.Columns.Add("SubTranType", typeof(string));
                            GlSlnoTable.Columns.Add("Cash", typeof(float));
                            GlSlnoTable.Columns.Add("Transfer", typeof(float));

                            // Add Debit Entry (Dr) from Query Results
                            if (glDataSet.Tables.Count > 0 && glDataSet.Tables[0].Rows.Count > 0)
                            {
                                DataRow drEntry = glDataSet.Tables[0].Rows[0];
                                drGlCode = drEntry["GL_Code"].ToString(); // Store Dr GL Code
                                GlSlnoTable.Rows.Add(1, drEntry["GL_Code"].ToString(), drEntry["GL_Name"].ToString(), "Dr", 0, deposit_amount);
                            }

                            // Construct Credit Entries (Cr) from gltable
                            for (int n = 0; n < gltable.Rows.Count; n++)
                            {
                                float cash = float.Parse(gltable.Rows[n]["Cash"].ToString());
                                string type = gltable.Rows[n]["CreditDebit"].ToString(); // Assuming this column exists

                                if (cash > 0 && type.Equals("Cr", StringComparison.OrdinalIgnoreCase))
                                {
                                    crGlCode = gltable.Rows[n]["Glcode"].ToString();
                                    GlSlnoTable.Rows.Add(2, gltable.Rows[n]["Glcode"].ToString(), gltable.Rows[n]["DisplayName"].ToString(), "Cr", 0, deposit_amount);
                                }
                            }
                            SqlCommand cmd = new SqlCommand("Gen_PrepaidCard_Sp", connection);

                            cmd.Parameters.AddWithValue("@Flag", "FUND_TRANSFER");
                            cmd.Parameters.AddWithValue("@Card_CorpCode", "");
                            cmd.Parameters.AddWithValue("@AccNo", "");
                            cmd.Parameters.AddWithValue("@DemandDate", "");
                            cmd.Parameters.AddWithValue("@CustId", "");
                            cmd.Parameters.AddWithValue("@MobNo", "");
                            cmd.Parameters.AddWithValue("@KitID", "");
                            //cmd.Parameters.AddWithValue("@CardRefNo", "");
                            cmd.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                            cmd.Parameters.AddWithValue("@PageNo", "");
                            cmd.Parameters.AddWithValue("@NoOfRows", "");
                            cmd.Parameters.AddWithValue("@Amount", deposit_amount);
                            cmd.Parameters.AddWithValue("@AccNoDr", bank_account_no);
                            cmd.Parameters.AddWithValue("@AccNoCr", acno);
                            cmd.Parameters.AddWithValue("@SubTranType", "Cr");

                            cmd.Parameters.AddWithValue("@DrGlCode", drGlCode);
                            cmd.Parameters.AddWithValue("@CrGlCode", crGlCode);
                            cmd.Parameters.AddWithValue("@DrSchcode", drSchCode);
                            cmd.Parameters.AddWithValue("@CrSchcode", crSchCode);

                            cmd.Parameters.AddWithValue("@MakerId", dtbl.Rows[0]["MakerID"].ToString());
                            cmd.Parameters.AddWithValue("@Makingtime", DateTime.Now);
                            cmd.Parameters.AddWithValue("@CheckerId", dtbl.Rows[0]["CheckerID"].ToString());
                            cmd.Parameters.AddWithValue("@Checkingtime", DateTime.Now);
                            cmd.Parameters.AddWithValue("@Agentcode", request.Agent_Id);
                            string agent_id = request.Agent_Id;
                            // string agent_id = request.Agent_Id;
                            if (!string.IsNullOrEmpty(agent_id) && agent_id != "NULL")
                            {
                                using (SqlCommand cmAgent = new SqlCommand("SELECT First_Name FROM Gen_UserRegistration_M_Tbl WHERE UserId=@usr", connection))
                                {
                                    cmAgent.Parameters.AddWithValue("@usr", agent_id);
                                    using (SqlDataAdapter dat1 = new SqlDataAdapter(cmAgent))
                                    {
                                        DataTable agentname = new DataTable();
                                        dat1.Fill(agentname);
                                        if (agentname.Rows.Count > 0)
                                        {
                                            cmd.Parameters.AddWithValue("@Narration", "Agent Transaction - " + agentname.Rows[0]["First_Name"].ToString());
                                        }
                                        else
                                        {
                                            cmd.Parameters.AddWithValue("@Narration", "Agent Transaction");
                                        }
                                    }
                                }
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@Narration", "Agent Transaction");
                            }
                            cmd.CommandType = CommandType.StoredProcedure;
                            connection.Open();
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            throw ex;
                        }
                    }


                    else
                    {
                        try
                        {
                            
                            string  trans_c = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");


                                SqlCommand com_T = new SqlCommand(trans_c, connection);

                    string acnoTr = "", GlcodeTr = "", schcodeTr = "", agent_id = request.Agent_Id;
                    string TranNo = "", TranNo_T = "";
                    //if (agent_id != "" && agent_id != "NULL")
                    //{
                    //    string usr = "select y.Acc_Agent,gl.Gl_Code,gl.Sch_Code from Gen_UserRegistration_M_Tbl x inner join Hr_Employee_M_Tbl y on x.Employee=y.Emp_Id inner join GeneralAccount_Master_M_Tbl gl on gl.GlobalAccNo=y.Acc_Agent where UserId=@usr";
                    //    SqlCommand cm = new SqlCommand(usr, connection);
                    //    cm.Parameters.AddWithValue("@usr", agent_id);
                    //    DataSet T_dst = new DataSet();
                    //    SqlDataAdapter dat_T = new SqlDataAdapter();
                    //    dat_T.SelectCommand = cm;
                    //    dat_T.Fill(T_dst);
                    //    DataTable agentname = T_dst.Tables[0];
                    //    if (agentname.Rows.Count > 0)
                    //    {
                    //        acnoTr = agentname.Rows[0]["Acc_Agent"].ToString();
                    //        GlcodeTr = agentname.Rows[0]["Gl_Code"].ToString();
                    //        schcodeTr = agentname.Rows[0]["Sch_Code"].ToString();
                    //    }
                    //}

                    TranNo = "LONM" + "-" + ComManagerClass.getRandomNo() + "-" + dtbl.Rows[0]["Br_Code"].ToString() + "-" + dtbl.Rows[0]["Sch_Code"].ToString();
                            tran_Number = TranNo;
                     string VrNo = "", Temp_VrNo = "";
                    string getVno = "select  (select [Next_AccNo]  from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='VoucherNo') as 'Vrno',(select [Next_AccNo]  from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='TempVoucherNo') as 'TempVrNo'";
                    SqlCommand Vcm = new SqlCommand(getVno, connection);
                    Vcm.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                    DataSet V_dst = new DataSet();
                    SqlDataAdapter dat_V = new SqlDataAdapter();
                    dat_V.SelectCommand = Vcm;
                    dat_V.Fill(V_dst);
                    DataTable VrNoTbl = V_dst.Tables[0];
                    if (VrNoTbl.Rows.Count > 0)
                    {
                        VrNo = VrNoTbl.Rows[0]["Vrno"].ToString();
                        Temp_VrNo = VrNoTbl.Rows[0]["TempVrNo"].ToString();
                    }

                    string GLCODE = "";
                    for (int n = 0; gltable.Rows.Count > n; n++)
                    {
                        float cash = float.Parse(gltable.Rows[n]["Cash"].ToString());
                        if (cash > 0)
                            GLCODE = gltable.Rows[n]["Glcode"].ToString();
                    }


                               com_T.Parameters.AddWithValue("@Is_AgentTrans", "Y");
                              com_T.Parameters.AddWithValue("@Transfer", 0);


                      com_T.Parameters.AddWithValue("@tranid", TranNo);
                    com_T.Parameters.AddWithValue("@tranid_T", "");
                    com_T.Parameters.AddWithValue("@acno", acno);
                    com_T.Parameters.AddWithValue("@trandate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@agentid", agent_id);
                    com_T.Parameters.AddWithValue("@amount", deposit_amount);
                    com_T.Parameters.AddWithValue("@entrydate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@balance", pbal);
                    com_T.Parameters.AddWithValue("@brcode", dtbl.Rows[0]["Br_Code"].ToString());
                    com_T.Parameters.AddWithValue("@trantype", "C");
                    com_T.Parameters.AddWithValue("@schcode", dtbl.Rows[0]["Sch_Code"].ToString());
                    com_T.Parameters.AddWithValue("@Glcode", GLCODE); //?
                    com_T.Parameters.AddWithValue("@vrno", VrNo); //?
                    com_T.Parameters.AddWithValue("@particular", "");
                    com_T.Parameters.AddWithValue("@trfunction", "TRAN");
                    com_T.Parameters.AddWithValue("@efdate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@transubtype", "Cr"); // Cr Dr
                    com_T.Parameters.AddWithValue("@tvrno", Temp_VrNo); //?
                    com_T.Parameters.AddWithValue("@obrcode", dtbl.Rows[0]["Br_Code"].ToString());
                    com_T.Parameters.AddWithValue("@mid", agent_id);
                    com_T.Parameters.AddWithValue("@isib", "N");
                    com_T.Parameters.AddWithValue("@mtime", DateTime.Now);
                    com_T.Parameters.AddWithValue("@authr", "Y");
                    com_T.Parameters.AddWithValue("@edit", "Y");

                            connection.Open();
                              int i = com_T.ExecuteNonQuery();
                    //connection.Close();
                    if (i > 0)
                    {
                        string update_vr = "UPDATE Gen_NextNo_M_Tbl SET Next_AccNo=(@Voucherno+1) where NextType_Code='VoucherNo' and Br_Code=@Brcode";
                        update_vr = update_vr + " ; " + " UPDATE Gen_NextNo_M_Tbl SET Next_AccNo = (@Tempvrno + 1) where NextType_Code = 'TempVoucherNo' and Br_Code = @Brcode";
                        SqlCommand com_update_vr = new SqlCommand(update_vr, connection);
                        com_update_vr.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                        com_update_vr.Parameters.AddWithValue("@Voucherno", VrNo);
                        com_update_vr.Parameters.AddWithValue("@Tempvrno", Temp_VrNo);
                        com_update_vr.ExecuteNonQuery();
                    }
                    Date = DateTime.Now.ToString("dd-MM-yyyy");
                    Time = DateTime.Now.ToString("hh:mm:ss");
                    ac = "xxxx" + acno;
                    AccNo = "xxxx" + ac.Substring((ac.Length - 4), 4);
                    acc_number = AccNo;


                   // com_T.Parameters.AddWithValue("@acnoTr", acnoTr);
                    //com_T.Parameters.AddWithValue("@schcodeTr", schcodeTr);
                    //com_T.Parameters.AddWithValue("@GlcodeTr", GlcodeTr);
                   // com_T.Parameters.AddWithValue("@transubtypeTr", "Dr");

                            //SqlCommand cmd = new SqlCommand("Gen_Tran_Manager_Sp", connection);
                            //cmd.Parameters.AddWithValue("@Accno", acno);
                            //cmd.Parameters.AddWithValue("@Cash", deposit_amount);
                            //cmd.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                            //cmd.Parameters.AddWithValue("@Schcode", dtbl.Rows[0]["Sch_Code"].ToString());
                            //cmd.Parameters.AddWithValue("@Balance", pbal);
                            //cmd.Parameters.AddWithValue("@Trdate", DateTime.Now);
                            //cmd.Parameters.AddWithValue("@Transacteddate", DateTime.Now);
                            //cmd.Parameters.AddWithValue("@Effectivedate", DateTime.Now);
                            //cmd.Parameters.AddWithValue("@TranType", "C");
                            //cmd.Parameters.AddWithValue("@SubTranType", "Cr");
                            //cmd.Parameters.AddWithValue("@IntUpto", DateTime.Now);
                            //cmd.Parameters.AddWithValue("@TranFunction", "Loan");
                            //cmd.Parameters.AddWithValue("@IsAgentTrans", "Y");
                            //cmd.Parameters.AddWithValue("@Agentcode", request.Agent_Id);
                            //cmd.Parameters.AddWithValue("@Editable", "Y");
                            //cmd.Parameters.AddWithValue("@Authorised", "Y");
                            //cmd.Parameters.AddWithValue("@MakerId", dtbl.Rows[0]["MakerID"].ToString());
                            //cmd.Parameters.AddWithValue("@Makingtime", DateTime.Now);
                            //cmd.Parameters.AddWithValue("@CheckerId", dtbl.Rows[0]["CheckerID"].ToString());
                            //cmd.Parameters.AddWithValue("@Checkingtime", DateTime.Now);
                            //cmd.Parameters.AddWithValue("@Amount", deposit_amount);
                            //cmd.Parameters.AddWithValue("@GlTable", gltable);
                            //cmd.Parameters.AddWithValue("@flag", "INSERT");
                            //cmd.Parameters.AddWithValue("@IntBal", ibal);
                            //cmd.Parameters.AddWithValue("@PenalIntBal", pibal);

                            //Date = DateTime.Now.ToString("dd-MM-yyyy");
                            //Time = DateTime.Now.ToString("hh:mm:ss");
                            //ac = "xxxx" + acno;
                            //AccNo = "xxxx" + ac.Substring((ac.Length - 4), 4);
                            //acc_number = AccNo;
                            
                            //SqlParameter returnParameter = cmd.Parameters.Add("@ReturnID", SqlDbType.NVarChar, 50);
                            //returnParameter.Direction = ParameterDirection.Output;
                            //SqlParameter returnParameter1 = cmd.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 100);
                            //returnParameter1.Direction = ParameterDirection.Output;
                            //SqlParameter returnParameter2 = cmd.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 2);
                            //returnParameter2.Direction = ParameterDirection.Output;
                            //cmd.CommandType = CommandType.StoredProcedure;

                            //connection.Open();
                            //cmd.ExecuteNonQuery();

                            //ReturnMessage = returnParameter1.Value == null ? "" : (string)returnParameter1.Value;
                            //ReturnID = returnParameter.Value == null ? "" : (string)returnParameter.Value;
                            //tran_Number = ReturnID;
                            //ReturnStatus = returnParameter2.Value == null ? "" : (string)returnParameter2.Value;
                            connection.Close();
                        }
                        catch (Exception ex)
                        {
                            throw ex;
                        }
                    }



                }

                if (dtbl.Rows[0]["Ln_Status"].ToString() == "C")
                {
                    return Json(new { receipt = new { Closed = new { status = "N", msg = "Loan Already Closed" } } });
                }
                else
                {
                    AccNo = acc_number;  
                     Date = DateTime.Now.ToString("dd-MM-yyyy");
                     Time = DateTime.Now.ToString("hh:mm:ss");
                    return Json(new { receipt = new { data = new { status = "Y", msg = "Success", AccNo, Date, Time,TRAN_ID = tran_Number, dat } } });

                     

                    //return Json(new { receipt = new { data = new { status = "Y", msg = "Success" } } });

                }
            }
            return Json(new { receipt = new { error = new { status = "N", msg = "Account number cannot be empty!" } } });
        }

        public class LoanReceiptCashRequest
        {
            public string account_no { get; set; }
            public string deposit_amount { get; set; }
            public string Agent_Id { get; set; }
            public string bank_account_no { get; set; }
            public string TranType { get; set; }

        } 

        //// POST api/Account/LoanReceiptCash
        //[Route("LoanReceiptCash")]
        //public object LoanReceiptCash(LoanReceiptCashRequest request)
        //{
        //    string acno = request.account_no;
        //    string deposit_amount = request.deposit_amount;
        //    string bank_account_no = request.bank_account_no;
        //    string TranType = request.TranType;

        //    if (deposit_amount == "")
        //        return Json(new { receipt = new { error = new { status = "N", msg = "Enter Deposit Amount!" } } });
        //    int dep = Convert.ToInt32(deposit_amount);
        //    string ReturnMessage;
        //    string ReturnID;
        //    string ReturnStatus;
        //    double tempamt = 0;
        //    double.TryParse(deposit_amount, out tempamt);
        //    int pbal = 0;
        //    int ibal = 0;
        //    int pibal = 0;
        //    string Time;
        //    string Date;
        //    string ac;
        //    string AccNo;
        //    string trans;


        //    if (acno != "")
        //    {
        //        processManager pm = new processManager();
        //        ConnectionClass cc = new ConnectionClass();
        //        SqlConnection connection = cc.getConnection();
        //        string sql = "select * from Loan_Master_M_Tbl l inner join Gen_SchemeMaster_P_Tbl g on l.Sch_Code=g.Sch_Code where g.Sch_Type='LON' and l.Ln_GlobalAccNo=@acno";
        //        SqlCommand comm = new SqlCommand(sql, connection);
        //        comm.Parameters.AddWithValue("@acno", acno);
        //        DataSet dSet = new DataSet();
        //        SqlDataAdapter da = new SqlDataAdapter();
        //        da.SelectCommand = comm;
        //        da.Fill(dSet);
        //        if (dSet.Tables[0].Rows.Count <= 0)
        //            return Json(new { receipt = new { error = new { status = "N", msg = "Account Number Does Not Exist!" } } });
        //        DataTable dtbl = dSet.Tables[0];
        //        DataTable gltable = new DataTable();
        //        try
        //        {
        //            SqlCommand cmm = new SqlCommand();
        //            cmm = new SqlCommand("Gen_TranAccountNo_Select_Sp", connection);
        //            cmm.Parameters.AddWithValue("@Scheme", dtbl.Rows[0]["Sch_Code"].ToString());
        //            cmm.Parameters.AddWithValue("@AccNo", acno);
        //            cmm.Parameters.AddWithValue("@Subtrantype", "Cr");
        //            cmm.Parameters.AddWithValue("@Type", dtbl.Rows[0]["Ln_Type"].ToString());
        //            cmm.Parameters.AddWithValue("@Flag", "Glcode_App");

        //            SqlDataAdapter sdr = new SqlDataAdapter();
        //            sdr.SelectCommand = cmm;
        //            sdr.SelectCommand.CommandType = CommandType.StoredProcedure;
        //            sdr.Fill(gltable);

        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }

        //        DataTable dt = new DataTable();
        //        SqlCommand sq = new SqlCommand();
        //        sq = new SqlCommand("Loan_Calculation_Manager_Sp", connection);
        //        sq.Parameters.AddWithValue("@Accno", acno);
        //        sq.Parameters.AddWithValue("@Demanddate", DateTime.Now);
        //        sq.Parameters.AddWithValue("@flag", null);
        //        SqlDataAdapter sd = new SqlDataAdapter();
        //        sd.SelectCommand = sq;
        //        sd.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        sd.Fill(dt);
        //        string sql1 = "select p.Lnp_PrincipalAcc,p.Lnp_InterestAcc,p.Lnp_PenalInterestAcc,p.Lnp_IntRebateAcc from Gen_Scheme_Loan_P_Tbl p inner join Loan_Master_M_Tbl m on p.Sch_Code=m.Sch_Code where m.Ln_GlobalAccNo=@acno";
        //        SqlCommand sqc = new SqlCommand(sql1, connection);
        //        sqc.Parameters.AddWithValue("@acno", acno);
        //        DataSet dst = new DataSet();
        //        SqlDataAdapter da1 = new SqlDataAdapter();
        //        da1.SelectCommand = sqc;
        //        da1.Fill(dst);
        //        DataTable dt4 = dst.Tables[0];
        //        string Principal = dt4.Rows[0]["Lnp_PrincipalAcc"].ToString();
        //        string Interest = dt4.Rows[0]["Lnp_InterestAcc"].ToString();
        //        string Penal = dt4.Rows[0]["Lnp_PenalInterestAcc"].ToString();
        //        string IntRebate = dt4.Rows[0]["Lnp_IntRebateAcc"].ToString();
        //        for (int i = (dt.Rows.Count - 1); i >= 0; i--)
        //        {
        //            double temppayable = 0;

        //            double.TryParse(dt.Rows[i]["Balance"].ToString() == null ? "0" : dt.Rows[i]["Balance"].ToString(), out temppayable);
        //            if (tempamt >= temppayable)
        //            {
        //                if (temppayable >= 0)
        //                {
        //                    dt.Rows[i]["Current Receipt"] = dt.Rows[i]["Balance"];
        //                    //...............................
        //                    for (int k = (gltable.Rows.Count - 1); k >= 0; k--)
        //                    {
        //                        string glcode = gltable.Rows[k]["Glcode"].ToString();
        //                        string particular = dt.Rows[i]["Particular"].ToString();

        //                        if (particular == "Principal Amount")
        //                        {
        //                            if (glcode == Principal)
        //                            {
        //                                gltable.Rows[k]["Cash"] = dt.Rows[i]["Current Receipt"];

        //                            }

        //                        }
        //                        else if (particular == "Interest")
        //                        {
        //                            if (glcode == Interest)
        //                            {
        //                                gltable.Rows[k]["Cash"] = dt.Rows[i]["Current Receipt"];

        //                            }

        //                        }
        //                        else if (particular == "Penal Interest")
        //                        {
        //                            if (glcode == Penal)
        //                            {
        //                                gltable.Rows[k]["Cash"] = dt.Rows[i]["Current Receipt"];

        //                            }

        //                        }
        //                    }
        //                    //...............................
        //                    //gltable.Rows[i]["Cash"] = dt.Rows[i]["Balance"];
        //                    tempamt = tempamt - temppayable;
        //                }
        //                else
        //                {
        //                    dt.Rows[i]["Current Receipt"] = 0;

        //                }
        //            }
        //            else if (tempamt <= temppayable && tempamt >= 0)
        //            {
        //                if (temppayable >= 0)
        //                {

        //                    dt.Rows[i]["Current Receipt"] = tempamt;

        //                    //.......................
        //                    for (int j = (gltable.Rows.Count - 1); j >= 0; j--)
        //                    {
        //                        string glcode = gltable.Rows[j]["Glcode"].ToString();
        //                        string particular = dt.Rows[i]["Particular"].ToString();

        //                        if (particular == "Principal Amount")
        //                        {
        //                            if (glcode == Principal)
        //                            {
        //                                gltable.Rows[j]["Cash"] = dt.Rows[i]["Current Receipt"];

        //                            }

        //                        }
        //                        else if (particular == "Interest")
        //                        {
        //                            if (glcode == Interest)
        //                            {
        //                                gltable.Rows[j]["Cash"] = dt.Rows[i]["Current Receipt"];

        //                            }

        //                        }
        //                        else if (particular == "Penal Interest")
        //                        {
        //                            if (glcode == Penal)
        //                            {
        //                                gltable.Rows[j]["Cash"] = dt.Rows[i]["Current Receipt"];

        //                            }

        //                        }

        //                    }
        //                    //......................................

        //                    //gltable.Rows[i]["Cash"] = tempamt;
        //                    tempamt = tempamt - tempamt;
        //                }
        //                else
        //                {
        //                    dt.Rows[i]["Current Receipt"] = 0;

        //                }
        //            }
        //            else
        //            {
        //                dt.Rows[i]["Current Receipt"] = 0;

        //            }
        //        }
        //        int pb = Convert.ToInt32(dt.Rows[0]["Balance"]);
        //        int pcr = Convert.ToInt32(dt.Rows[0]["Current Receipt"]);
        //        pbal = pb - pcr;
        //        int ib = Convert.ToInt32(dt.Rows[1]["Balance"]);
        //        int icr = Convert.ToInt32(dt.Rows[1]["Current Receipt"]);
        //        ibal = ib - icr;

        //        int pib = Convert.ToInt32(dt.Rows[2]["Balance"]);
        //        int picr = Convert.ToInt32(dt.Rows[2]["Current Receipt"]);
        //        pibal = pib - picr;

        //        DataTable dat = new DataTable();
        //        dat.Columns.Add("Particular");
        //        dat.Rows.Add("");
        //        dat.Rows.Add("");
        //        dat.Rows.Add("");
        //        dat.Rows.Add("");
        //        dat.Rows.Add("");
        //        dat.Columns.Add("Current Receipt");

        //        for (int i = (dt.Rows.Count - 1); i >= 0; i--)
        //        {
        //            string tmp;
        //            string prc;
        //            tmp = dt.Rows[i]["Current Receipt"].ToString();
        //            dat.Rows[i]["Current Receipt"] = tmp;
        //            prc = dt.Rows[i]["Particular"].ToString();
        //            dat.Rows[i]["Particular"] = prc;
        //        }

        //        if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes")
        //        {
        //            string VrNo = "", Temp_VrNo = "";
        //            string getVno = "select  (select [Next_AccNo]  from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='VoucherNo') as 'Vrno',(select [Next_AccNo]  from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='TempVoucherNo') as 'TempVrNo'";
        //            SqlCommand Vcm = new SqlCommand(getVno, connection);
        //            Vcm.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
        //            DataSet V_dst = new DataSet();
        //            SqlDataAdapter dat_V = new SqlDataAdapter();
        //            dat_V.SelectCommand = Vcm;
        //            dat_V.Fill(V_dst);
        //            DataTable VrNoTbl = V_dst.Tables[0];
        //            if (VrNoTbl.Rows.Count > 0)
        //            {
        //                VrNo = VrNoTbl.Rows[0]["Vrno"].ToString();
        //                Temp_VrNo = VrNoTbl.Rows[0]["TempVrNo"].ToString();
        //            }

        //            string GLCODE = "";
        //            for (int n = 0; gltable.Rows.Count > n; n++)
        //            {
        //                float cash = float.Parse(gltable.Rows[n]["Cash"].ToString());
        //                if (cash > 0)
        //                    GLCODE = gltable.Rows[n]["Glcode"].ToString();
        //            }

        //            trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");
        //            trans = trans + " ; " + "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acnoTr, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcodeTr,@GlcodeTr,@vrno,@particular,@trfunction,@efdate,@transubtypeTr,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)";

        //            SqlCommand com_T = new SqlCommand(trans, connection);

        //            string acnoTr = "", GlcodeTr = "", schcodeTr = "", agent_id = request.Agent_Id;
        //            string TranNo = "", TranNo_T = "";
        //            if (agent_id != "" && agent_id != "NULL")
        //            {
        //                string usr = "select y.Acc_Agent,gl.Gl_Code,gl.Sch_Code from Gen_UserRegistration_M_Tbl x inner join Hr_Employee_M_Tbl y on x.Employee=y.Emp_Id inner join GeneralAccount_Master_M_Tbl gl on gl.GlobalAccNo=y.Acc_Agent where UserId=@usr";
        //                SqlCommand cm = new SqlCommand(usr, connection);
        //                cm.Parameters.AddWithValue("@usr", agent_id);
        //                DataSet T_dst = new DataSet();
        //                SqlDataAdapter dat_T = new SqlDataAdapter();
        //                dat_T.SelectCommand = cm;
        //                dat_T.Fill(T_dst);
        //                DataTable agentname = T_dst.Tables[0];
        //                if (agentname.Rows.Count > 0)
        //                {
        //                    acnoTr = agentname.Rows[0]["Acc_Agent"].ToString();
        //                    GlcodeTr = agentname.Rows[0]["Gl_Code"].ToString();
        //                    schcodeTr = agentname.Rows[0]["Sch_Code"].ToString();
        //                }
        //            }

        //            TranNo = "LONM" + "-" + ComManagerClass.getRandomNo() + "-" + dtbl.Rows[0]["Br_Code"].ToString() + "-" + dtbl.Rows[0]["Sch_Code"].ToString();
        //            com_T.Parameters.AddWithValue("@Is_AgentTrans", "Y");
        //            com_T.Parameters.AddWithValue("@Transfer", deposit_amount);
        //            com_T.Parameters.AddWithValue("@tranid", TranNo);
        //            com_T.Parameters.AddWithValue("@tranid_T", "");
        //            com_T.Parameters.AddWithValue("@acno", acno);
        //            com_T.Parameters.AddWithValue("@trandate", DateTime.Now);
        //            com_T.Parameters.AddWithValue("@agentid", agent_id);
        //            com_T.Parameters.AddWithValue("@amount", deposit_amount);
        //            com_T.Parameters.AddWithValue("@entrydate", DateTime.Now);
        //            com_T.Parameters.AddWithValue("@balance", pbal);
        //            com_T.Parameters.AddWithValue("@brcode", dtbl.Rows[0]["Br_Code"].ToString());
        //            com_T.Parameters.AddWithValue("@trantype", "T");
        //            com_T.Parameters.AddWithValue("@schcode", dtbl.Rows[0]["Sch_Code"].ToString());
        //            com_T.Parameters.AddWithValue("@Glcode", GLCODE); //?
        //            com_T.Parameters.AddWithValue("@vrno", VrNo); //?
        //            com_T.Parameters.AddWithValue("@particular", "");
        //            com_T.Parameters.AddWithValue("@trfunction", "Loan");
        //            com_T.Parameters.AddWithValue("@efdate", DateTime.Now);
        //            com_T.Parameters.AddWithValue("@transubtype", "Cr"); // Cr Dr
        //            com_T.Parameters.AddWithValue("@tvrno", Temp_VrNo); //?
        //            com_T.Parameters.AddWithValue("@obrcode", dtbl.Rows[0]["Br_Code"].ToString());
        //            com_T.Parameters.AddWithValue("@mid", agent_id);
        //            com_T.Parameters.AddWithValue("@isib", "N");
        //            com_T.Parameters.AddWithValue("@mtime", DateTime.Now);
        //            com_T.Parameters.AddWithValue("@authr", "Y");
        //            com_T.Parameters.AddWithValue("@edit", "Y");
        //            com_T.Parameters.AddWithValue("@acnoTr", acnoTr);
        //            com_T.Parameters.AddWithValue("@schcodeTr", schcodeTr);
        //            com_T.Parameters.AddWithValue("@GlcodeTr", GlcodeTr);
        //            com_T.Parameters.AddWithValue("@transubtypeTr", "Dr");
        //            int i = com_T.ExecuteNonQuery();
        //            connection.Close();
        //            if (i > 0)
        //            {
        //                string update_vr = "UPDATE Gen_NextNo_M_Tbl SET Next_AccNo=(@Voucherno+1) where NextType_Code='VoucherNo' and Br_Code=@Brcode";
        //                update_vr = update_vr + " ; " + " UPDATE Gen_NextNo_M_Tbl SET Next_AccNo = (@Tempvrno + 1) where NextType_Code = 'TempVoucherNo' and Br_Code = @Brcode";
        //                SqlCommand com_update_vr = new SqlCommand(update_vr, connection);
        //                com_update_vr.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
        //                com_update_vr.Parameters.AddWithValue("@Voucherno", VrNo);
        //                com_update_vr.Parameters.AddWithValue("@Tempvrno", Temp_VrNo);
        //                com_update_vr.ExecuteNonQuery();
        //            }
        //            Date = DateTime.Now.ToString("dd-MM-yyyy");
        //            Time = DateTime.Now.ToString("hh:mm:ss");
        //            ac = "xxxx" + acno;
        //            AccNo = "xxxx" + ac.Substring((ac.Length - 4), 4);

        //        }

        //        else
        //        {
        //            try
        //            {
        //                SqlCommand cmd = new SqlCommand();
        //                cmd = new SqlCommand("Gen_Tran_Manager_Sp", connection);
        //                cmd.Parameters.AddWithValue("@Accno", acno);
        //                cmd.Parameters.AddWithValue("@Cash", deposit_amount);
        //                // cmd.Parameters.AddWithValue("@Tran_no", dtbl.Rows[0]["Tran_No"].ToString());
        //                cmd.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
        //                cmd.Parameters.AddWithValue("@Schcode", dtbl.Rows[0]["Sch_Code"].ToString());
        //                cmd.Parameters.AddWithValue("@Balance", pbal);
        //                cmd.Parameters.AddWithValue("@Trdate", DateTime.Now);
        //                cmd.Parameters.AddWithValue("@Transacteddate", DateTime.Now);
        //                cmd.Parameters.AddWithValue("@Effectivedate", DateTime.Now);
        //                cmd.Parameters.AddWithValue("@TranType", "C");
        //                cmd.Parameters.AddWithValue("@SubTranType", "Cr");
        //                cmd.Parameters.AddWithValue("@IntUpto", DateTime.Now);
        //                cmd.Parameters.AddWithValue("@TranFunction", "Loan");
        //                cmd.Parameters.AddWithValue("@IsAgentTrans", "Y");
        //                cmd.Parameters.AddWithValue("@Agentcode", request.Agent_Id); // dtbl.Rows[0]["Ln_Agent_Code"].ToString()
        //                cmd.Parameters.AddWithValue("@Editable", "Y");
        //                cmd.Parameters.AddWithValue("@Authorised", "Y");
        //                cmd.Parameters.AddWithValue("@MakerId", dtbl.Rows[0]["MakerID"].ToString());
        //                cmd.Parameters.AddWithValue("@Makingtime", DateTime.Now);
        //                cmd.Parameters.AddWithValue("@CheckerId", dtbl.Rows[0]["CheckerID"].ToString());
        //                cmd.Parameters.AddWithValue("@Checkingtime", DateTime.Now);
        //                cmd.Parameters.AddWithValue("@Amount", deposit_amount);
        //                cmd.Parameters.AddWithValue("@GlTable", gltable);
        //                cmd.Parameters.AddWithValue("@flag", "INSERT");
        //                cmd.Parameters.AddWithValue("@IntBal", ibal);
        //                cmd.Parameters.AddWithValue("@PenalIntBal", pibal);

        //                Date = DateTime.Now.ToString("dd-MM-yyyy");
        //                Time = DateTime.Now.ToString("hh:mm:ss");
        //                ac = "xxxx" + acno;
        //                AccNo = "xxxx" + ac.Substring((ac.Length - 4), 4);

        //                SqlParameter returnParameter = cmd.Parameters.Add("@ReturnID", SqlDbType.NVarChar, 50);
        //                returnParameter.Direction = ParameterDirection.Output;
        //                SqlParameter returnParameter1 = cmd.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 100);
        //                returnParameter1.Direction = ParameterDirection.Output;
        //                SqlParameter returnParameter2 = cmd.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 2);
        //                returnParameter2.Direction = ParameterDirection.Output;
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                connection.Open();
        //                cmd.ExecuteNonQuery();

        //                ReturnMessage = returnParameter1.Value == null ? "" : (string)returnParameter1.Value;
        //                ReturnID = returnParameter.Value == null ? "" : (string)returnParameter.Value;
        //                ReturnStatus = returnParameter2.Value == null ? "" : (string)returnParameter2.Value;
        //                connection.Close();

        //            }
        //            catch (Exception ex)
        //            {
        //                throw ex;
        //            }
        //        }





        //        if (dtbl.Rows[0]["Ln_Status"].ToString() == "C")
        //        {
        //            return Json(new { receipt = new { Closed = new { status = "N", msg = "Loan Already Closed" } } });
        //        }
        //        else
        //        {
        //            //return Json(new { receipt = new { data = new { status = "Y", msg = "Success", AccNo, Date, Time, dat } } });
        //            return Json(new { receipt = new { data = new { status = "Y", msg = "Success" } } });

        //        }
        //    }
        //    return Json(new { receipt = new { error = new { status = "N", msg = "Account number cannot be empty!" } } });
        //}

        //public class LoanReceiptCashRequest
        //{
        //    public string account_no { get; set; }
        //    public string deposit_amount { get; set; }
        //    public string Agent_Id { get; set; }
        //    public string bank_account_no { get; set; }
        //    public string TranType { get; set; }

        //}





        //.........................................................RDCLReceiptCash............................................................................................................

        // POST api/Account/LoanReceiptCash
        [Route("RDCLReceiptCash")]
        public object RDCLReceiptCash(RDCLReceiptCashRequest request)
        {
            string acno = request.account_no;
            string deposit_amount = request.deposit_amount;
            if (deposit_amount == "")
                return Json(new { receipt = new { error = new { status = "N", msg = "Enter Deposit Amount!" } } });
            int dep = Convert.ToInt32(deposit_amount);
            string ReturnMessage;
            string ReturnID;
            string ReturnStatus;
            double tempamt = 0;
            double.TryParse(deposit_amount, out tempamt);
            int pbal = 0;
            int ibal = 0;
            int pibal = 0;
            string Time;
            string Date;
            string ac;
            string AccNo = "";
            string trans;


            if (acno != "")
            {
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                string sql = "select * from RDCL_Master_M_Tbl r inner join Gen_SchemeMaster_P_Tbl g on r.Sch_Code=g.Sch_Code where g.Sch_Type='RDCL_T' and r.RDCL_GlobalAccNo=@acno";
                //string sql = "select L.*,S.Lnp_PrincipalAcc from Loan_Master_M_Tbl L inner join Gen_Scheme_Loan_P_Tbl S on L.Sch_Code = S.Sch_Code where L.Ln_GlobalAccNo=@acno";
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@acno", acno);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                if (dSet.Tables[0].Rows.Count <= 0)
                    //return Json(new { msg = "Account Number Does Not Exist!" });
                    return Json(new { receipt = new { error = new { status = "N", msg = "Account Number Does Not Exist!" } } });
                DataTable dtbl = dSet.Tables[0];

                DataTable gltable = new DataTable();
                try
                {
                    SqlCommand cmm = new SqlCommand();
                    cmm = new SqlCommand("Gen_TranAccountNo_Select_Sp", connection);
                    cmm.Parameters.AddWithValue("@Scheme", dtbl.Rows[0]["Sch_Code"].ToString());
                    cmm.Parameters.AddWithValue("@AccNo", acno);
                    cmm.Parameters.AddWithValue("@Subtrantype", "Cr");
                    cmm.Parameters.AddWithValue("@Type", dtbl.Rows[0]["RDCL_CollectionType"].ToString());
                    cmm.Parameters.AddWithValue("@Flag", "Glcode_App");

                    SqlDataAdapter sdr = new SqlDataAdapter();
                    sdr.SelectCommand = cmm;
                    sdr.SelectCommand.CommandType = CommandType.StoredProcedure;
                    sdr.Fill(gltable);

                }
                catch (Exception ex)
                {
                    throw ex;
                }


                DataTable dt = new DataTable();
                SqlCommand sq = new SqlCommand();
                sq = new SqlCommand("Loan_Calculation_Manager_Sp", connection);
                sq.Parameters.AddWithValue("@Accno", acno);
                sq.Parameters.AddWithValue("@Demanddate", DateTime.Now);
                sq.Parameters.AddWithValue("@flag", null);
                SqlDataAdapter sd = new SqlDataAdapter();
                sd.SelectCommand = sq;
                sd.SelectCommand.CommandType = CommandType.StoredProcedure;
                sd.Fill(dt);


                string sql1 = "select p.Lnp_PrincipalAcc,p.Lnp_InterestAcc,p.Lnp_PenalInterestAcc,p.Lnp_IntRebateAcc from Gen_Scheme_Loan_P_Tbl p inner join Loan_Master_M_Tbl m on p.Sch_Code=m.Sch_Code where m.Ln_GlobalAccNo=@acno";
                SqlCommand sqc = new SqlCommand(sql1, connection);
                sqc.Parameters.AddWithValue("@acno", acno);
                DataSet dst = new DataSet();
                SqlDataAdapter da1 = new SqlDataAdapter();
                da1.SelectCommand = sqc;
                da1.Fill(dst);
                DataTable dt4 = dst.Tables[0];
                string Principal = dt4.Rows[0]["Lnp_PrincipalAcc"].ToString();
                string Interest = dt4.Rows[0]["Lnp_InterestAcc"].ToString();
                string Penal = dt4.Rows[0]["Lnp_PenalInterestAcc"].ToString();
                string IntRebate = dt4.Rows[0]["Lnp_IntRebateAcc"].ToString();


                for (int i = (dt.Rows.Count - 1); i >= 0; i--)
                {
                    double temppayable = 0;

                    double.TryParse(dt.Rows[i]["Balance"].ToString() == null ? "0" : dt.Rows[i]["Balance"].ToString(), out temppayable);
                    if (tempamt >= temppayable)
                    {
                        if (temppayable >= 0)
                        {
                            dt.Rows[i]["Current Receipt"] = dt.Rows[i]["Balance"];
                            //...............................
                            for (int k = (gltable.Rows.Count - 1); k >= 0; k--)
                            {
                                string glcode = gltable.Rows[k]["Glcode"].ToString();
                                string particular = dt.Rows[i]["Particular"].ToString();

                                if (particular == "Principal Amount")
                                {
                                    if (glcode == Principal)
                                    {
                                        gltable.Rows[k]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }
                                else if (particular == "Interest")
                                {
                                    if (glcode == Interest)
                                    {
                                        gltable.Rows[k]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }
                                else if (particular == "Penal Interest")
                                {
                                    if (glcode == Penal)
                                    {
                                        gltable.Rows[k]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }
                            }
                            //...............................
                            //gltable.Rows[i]["Cash"] = dt.Rows[i]["Balance"];
                            tempamt = tempamt - temppayable;
                        }
                        else
                        {
                            dt.Rows[i]["Current Receipt"] = 0;

                        }
                    }
                    else if (tempamt <= temppayable && tempamt >= 0)
                    {
                        if (temppayable >= 0)
                        {

                            dt.Rows[i]["Current Receipt"] = tempamt;

                            //.......................
                            for (int j = (gltable.Rows.Count - 1); j >= 0; j--)
                            {
                                string glcode = gltable.Rows[j]["Glcode"].ToString();
                                string particular = dt.Rows[i]["Particular"].ToString();

                                if (particular == "Principal Amount")
                                {
                                    if (glcode == Principal)
                                    {
                                        gltable.Rows[j]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }
                                else if (particular == "Interest")
                                {
                                    if (glcode == Interest)
                                    {
                                        gltable.Rows[j]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }
                                else if (particular == "Penal Interest")
                                {
                                    if (glcode == Penal)
                                    {
                                        gltable.Rows[j]["Cash"] = dt.Rows[i]["Current Receipt"];

                                    }

                                }

                                //else if (glcode == Interest)
                                //{
                                //    if (particular == "Principal Amount")
                                //        gltable.Rows[j]["Cash"] = dt.Rows[j]["Current Receipt"];
                                //    if (particular == "Interest")
                                //        gltable.Rows[j]["Cash"] = dt.Rows[j]["Current Receipt"];
                                //    if (particular == "Penal Interest")
                                //        gltable.Rows[j]["Cash"] = dt.Rows[j]["Current Receipt"];
                                //}
                                //else
                                //{
                                //    if (particular == "Principal Amount")
                                //        gltable.Rows[j]["Cash"] = dt.Rows[j]["Current Receipt"];
                                //    if (particular == "Interest")
                                //        gltable.Rows[j]["Cash"] = dt.Rows[j]["Current Receipt"];
                                //    if (particular == "Penal Interest")
                                //        gltable.Rows[j]["Cash"] = dt.Rows[j]["Current Receipt"];
                                //}
                            }
                            //......................................

                            //gltable.Rows[i]["Cash"] = tempamt;
                            tempamt = tempamt - tempamt;
                        }
                        else
                        {
                            dt.Rows[i]["Current Receipt"] = 0;

                        }
                    }
                    else
                    {
                        dt.Rows[i]["Current Receipt"] = 0;

                    }
                }

                int pb = Convert.ToInt32(dt.Rows[0]["Balance"]);
                int pcr = Convert.ToInt32(dt.Rows[0]["Current Receipt"]);
                pbal = pb - pcr;

                int ib = Convert.ToInt32(dt.Rows[1]["Balance"]);
                int icr = Convert.ToInt32(dt.Rows[1]["Current Receipt"]);
                ibal = ib - icr;

                int pib = Convert.ToInt32(dt.Rows[2]["Balance"]);
                int picr = Convert.ToInt32(dt.Rows[2]["Current Receipt"]);
                pibal = pib - picr;

                DataTable dat = new DataTable();
                dat.Columns.Add("Particular");
                dat.Rows.Add("");
                dat.Rows.Add("");
                dat.Rows.Add("");
                dat.Rows.Add("");
                dat.Rows.Add("");
                dat.Columns.Add("Current Receipt");

                for (int i = (dt.Rows.Count - 1); i >= 0; i--)
                {
                    string tmp;
                    string prc;
                    tmp = dt.Rows[i]["Current Receipt"].ToString();
                    dat.Rows[i]["Current Receipt"] = tmp;
                    prc = dt.Rows[i]["Particular"].ToString();
                    dat.Rows[i]["Particular"] = prc;
                }

                if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes")
                {
                    //--------
                    string VrNo = "", Temp_VrNo = "";
                    string getVno = "select  (select [Next_AccNo]  from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='VoucherNo') as 'Vrno',(select [Next_AccNo]  from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='TempVoucherNo') as 'TempVrNo'";
                    SqlCommand Vcm = new SqlCommand(getVno, connection);
                    Vcm.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                    DataSet V_dst = new DataSet();
                    SqlDataAdapter dat_V = new SqlDataAdapter();
                    dat_V.SelectCommand = Vcm;
                    dat_V.Fill(V_dst);
                    DataTable VrNoTbl = V_dst.Tables[0];
                    if (VrNoTbl.Rows.Count > 0)
                    {
                        VrNo = VrNoTbl.Rows[0]["Vrno"].ToString();
                        Temp_VrNo = VrNoTbl.Rows[0]["TempVrNo"].ToString();
                    }
                    //-----------------
                    string GLCODE = "";
                    for (int n = 0; gltable.Rows.Count > n; n++)
                    {
                        float cash = float.Parse(gltable.Rows[n]["Cash"].ToString());
                        if (cash > 0)
                            GLCODE = gltable.Rows[n]["Glcode"].ToString();
                    }
                    //------------------------
                    trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");
                    trans = trans + " ; " + "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acnoTr, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcodeTr,@GlcodeTr,@vrno,@particular,@trfunction,@efdate,@transubtypeTr,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)";

                    SqlCommand com_T = new SqlCommand(trans, connection);

                    string acnoTr = "", GlcodeTr = "", schcodeTr = "", agent_id = request.Agent_Id;
                    string TranNo = "", TranNo_T = "";
                    if (agent_id != "" && agent_id != "NULL")
                    {
                        string usr = "select y.Acc_Agent,gl.Gl_Code,gl.Sch_Code from Gen_UserRegistration_M_Tbl x inner join Hr_Employee_M_Tbl y on x.Employee=y.Emp_Id inner join GeneralAccount_Master_M_Tbl gl on gl.GlobalAccNo=y.Acc_Agent where UserId=@usr";
                        SqlCommand cm = new SqlCommand(usr, connection);
                        cm.Parameters.AddWithValue("@usr", agent_id);
                        DataSet T_dst = new DataSet();
                        SqlDataAdapter dat_T = new SqlDataAdapter();
                        dat_T.SelectCommand = cm;
                        dat_T.Fill(T_dst);
                        DataTable agentname = T_dst.Tables[0];
                        if (agentname.Rows.Count > 0)
                        {
                            acnoTr = agentname.Rows[0]["Acc_Agent"].ToString();
                            GlcodeTr = agentname.Rows[0]["Gl_Code"].ToString();
                            schcodeTr = agentname.Rows[0]["Sch_Code"].ToString();
                        }
                    }

                    TranNo = "LONM" + "-" + ComManagerClass.getRandomNo() + "-" + dtbl.Rows[0]["Br_Code"].ToString() + "-" + dtbl.Rows[0]["Sch_Code"].ToString();
                    //TranNo_T = "LONM" + "-" + ComManagerClass.getRandomNo() + "-" + dtbl.Rows[0]["Br_Code"].ToString() + "-" + schcodeTr;

                    com_T.Parameters.AddWithValue("@Is_AgentTrans", "Y");
                    com_T.Parameters.AddWithValue("@Transfer", deposit_amount);
                    com_T.Parameters.AddWithValue("@tranid", TranNo);
                    com_T.Parameters.AddWithValue("@tranid_T", "");
                    com_T.Parameters.AddWithValue("@acno", acno);
                    com_T.Parameters.AddWithValue("@trandate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@agentid", agent_id);
                    com_T.Parameters.AddWithValue("@amount", deposit_amount);
                    com_T.Parameters.AddWithValue("@entrydate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@balance", pbal);
                    com_T.Parameters.AddWithValue("@brcode", dtbl.Rows[0]["Br_Code"].ToString());
                    com_T.Parameters.AddWithValue("@trantype", "T");
                    com_T.Parameters.AddWithValue("@schcode", dtbl.Rows[0]["Sch_Code"].ToString());
                    com_T.Parameters.AddWithValue("@Glcode", GLCODE); //?
                    com_T.Parameters.AddWithValue("@vrno", VrNo); //?
                    com_T.Parameters.AddWithValue("@particular", "");
                    com_T.Parameters.AddWithValue("@trfunction", "Loan");
                    com_T.Parameters.AddWithValue("@efdate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@transubtype", "Cr"); // Cr Dr
                    com_T.Parameters.AddWithValue("@tvrno", Temp_VrNo); //?
                    com_T.Parameters.AddWithValue("@obrcode", dtbl.Rows[0]["Br_Code"].ToString());
                    com_T.Parameters.AddWithValue("@mid", agent_id);
                    com_T.Parameters.AddWithValue("@isib", "N");
                    com_T.Parameters.AddWithValue("@mtime", DateTime.Now);
                    com_T.Parameters.AddWithValue("@authr", "Y");
                    com_T.Parameters.AddWithValue("@edit", "Y");

                    com_T.Parameters.AddWithValue("@acnoTr", acnoTr);
                    com_T.Parameters.AddWithValue("@schcodeTr", schcodeTr);
                    com_T.Parameters.AddWithValue("@GlcodeTr", GlcodeTr);
                    com_T.Parameters.AddWithValue("@transubtypeTr", "Dr");

                    int i = com_T.ExecuteNonQuery();
                    connection.Close();
                    if (i > 0)
                    {
                        string update_vr = "UPDATE Gen_NextNo_M_Tbl SET Next_AccNo=(@Voucherno+1) where NextType_Code='VoucherNo' and Br_Code=@Brcode";
                        update_vr = update_vr + " ; " + " UPDATE Gen_NextNo_M_Tbl SET Next_AccNo = (@Tempvrno + 1) where NextType_Code = 'TempVoucherNo' and Br_Code = @Brcode";
                        SqlCommand com_update_vr = new SqlCommand(update_vr, connection);
                        com_update_vr.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                        com_update_vr.Parameters.AddWithValue("@Voucherno", VrNo);
                        com_update_vr.Parameters.AddWithValue("@Tempvrno", Temp_VrNo);
                        com_update_vr.ExecuteNonQuery();
                    }
                    Date = DateTime.Now.ToString("dd-MM-yyyy");
                    Time = DateTime.Now.ToString("hh:mm:ss");
                    ac = "xxxx" + acno;
                    AccNo = "xxxx" + ac.Substring((ac.Length - 4), 4);

                }
                else {
                    try
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd = new SqlCommand("Gen_Tran_Manager_Sp", connection);
                        cmd.Parameters.AddWithValue("@Accno", acno);
                        cmd.Parameters.AddWithValue("@Cash", deposit_amount);
                        // cmd.Parameters.AddWithValue("@Tran_no", dtbl.Rows[0]["Tran_No"].ToString());
                        cmd.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                        cmd.Parameters.AddWithValue("@Schcode", dtbl.Rows[0]["Sch_Code"].ToString());
                        cmd.Parameters.AddWithValue("@Balance", pbal);
                        cmd.Parameters.AddWithValue("@Trdate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Transacteddate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Effectivedate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@TranType", "C");
                        cmd.Parameters.AddWithValue("@SubTranType", "Cr");
                        cmd.Parameters.AddWithValue("@IntUpto", DateTime.Now);
                        cmd.Parameters.AddWithValue("@TranFunction", "Loan");
                        cmd.Parameters.AddWithValue("@IsAgentTrans", "Y");
                        cmd.Parameters.AddWithValue("@Agentcode", request.Agent_Id); // dtbl.Rows[0]["Ln_Agent_Code"].ToString()
                        cmd.Parameters.AddWithValue("@Editable", "Y");
                        cmd.Parameters.AddWithValue("@Authorised", "Y");
                        cmd.Parameters.AddWithValue("@MakerId", dtbl.Rows[0]["MakerID"].ToString());
                        cmd.Parameters.AddWithValue("@Makingtime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@CheckerId", dtbl.Rows[0]["CheckerID"].ToString());
                        cmd.Parameters.AddWithValue("@Checkingtime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Amount", deposit_amount);
                        cmd.Parameters.AddWithValue("@GlTable", gltable);
                        cmd.Parameters.AddWithValue("@flag", "INSERT");
                        cmd.Parameters.AddWithValue("@IntBal", ibal);
                        cmd.Parameters.AddWithValue("@PenalIntBal", pibal);

                        Date = DateTime.Now.ToString("dd-MM-yyyy");
                        Time = DateTime.Now.ToString("hh:mm:ss");
                        ac = "xxxx" + acno;
                        AccNo = "xxxx" + ac.Substring((ac.Length - 4), 4);

                        SqlParameter returnParameter = cmd.Parameters.Add("@ReturnID", SqlDbType.NVarChar, 50);
                        returnParameter.Direction = ParameterDirection.Output;
                        SqlParameter returnParameter1 = cmd.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 100);
                        returnParameter1.Direction = ParameterDirection.Output;
                        SqlParameter returnParameter2 = cmd.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 2);
                        returnParameter2.Direction = ParameterDirection.Output;
                        cmd.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        cmd.ExecuteNonQuery();

                        ReturnMessage = returnParameter1.Value == null ? "" : (string)returnParameter1.Value;
                        ReturnID = returnParameter.Value == null ? "" : (string)returnParameter.Value;
                        ReturnStatus = returnParameter2.Value == null ? "" : (string)returnParameter2.Value;
                        connection.Close();

                    }

                    catch (Exception ex)
                    {

                        throw ex;
                    }
                }

                //if (dtbl.Rows[0]["Ln_Status"].ToString() == "C")
                //{
                //    return Json(new { receipt = new { Closed = new { status = "N", msg = "Loan Already Closed" } } });
                //}
                //else
                //{
                //    return Json(new { receipt = new { data = new { status = "Y", msg = "Success", AccNo,  Date, Time, dat  } } });
                //}
            }
            return Json(new { receipt = new { error = new { status = "N", msg = "Account number cannot be empty!" } } });
        }

        public class RDCLReceiptCashRequest
        {
            public string account_no { get; set; }
            public string deposit_amount { get; set; }
            public string Agent_Id { get; set; }

        }

        //...........................................................LoanClosing.......................................................................................................
        // POST api/Account/LoanClosing
        [Route("LoanClosing")]
        public object LoanClosing(LoanClosingRequest request)
        {
            DateTime closedate = request.ClosingDate;
            DateTime effectdate = request.EffectiveDate;
            string scheme = request.SchemeCode;
            string acno = request.AccNo;
            string ReturnMessage;
            string ReturnID;
            string rtnmsg;
            string rtnsts;
            string ReturnStatus;
            string Date;
            string Time;
            if (acno != "" && scheme != "")
            {
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                string sql = " select * from Loan_Master_M_Tbl l inner join Gen_SchemeMaster_P_Tbl g on l.Sch_Code=g.Sch_Code where g.Sch_Type='LON' and l.Ln_GlobalAccNo=@acno and g.Sch_Code=@scheme";
                SqlCommand cmm = new SqlCommand(sql, connection);
                cmm.Parameters.AddWithValue("@acno", acno);
                cmm.Parameters.AddWithValue("@scheme", scheme);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmm;
                da.Fill(dSet);
                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { error = new { msg = "Account Number Does Not Exist!" } });
                DataTable dtbl = dSet.Tables[0];

                SqlCommand sq = new SqlCommand();
                sq = new SqlCommand("Gen_AccountClosing_Manager_Sp", connection);
                sq.Parameters.AddWithValue("@Accno", acno);
                sq.Parameters.AddWithValue("@Type", "LON");
                sq.Parameters.AddWithValue("@Closingdate", DateTime.Now);
                sq.Parameters.AddWithValue("@flag", "Is_Closing");
                sq.Parameters.AddWithValue("@Branch", dtbl.Rows[0]["Br_Code"].ToString());
                DataSet ds = new DataSet();
                SqlDataAdapter sd = new SqlDataAdapter();
                sd.SelectCommand = sq;
                sd.SelectCommand.CommandType = CommandType.StoredProcedure;
                sd.Fill(ds);
                DataTable dt = ds.Tables[0];
                DataTable gltable = ds.Tables[2];

                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd = new SqlCommand("Gen_Tran_Manager_Sp", connection);
                    cmd.Parameters.AddWithValue("@Accno", acno);
                    //cmd.Parameters.AddWithValue("@Cash", deposit_amount);
                    //cmd.Parameters.AddWithValue("@Tran_no", dtbl.Rows[0]["Tran_No"].ToString());
                    cmd.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                    cmd.Parameters.AddWithValue("@Schcode", dtbl.Rows[0]["Sch_Code"].ToString());
                    cmd.Parameters.AddWithValue("@Balance", 0);
                    cmd.Parameters.AddWithValue("@Trdate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Transacteddate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Effectivedate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@TranType", "C");
                    cmd.Parameters.AddWithValue("@SubTranType", "Cr");
                    cmd.Parameters.AddWithValue("@IntUpto", DateTime.Now);
                    cmd.Parameters.AddWithValue("@TranFunction", "Loan");
                    cmd.Parameters.AddWithValue("@IsAgentTrans", "Y");
                    cmd.Parameters.AddWithValue("@Agentcode", dtbl.Rows[0]["Ln_Agent_Code"].ToString());
                    cmd.Parameters.AddWithValue("@Editable", "Y");
                    cmd.Parameters.AddWithValue("@Authorised", "Y");
                    cmd.Parameters.AddWithValue("@MakerId", dtbl.Rows[0]["MakerID"].ToString());
                    cmd.Parameters.AddWithValue("@Makingtime", DateTime.Now);
                    cmd.Parameters.AddWithValue("@CheckerId", dtbl.Rows[0]["CheckerID"].ToString());
                    cmd.Parameters.AddWithValue("@Checkingtime", DateTime.Now);
                    //cmd.Parameters.AddWithValue("@Amount", deposit_amount);
                    cmd.Parameters.AddWithValue("@GlTable", gltable);
                    cmd.Parameters.AddWithValue("@flag", "INSERT");
                    cmd.Parameters.AddWithValue("@IntBal", 0);
                    cmd.Parameters.AddWithValue("@PenalIntBal", 0);


                    SqlParameter returnParameter = cmd.Parameters.Add("@ReturnID", SqlDbType.NVarChar, 50);
                    returnParameter.Direction = ParameterDirection.Output;
                    SqlParameter returnParameter1 = cmd.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 100);
                    returnParameter1.Direction = ParameterDirection.Output;
                    SqlParameter returnParameter2 = cmd.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 2);
                    returnParameter2.Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();
                    cmd.ExecuteNonQuery();

                    ReturnMessage = returnParameter1.Value == null ? "" : (string)returnParameter1.Value;
                    ReturnID = returnParameter.Value == null ? "" : (string)returnParameter.Value;
                    ReturnStatus = returnParameter2.Value == null ? "" : (string)returnParameter2.Value;
                    connection.Close();

                }

                catch (Exception ex)
                {

                    throw ex;
                }

                SqlCommand sqc = new SqlCommand();
                sqc = new SqlCommand("Gen_AccountClosing_UpdateStatus_Sp", connection);
                sqc.Parameters.AddWithValue("@Accno", acno);
                sqc.Parameters.AddWithValue("@Type", "Loan");
                sqc.Parameters.AddWithValue("@Closingdate", DateTime.Now);

                SqlParameter returnParameter3 = sqc.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 100);
                returnParameter3.Direction = ParameterDirection.Output;
                SqlParameter returnParameter4 = sqc.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 2);
                returnParameter4.Direction = ParameterDirection.Output;
                sqc.CommandType = CommandType.StoredProcedure;
                connection.Open();
                sqc.ExecuteNonQuery();

                rtnmsg = returnParameter3.Value == null ? "" : (string)returnParameter3.Value;
                rtnsts = returnParameter4.Value == null ? "" : (string)returnParameter4.Value;
                connection.Close();

                string ac = "xxxx" + acno;
                string AccNo = "xxxx" + ac.Substring(8, 4);
                string TranNo = ReturnID;
                string sqq = "select Vr_No from Gen_Tran_T_Tbl where Tran_No=@tr";
                SqlCommand qc = new SqlCommand(sqq, connection);
                qc.Parameters.AddWithValue("@tr", TranNo);
                DataSet dts = new DataSet();
                SqlDataAdapter sqd = new SqlDataAdapter();
                sqd.SelectCommand = qc;
                sqd.Fill(dts);
                DataTable Voucher = dts.Tables[0];
                string VoucherNo = Voucher.Rows[0]["Vr_No"].ToString();

                Date = DateTime.Now.ToString("dd-MM-yyyy");
                Time = DateTime.Now.ToString("hh:mm:ss");

                if (dtbl.Rows[0]["Ln_Status"].ToString() == "C")
                {
                    return Json(new { closed = new { msg = "Loan Already Closed ! " } });
                }
                else
                {

                    return Json(new { data = new { msg = "Loan has been successfully closed!", AccNo, TranNo, VoucherNo, Date, Time } });
                }
            }
            return Json(new { error = new { msg = "Account number and Scheme cannot be empty!" } });
        }

        public class LoanClosingRequest
        {
            public DateTime ClosingDate { get; set; }
            public DateTime EffectiveDate { get; set; }
            public string SchemeCode { get; set; }
            public string AccNo { get; set; }
        }

        //...........................................................OTPGenerate.......................................................................................................

        // POST api/Account/OTPGenerate
        [Route("OTPGenerate")]
        [HttpPost]
        public object OTPGenerateAction(OTPGenerateRequest request)
        {
            string particular = request.particular;
            string account_no = request.account_no;
            string otpval = "";
            string name = "";
            string number = "";
            string amount = request.amount;
            string agent_id = request.agent_id;
            processManager pm = new processManager();
            SqlDataAdapter da = new SqlDataAdapter();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            if (amount == "0")
                return Json(new { otp = new { error = "Amount debited successfully!" } });
            if (!string.IsNullOrEmpty(amount))
            {
                //string sqlbal = "Select isnull(SUM((ISNULL(Transfer, 0) + ISNULL(Cash, 0) * (case when Sub_TranType = @type then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl where Agent_Code= @agent_id and Authorised='Y'";
                string sqlbal = " select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                //and Tr_Date >= @datefrom and Tr_Date <= @dateto ";
                //string sqlbal = pm.getprocessqrystring("bcreportbal");
                SqlCommand combal = new SqlCommand(sqlbal, connection);
                combal.Parameters.AddWithValue("@acno", account_no);
                combal.Parameters.AddWithValue("@agent_id", agent_id);
                combal.Parameters.AddWithValue("@type", "Cr");
                combal.Parameters.AddWithValue("@datefrom", DateTime.Now.ToString("yyyy-MM-dd"));
                combal.Parameters.AddWithValue("@dateto", DateTime.Now.ToString("yyyy-MM-dd"));
                DataSet balset = new DataSet();
                da.SelectCommand = combal;
                da.Fill(balset);
                DataTable balTable = balset.Tables[0];
                string balance = balTable.Rows[0]["Balance"].ToString();
                if (int.Parse(balance) < int.Parse(amount))
                    return Json(new { otp = new { error = "You don't have enough money !" } });
            }
            Random rnd = new Random();
            int num = rnd.Next(111111, 999999);
            DateTime startTime = DateTime.Now;
            DateTime endTime = DateTime.Now.AddMinutes(10);
            DataSet dSet = new DataSet();
            DataSet dset = new DataSet();
            DataSet Dset = new DataSet();
            DataSet Dset1 = new DataSet();
            string sql1 = "select ac.*,cm.Cust_Name,ca.Add_Mobile from Gen_GlobalAccNo_M_Tbl ac inner join Cust_Master_M_Tbl cm on ac.Cust_Id=cm.Cust_Id inner join Cust_Address_M_Tbl ca on ac.Cust_Id=ca.Cust_Id WHERE ac.Authorised='Y' and ac.Global_Acc_No=@account_no";
            SqlCommand comm1 = new SqlCommand(sql1, connection);
            comm1.Parameters.AddWithValue("@account_no", account_no);
            da.SelectCommand = comm1;
            da.Fill(dset);
            DataTable dTable = dset.Tables[0];
            connection.Open();
            string sql = /*pm.getprocessqrystring("OTPGenerate"); */"INSERT INTO OTP_Tbl([GlobalAccNo],[OTP],[Making_Time],[Expiry_Time],[Mobile_No],[Particular],[Status]) VALUES (@account_no,@num,@startTime,@endTime,@mobile,@particular,@status)";
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@account_no", account_no);
            comm.Parameters.AddWithValue("@num", num);
            comm.Parameters.AddWithValue("@startTime", startTime);
            comm.Parameters.AddWithValue("@endTime", endTime);
            comm.Parameters.AddWithValue("@particular", particular);
            comm.Parameters.AddWithValue("@mobile", dTable.Rows[0]["Add_Mobile"].ToString());
            comm.Parameters.AddWithValue("@status", 1);
            int i = comm.ExecuteNonQuery();
            connection.Close();
            name = dTable.Rows[0]["Cust_Name"].ToString();
            number = dTable.Rows[0]["Add_Mobile"].ToString();
            string sql2 = /*pm.getprocessqrystring("OTPdata");*/"select top 1 * from OTP_Tbl where GlobalAccNo=@acno order by ID desc";
            SqlCommand comm2 = new SqlCommand(sql2, connection);
            comm2.Parameters.AddWithValue("@acno", account_no);
            da.SelectCommand = comm2;
            da.Fill(dSet);
            DataTable dTable3 = dSet.Tables[0];
            if (i < 0)
                return Json(new { otp = new { error = "Sorry, try again!" } });
            string sql3 = /*pm.getprocessqrystring("OTPdata");*/"select * from OTP_Tbl where Id=@otpid";
            SqlCommand comm3 = new SqlCommand(sql3, connection);
            comm3.Parameters.AddWithValue("@otpid", dTable3.Rows[0]["Id"].ToString());
            da.SelectCommand = comm3;
            da.Fill(Dset1);
            DataTable dTable2 = Dset1.Tables[0];
            otpval = dTable2.Rows[0]["OTP"].ToString();
            SMS c = new SMS();
            if (number.Length == 10)
                c.sendSMS("OTP", otpval, name, number);
            else
                return Json(new { otp = new { error = "Not a valid phone number exist for OTP checking!" } });
            return Json(new { otp = new { data = 1, otp_id = dTable3.Rows[0]["Id"].ToString() } });
        }
        public class OTPGenerateRequest
        {
            public string account_no { get; set; }
            public string particular { get; set; }
            public string amount { get; set; }
            public string agent_id { get; set; }
        }
        //............................................................RechargeMobile.........................................................................................................

        // POST api/Account/RechargeMobile
        [Route("RechargeMobile")]
        [HttpPost]
        public object RechargeMobileAction(RechargeMobileRequest request)
        {
            string account_no = request.account_no;
            string agent_id = request.agent_id;
            string amount = request.amount;
            string circle = request.circle;
            string customer_id = request.customer_id;
            string mobile = request.mobile;
            string Operator = request.Operator;
            string recharge_type = request.recharge_type;
            string Sch_Code = request.Sch_Code;
            int bal = 0;
            string time;
            string[] data = new string[100];
            ConnectionClass cc = new ConnectionClass();
            login_manager c = new login_manager();
            Recharge rc = new Recharge();
            SqlConnection connection = cc.getConnection();
            if (!string.IsNullOrEmpty(account_no))
            {
                string sql = "SELECT * FROM [DigiCob].[dbo].[acc_master] WHERE  ACID=@account_no";
                SqlCommand comm = new SqlCommand(sql, connection);
                SqlDataAdapter da = new SqlDataAdapter();
                DataSet dset = new DataSet();
                comm.Parameters.AddWithValue("@account_no", account_no);
                da.SelectCommand = comm;
                da.Fill(dset);
                DataTable dTable = dset.Tables[0];
                if (dTable.Rows.Count == 0)
                    return Json(new { status = 0, msg = "Sorry, not a valid account number!" });
                string sql1 = "select top 1 * from Gen_Tran_T_Tbl where Acc_No= @acno order by Sl_No desc";
                SqlCommand comm1 = new SqlCommand(sql1, connection);
                comm1.Parameters.AddWithValue("@acno", account_no);
                SqlDataAdapter da1 = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da1.SelectCommand = comm1;
                da1.Fill(ds);
                DataTable dt = ds.Tables[0];
                if (dt.Rows.Count > 0)
                    bal = int.Parse(dt.Rows[0]["Balance"].ToString());
                if (bal < int.Parse(amount))
                    return Json(new { status = 0, msg = "Sorry, not enough money in account!" });
                int x = rc.CheckWalletBalance(int.Parse(amount));
                if (x == 1)
                    return Json(new { status = 0, msg = "Sorry, not enough money in wallet!" });
                var requestt = (HttpWebRequest)WebRequest.Create("http://2.ponnusonline.com/webApi/rechargeRequest.php?uid=616e76696e&pin=8ca06014476a17d500265f1bcef22e39&number=" + mobile + "&operator=8&circle=11&amount=" + amount + "&usertx=6940&format=RESPONSE_FORMAT&version=4");
                var response = (HttpWebResponse)requestt.GetResponse();
                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                Thread.Sleep(5000);
                data = responseString.Split(',');
                if (data[2] != "SUCCESS")
                    return Json(new { status = 0, msg = "Sorry, recharging failed!" });
                time = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ComManagerClass.getRandomNo();
                //time = time.Substring(0, 10);
                Double newbalance = Double.Parse(dt.Rows[0]["Balance"].ToString()) - Double.Parse(amount);
                bool ownaccounttransfer = c.Transacton(time, account_no, amount, "Dr", "T", "BY RECHARGE", newbalance, agent_id, dt.Rows[0]["Vr_No"].ToString(), Sch_Code);
                if (ownaccounttransfer)
                    return Json(new { status = 1, msg = "Recharged successfully!" });
                return Json(new { status = 0, msg = "Sorry, recharging failed!" });
            }
            return Json(new { status = 0, msg = "Please fill valid account number!" });
        }
        public class RechargeMobileRequest
        {
            public string account_no { get; set; }
            public string agent_id { get; set; }
            public string amount { get; set; }
            public string circle { get; set; }
            public string customer_id { get; set; }
            public string mobile { get; set; }
            public string Operator { get; set; }
            public string recharge_type { get; set; }
            public string Sch_Code { get; set; }
        }
        //...........................................................RechargeReverse.......................................................................................................

        // GET api/Account/RechargeReverse
        [Route("RechargeReverse")]
        [HttpGet]
        public object RechargeReverseAction(RechargeReverseRequest request)
        {
            string txnid = request.txnid;
            string status = request.status;
            return Json("");
        }
        public class RechargeReverseRequest
        {
            public string txnid { get; set; }
            public string status { get; set; }
        }
        //...........................................................UpdateCustomerKYC.......................................................................................................

        // POST api/Account/UpdateCustomerKYC
        [Route("UpdateCustomerKYC")]
        [HttpPost]
        public object UpdateCustomerKYCAction(UpdateCustomerKYCRequest request)
        {
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            string CUST_ID = request.CUST_ID;
            string IS_ID_PROOF_SUBMITTED = request.IS_ID_PROOF_SUBMITTED;
            string IDENTITY_PROOF_DATA = request.IDENTITY_PROOF_DATA;
            string IS_ADDR_PROOF_SUBMITTED = request.IS_ADDR_PROOF_SUBMITTED;
            string ADDRESS_PROOF_DATA = request.ADDRESS_PROOF_DATA;
            string PHOTOGRAPH_SUBMITTED = request.PHOTOGRAPH_SUBMITTED;
            string PHOTOGRAPH_DATA = request.PHOTOGRAPH_DATA;
            string SIGNATURE_SUBMITTED = request.SIGNATURE_SUBMITTED;
            string SIGNATURE_DATA = request.SIGNATURE_DATA;
            string BIOMETRIC_SUBMITTED = request.BIOMETRIC_SUBMITTED;
            string BIOMETRIC_DATA = request.BIOMETRIC_DATA;
            //System.Diagnostics.Debug.WriteLine("--------------" + CUST_ID + IS_ID_PROOF_SUBMITTED);
            //string IDENTITY_PROOF_FORMAT = "";
            //string ADDRESS_PROOF_FORMAT = "";
            //string DOB_PROOF_FORMAT = "";
            //string PHOTOGRAPH_FORMAT = "";
            //string SIGNATURE_FORMAT = "";
            //string BIOMETRIC_FORMAT = "";
            //string REF_NO = "";
            //string master_dir = "";
            if (IS_ID_PROOF_SUBMITTED != null)
            {
            }
            if (IS_ADDR_PROOF_SUBMITTED != null)
            {
            }
            if (PHOTOGRAPH_SUBMITTED != null)
            {
            }
            if (SIGNATURE_SUBMITTED != null)
            {
            }
            if (BIOMETRIC_SUBMITTED != null)
            {
            }
            string sql = "SELECT * FROM customer_master where CUST_ID=@CUST_ID";
            SqlCommand cmd = new SqlCommand(sql, connection);
            connection.Open();
            cmd.Parameters.AddWithValue("@CUST_ID", CUST_ID);
            DataSet dset = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            da.Fill(dset);
            DataTable dt = dset.Tables[0];
            if (dt.Rows.Count > 0)
            {
                string sql3 = "UPDATE documents SET REF_NO=@REF_NO,PROOF_OF_IDENTITY_DATA=@PROOF_OF_IDENTITY_DATA ,PROOF_OF_ADDRESS_DATA=@PROOF_OF_ADDRESS_DATA,  SIGNATURE_DATA=@SIGNATURE_DATA,PHOTOGRAPH_DATA=@PHOTOGRAPH_DATA,FINGER_PRINT_DATA=@FINGER_PRINT_DATA,IS_ACTIVE= @IS_ACTIVE,ID_FORMAT= @ID_FORMAT,ADDR_FORMAT= @ADDR_FORMAT,DOB_FORMAT=@DOB_FORMAT ,SIGN_FORMAT=@SIGN_FORMAT ,PHOTO_FORMAT=@PHOTO_FORMAT ,FINGER_PRINT_FORMAT=@FINGER_PRINT_FORMAT WHERE REF_NO=@REF_NO";
                SqlCommand comm1 = new SqlCommand(sql3, connection);
                comm1.Parameters.AddWithValue("@REF_NO", dt.Rows[0]["REFNO"].ToString());
                comm1.Parameters.AddWithValue("@PROOF_OF_IDENTITY_DATA", IDENTITY_PROOF_DATA);
                comm1.Parameters.AddWithValue("@PROOF_OF_ADDRESS_DATA", ADDRESS_PROOF_DATA);
                comm1.Parameters.AddWithValue("@SIGNATURE_DATA", SIGNATURE_DATA);
                comm1.Parameters.AddWithValue("@PHOTOGRAPH_DATA", PHOTOGRAPH_DATA);
                comm1.Parameters.AddWithValue("@FINGER_PRINT_DATA", BIOMETRIC_DATA);
                comm1.Parameters.AddWithValue("@IS_ACTIVE", 0);
                comm1.Parameters.AddWithValue("@ID_FORMAT", "");
                comm1.Parameters.AddWithValue("@ADDR_FORMAT", "");
                comm1.Parameters.AddWithValue("@DOB_FORMAT", "");
                comm1.Parameters.AddWithValue("@SIGN_FORMAT", "");
                comm1.Parameters.AddWithValue("@PHOTO_FORMAT", "");
                comm1.Parameters.AddWithValue("@FINGER_PRINT_FORMAT", "");
                int i = comm1.ExecuteNonQuery();
                connection.Close();
                if (i < 0)
                    return Json(new { account = new { msg = "KYC updated successfully!" } });
                else
                {
                    string sqld = "INSERT INTO documents(REF_NO,PROOF_OF_IDENTITY_DATA,PROOF_OF_ADDRESS_DATA,SIGNATURE_DATA,PHOTOGRAPH_DATA,FINGER_PRINT_DATA,IS_ACTIVE,ID_FORMAT,ADDR_FORMAT,DOB_FORMAT,SIGN_FORMAT,PHOTO_FORMAT,FINGER_PRINT_FORMAT) VALUES(@REF_NO,@PROOF_OF_IDENTITY_DATA,@PROOF_OF_ADDRESS_DATA,@SIGNATURE_DATA,@PHOTOGRAPH_DATA,@FINGER_PRINT_DATA,@IS_ACTIVE,@ID_FORMAT,@ADDR_FORMAT,@DOB_FORMAT,@SIGN_FORMAT,@PHOTO_FORMAT,@FINGER_PRINT_FORMAT)";
                    SqlCommand com = new SqlCommand(sqld, connection);
                    connection.Open();
                    com.Parameters.AddWithValue("@REF_NO", dt.Rows[0]["REFNO"].ToString());
                    com.Parameters.AddWithValue("@PROOF_OF_IDENTITY_DATA", IDENTITY_PROOF_DATA);
                    com.Parameters.AddWithValue("@PROOF_OF_ADDRESS_DATA", ADDRESS_PROOF_DATA);
                    com.Parameters.AddWithValue("@SIGNATURE_DATA", SIGNATURE_DATA);
                    com.Parameters.AddWithValue("@PHOTOGRAPH_DATA", PHOTOGRAPH_DATA);
                    com.Parameters.AddWithValue("@FINGER_PRINT_DATA", BIOMETRIC_DATA);
                    com.Parameters.AddWithValue("@IS_ACTIVE", 0);
                    com.Parameters.AddWithValue("@ID_FORMAT", "");
                    com.Parameters.AddWithValue("@ADDR_FORMAT", "");
                    com.Parameters.AddWithValue("@DOB_FORMAT", "");
                    com.Parameters.AddWithValue("@SIGN_FORMAT", "");
                    com.Parameters.AddWithValue("@PHOTO_FORMAT", "");
                    com.Parameters.AddWithValue("@FINGER_PRINT_FORMAT", "");
                    com.ExecuteNonQuery();
                    connection.Close();
                    return Json(new { account = new { msg = "KYC updated successfully!" } });
                }

            }
            return Json(new { account = new { error = "Please check the given customer id!" } });
        }
        public class UpdateCustomerKYCRequest
        {
            public string CUST_ID { get; set; }
            public string IS_ID_PROOF_SUBMITTED { get; set; }
            public string IDENTITY_PROOF_DATA { get; set; }
            public string IS_ADDR_PROOF_SUBMITTED { get; set; }
            public string ADDRESS_PROOF_DATA { get; set; }
            public string PHOTOGRAPH_SUBMITTED { get; set; }
            public string PHOTOGRAPH_DATA { get; set; }
            public string SIGNATURE_SUBMITTED { get; set; }
            public string SIGNATURE_DATA { get; set; }
            public string BIOMETRIC_SUBMITTED { get; set; }
            public string BIOMETRIC_DATA { get; set; }
        }
        //.............................................................BalanceEnquiry.......................................................................................................

        //POST api/Account/balanceEnqury
        [Route("balanceEnqury")]
        [HttpPost]
        public object BalanceEnquiryAction(BalanceEnquiryRequest request)
        {
            ConnectionClass cc = new ConnectionClass();
            processManager pm = new processManager();
            SqlConnection connection = cc.getConnection();
            try
            {
                string acno = request.account_no;
                string bal = "0";
                string sql = /*pm.getprocessqrystring("BalanceEnquiry");*/ "select ga.Global_Acc_No,cm.Cust_Name,ca.Add_Mobile from Gen_GlobalAccNo_M_Tbl ga inner join Cust_Master_M_Tbl cm on ga.Cust_Id=cm.Cust_Id inner join Cust_Address_M_Tbl ca on ga.Cust_Id=ca.Cust_Id inner join Gen_SchemeMaster_P_Tbl b on ga.Sch_Code= b.Sch_Code  WHERE ga.Authorised='Y' and ga.Status is null and ga.Global_Acc_No=@acno and b.Sch_Category in(" + ConfigurationManager.AppSettings["DepositType"] + ")";
                SqlCommand comm = new SqlCommand(sql, connection);
                DataSet dSet = new DataSet();
                comm.Parameters.AddWithValue("@acno", acno);
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                DataTable dTable = dSet.Tables[0];
                if (dTable.Rows.Count > 0)
                {
                    //string sqlbal = "SELECT top 1 * FROM Gen_Tran_T_Tbl where Authorised='Y' and Acc_No=@acno ORDER BY Sl_No DESC";
                    string sqlbal = "select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                    SqlCommand comm1 = new SqlCommand(sqlbal, connection);
                    comm1.Parameters.AddWithValue("@acno", acno);
                    SqlDataAdapter da1 = new SqlDataAdapter();
                    DataSet ds = new DataSet();
                    da1.SelectCommand = comm1;
                    da1.Fill(ds);
                    DataTable dt = ds.Tables[0];
                    if (dt.Rows.Count > 0)
                        bal = dt.Rows[0]["Balance"].ToString();
                    var Accountdict = new Dictionary<string, string>();
                    Accountdict.Add("DATE", DateTime.Now.ToString("dd/MM/yyy HH:mm:ss"));
                    Accountdict.Add("ACC_NO", dTable.Rows[0]["Global_Acc_No"].ToString());
                    Accountdict.Add("NAME", dTable.Rows[0]["Cust_Name"].ToString());
                    Accountdict.Add("MOBILE", dTable.Rows[0]["Add_Mobile"].ToString());
                    //Accountdict.Add("MOBILE", "xxxxxxx" + (dTable.Rows[0]["Add_Mobile"].ToString().Length >= 10 ? dTable.Rows[0]["Add_Mobile"].ToString().Substring(7, 3) : ""));
                    Accountdict.Add("CURRENT_BALANCE", bal);
                    return Json(new { balance = new { data = Accountdict } });
                }
            }
            catch
            {
                string output = JsonConvert.SerializeObject(request);
                string qry = "INSERT INTO [dbo].[ErrorManager_M_Tbl]([Sp_Name],[ErrorMsg],[SystemDate])VALUES ('FromAPP',@ErrorMsg,getdate())";
                SqlCommand cmd23 = new SqlCommand(qry, connection);
                cmd23.Parameters.AddWithValue("@ErrorMsg", output);
                connection.Open();
                int i1 = cmd23.ExecuteNonQuery();
                connection.Close();
            }
            return Json(new { balance = new { error = "Check given account number!" } });
        }
        public class BalanceEnquiryRequest
        {
            public string account_no { get; set; }
        }
        //.............................................................CashDeposit.......................................................................................................

        //POST api/Account/CashDeposit
        [Route("cashDeposit")]
        [HttpPost]
        public object CashDepositAction(CashDepositRequest request)
        {
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            try
            {
                string account_no = request.account_no;
                string deposit_amount = request.deposit_amount;
                string agent_id = request.agent_id;
                string particular = request.particular;
                string bank_account_no = request.bank_account_no;
                string TranType = request.TranType;
                string UPIId = request.UPIId;
                object data = "0";
                if (account_no != "")
                {
                    if (particular == null)
                        particular = "BY CASH DEPOSIT";
                    login_manager c = new login_manager();
                    data = c.makedepositaction(account_no, deposit_amount, null, null, null, agent_id, particular, bank_account_no, TranType, UPIId);
                    //if (data != null)
                    //{
                    //    if (data.ToString() == "1")
                    //        return Json(new { receipt = new { status = 0, error = "Invalid Account!" } });

                    //    if (data.ToString() == "2")
                    //        return Json(new { receipt = new { status = 0, error = "Invalid Account Number!" } });

                    //    return Json(new { receipt = new { data = data } });
                    //}
                    //return Json(new { receipt = data });
                    if (data != null)
                    {
                        if (data.ToString() == "1")
                            return Json(new { status = 0, error = "Invalid Account!", receipt = new { } });

                        if (data.ToString() == "2")
                            return Json(new { status = 0, error = "Invalid Account Number!", receipt = new { } });

                        // Convert data to a JObject and move status out
                        var jsonObj = JObject.FromObject(data);
                        var status = jsonObj["status"]?.ToString() ?? "1"; // Default to 1 if missing
                        jsonObj.Remove("status");

                        return Json(new
                        {
                            status = int.Parse(status),
                            receipt = jsonObj
                        });
                    }

                    return Json(new { status = 0, error = "No Data Found!", receipt = new { } });


                }
            }
            catch (Exception ex)
            {
                string output = JsonConvert.SerializeObject(request);
                string qry = "INSERT INTO [dbo].[ErrorManager_M_Tbl]([Sp_Name],[ErrorMsg],[SystemDate])VALUES ('FromAPP',@ErrorMsg,getdate())";
                SqlCommand cmd23 = new SqlCommand(qry, connection);
                cmd23.Parameters.AddWithValue("@ErrorMsg", output);
                connection.Open();
                int i1 = cmd23.ExecuteNonQuery();
                connection.Close();
            }
            return Json(new { receipt = new { status = 0, error = "Please fill account number!" } });
        }
        public class CashDepositRequest
        {
            public string account_no { get; set; }
            public string deposit_amount { get; set; }
            public string agent_id { get; set; }
            public string particular { get; set; }
            public string bank_account_no { get; set; }
            public string TranType { get; set; }
            public string UPIId { get; set; }
        }
        //***********************************Cash Deposit for Adsspay*****************************************

        //POST api/Account/CashDeposit
        [Route("cashDepositAdss")]
        [HttpPost]
        public object CashDepositAdssAction(CashDepositAdssRequest request)
        {
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            try
            {
                string account_no = request.account_no;
                string deposit_amount = request.deposit_amount;
                string agent_id = request.agent_id;
                string particular = request.particular;
                object data = "0";
                if (account_no != "")
                {
                    if (particular == null)
                        particular = "BY CASH DEPOSIT";
                    login_manager c = new login_manager();
                    data = c.makedepositactionadss(account_no, deposit_amount, null, null, null, agent_id, particular);
                    if (data != null)
                    {
                        if (data.ToString() == "1")
                            return Json(new { receipt = new { status = 0, error = "Invalid Account!" } });

                        if (data.ToString() == "2")
                            return Json(new { receipt = new { status = 0, error = "Invalid Account Number!" } });

                        return Json(new { receipt = new { data = data } });
                    }
                    return Json(new { receipt = data });
                }
            }
            catch (Exception ex)
            {
                string output = JsonConvert.SerializeObject(request);
                string qry = "INSERT INTO [dbo].[ErrorManager_M_Tbl]([Sp_Name],[ErrorMsg],[SystemDate])VALUES ('FromAPP',@ErrorMsg,getdate())";
                SqlCommand cmd23 = new SqlCommand(qry, connection);
                cmd23.Parameters.AddWithValue("@ErrorMsg", output);
                connection.Open();
                int i1 = cmd23.ExecuteNonQuery();
                connection.Close();
            }
            return Json(new { receipt = new { status = 0, error = "Please fill account number!" } });
        }
        public class CashDepositAdssRequest
        {
            public string account_no { get; set; }
            public string deposit_amount { get; set; }
            public string agent_id { get; set; }
            public string particular { get; set; }

        }
        //***************************************END**********************************************************
        //............................................................cashTransfer..................................................................................................

        // POST api/Account/cashTransfer
        [Route("cashTransfer")]
        [HttpPost]
        public object cashTransferAction(cashTransferRequest request)
        {
            bool skipOTP;
            string account_no = request.account_no;
            string beni_account_no = request.beni_account_no;
            string process_amount = request.process_amount;
            string auth_mode = request.auth_mode;
            string otp_val = request.otp_val;
            string otp_id = request.otp_id;
            int otp_skip = request.otp_skip;
            string agent_id = request.agent_id;
            string transferType = request.transferType;
            string TranSubType = "";
            string bal = "";
            string bal1 = "";
            string k;
            string Sch_Code = request.Sch_Code;
            login_manager c = new login_manager();
            ConnectionClass cc = new ConnectionClass();
            if (otp_skip > 0)
                skipOTP = true;
            else
                skipOTP = c.OTPCheck(otp_val, otp_id, account_no);
            if (skipOTP)
            {
                if (account_no != null)
                {
                    if (account_no != beni_account_no)
                    {
                        SqlConnection connection = cc.getConnection();
                        SqlDataAdapter da = new SqlDataAdapter();
                        string sqlbl1 = " select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                        //string sqlbal = pm.getprocessqrystring("cashdeposit_bal");
                        SqlCommand cmbl = new SqlCommand(sqlbl1, connection);
                        cmbl.Parameters.AddWithValue("@acno", account_no);
                        DataSet blst = new DataSet();
                        da.SelectCommand = cmbl;
                        da.Fill(blst);
                        DataTable blTbl = blst.Tables[0];
                        bal = blTbl.Rows[0]["Balance"].ToString();
                        string sqlgetbal = "SELECT top 1 * FROM Gen_Tran_T_Tbl where Authorised='Y' and Acc_No=@acno ORDER BY Sl_No DESC ";
                        //string sqlgetbal = pm.getprocessqrystring("transfer_getbalance");
                        SqlCommand comm = new SqlCommand(sqlgetbal, connection);
                        DataSet dSet = new DataSet();
                        comm.Parameters.AddWithValue("@acno", account_no);
                        //SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = comm;
                        da.Fill(dSet);
                        DataTable dt = dSet.Tables[0];
                        //bal = dt.Rows[0]["Balance"].ToString();
                        if (int.Parse(bal) >= int.Parse(process_amount))
                        {
                            string sql1 = "select ac.*,cm.Cust_Name,ca.Add_Mobile from Gen_GlobalAccNo_M_Tbl ac inner join Cust_Master_M_Tbl cm on ac.Cust_Id=cm.Cust_Id inner join Cust_Address_M_Tbl ca on ac.Cust_Id=ca.Cust_Id where ac.Authorised='Y' and ac.Status is null and ac.Global_Acc_No = @acid";
                            SqlCommand comm1 = new SqlCommand(sql1, connection);
                            comm1.Parameters.AddWithValue("@acid", account_no);
                            DataSet dset1 = new DataSet();
                            DataSet set = new DataSet();
                            da.SelectCommand = comm1;
                            da.Fill(dset1);
                            DataTable dTable1 = dset1.Tables[0];
                            if (dset1.Tables[0].Rows.Count > 0)
                            {
                                string custid = dTable1.Rows[0]["CUST_ID"].ToString();
                                string sql2 = "SELECT * FROM Cust_Master_M_Tbl WHERE Cust_Id = @custid";
                                SqlCommand comm2 = new SqlCommand(sql2, connection);
                                comm2.Parameters.AddWithValue("@custid", custid);
                                DataSet dset2 = new DataSet();
                                da.SelectCommand = comm2;
                                da.Fill(dset2);
                                DataTable dTable2 = dset2.Tables[0];
                                string time = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ComManagerClass.getRandomNo();
                                //time = time.Substring(0, 10);
                                if (dSet.Tables[0].Rows.Count > 0)
                                {
                                    ////string sqlbal = "SELECT top 1 * FROM Gen_Tran_T_Tbl where Authorised='Y' and Acc_No=@acno ORDER BY Sl_No DESC";
                                    //string sqlbal = "select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                                    ////string sqlbal = pm.getprocessqrystring("cashdeposit_bal");
                                    //SqlCommand combal = new SqlCommand(sqlbal, connection);
                                    //combal.Parameters.AddWithValue("@acno", account_no);
                                    //DataSet balset = new DataSet();
                                    //da.SelectCommand = combal;
                                    //da.Fill(balset);
                                    //DataTable balTable = balset.Tables[0];
                                    bal = blTbl.Rows[0]["Balance"].ToString();
                                    k = dt.Rows[0]["Vr_No"].ToString();
                                }
                                else
                                {
                                    bal = "0";
                                    k = "1000";
                                }
                                time = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ComManagerClass.getRandomNo();
                                //time = time.Substring(0, 10);
                                Double newbalance = Double.Parse(bal) - Double.Parse(process_amount);
                                bool ownaccounttransfer = c.Transacton(time, account_no, process_amount, "Dr", "T", "BY TRANSFER", newbalance, agent_id, dt.Rows[0]["Vr_No"].ToString(), Sch_Code);

                                string sql5 = "select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                                SqlCommand combal = new SqlCommand(sql5, connection);
                                combal.Parameters.AddWithValue("@acno", beni_account_no);
                                DataSet balset = new DataSet();
                                da.SelectCommand = combal;
                                da.Fill(balset);
                                DataTable balTable = balset.Tables[0];

                                string sql4 = "SELECT top 1 * FROM Gen_Tran_T_Tbl where Authorised='Y' and Acc_No=@acno ORDER BY Sl_No DESC ";
                                //string sql4 = pm.getprocessqrystring("transfer_getbalance");
                                SqlCommand comm4 = new SqlCommand(sql4, connection);
                                DataSet dSet4 = new DataSet();
                                comm4.Parameters.AddWithValue("@acno", beni_account_no);
                                SqlDataAdapter da1 = new SqlDataAdapter();
                                da1.SelectCommand = comm4;
                                da1.Fill(dSet4);
                                DataTable dt1 = dSet4.Tables[0];
                                if (dt1.Rows.Count > 0)
                                    bal1 = balTable.Rows[0]["Balance"].ToString();
                                else
                                    bal1 = "0";
                                Double newbalance1 = Double.Parse(bal1) + Double.Parse(process_amount);
                                bool ownaccounttransfera = c.Transacton(time, beni_account_no, process_amount, "Cr", "T", "BY TRANSFER", newbalance1, agent_id, dt1.Rows[0]["Vr_No"].ToString(), Sch_Code);
                                if (ownaccounttransfer & ownaccounttransfera)
                                {
                                    var dic = new Dictionary<string, object>();
                                    dic.Add("TRAN_ID", time);
                                    dic.Add("ACC_NO", "xxxxxxx" + account_no.ToString().Substring(3, 4));
                                    dic.Add("BEN_ACC_NO", "xxxxxxx" + beni_account_no.Substring(3, 4));
                                    dic.Add("NAME", dTable1.Rows[0]["Cust_Name"].ToString());
                                    dic.Add("MOBILE", "xxxxxx" + dTable1.Rows[0]["Add_Mobile"].ToString().Substring(7, 3));
                                    dic.Add("OLD_BALANCE", bal);
                                    dic.Add("WITHDRAWAL_AMOUNT", process_amount);
                                    dic.Add("CURRENT_BALANCE", newbalance);
                                    dic.Add("TRANSFER_DATE", DateTime.Now);
                                    var receipt = new { receipt = new { data = dic } };
                                    return Json(receipt);
                                }
                                return Json(new { receipt = new { error = "Sorry, Transaction unsuccessfull!" } });
                            }
                            return Json(new { receipt = new { error = "Invalid account number!" } });
                        }
                        return Json(new { receipt = new { error = "Sorry, Insufficient balance!" } });
                    }
                    return Json(new { receipt = new { error = "Debit and Credit Accounts are Same!" } });
                }
                return Json(new { receipt = new { error = "Account number cannot be empty!" } });
            }
            return Json(new { receipt = new { error = "Invalid OTP!" } });
        }
        public acc_transactions Transaction(string TRAN_ID, string account_no, double amount, string TranType, string TranSubType, string particular, double NEW_BALANCE, string agent_id)
        {
            acc_transactions transactions = new acc_transactions();
            DateTime TXN_DATE = DateTime.Now;
            transactions.TRAN_DATE = TXN_DATE;
            transactions.ACID = account_no;
            transactions.TRAN_AMT = amount.ToString();
            transactions.TRAN_TYPE = TranType;
            transactions.TRAN_SUB_TYPE = TranSubType;
            transactions.TRAN_PARTICULAR = particular;
            transactions.BALANCE = NEW_BALANCE;
            transactions.ENTRY_USER_ID = agent_id;
            transactions.ENTRY_DATE = DateTime.Now;
            return transactions;
        }
        public class cashTransferRequest
        {
            public string account_no { get; set; }
            public string beni_account_no { get; set; }
            public string process_amount { get; set; }
            public string auth_mode { get; set; }
            public string otp_val { get; set; }
            public string otp_id { get; set; }
            public int otp_skip { get; set; }
            public string agent_id { get; set; }
            public string transferType { get; set; }
            public string Sch_Code { get; set; }
        }
        //...........................................................CashWithdrawal........................................................................................................

        //POST api/Account/CashWithdrawal

        [Route("CashWithdrawal")]
        [HttpPost]
        public object CashWithdrawalAction(CashWithdrawalRequest request)
        {
            string account_no = request.account_no;
            string withdrawal_amount = request.withdrawal_amount;
            string auth_mode = request.auth_mode;
            string otp_val = request.otp_val;
            string otp_id = request.otp_id;
            string agent_id = request.agent_id;
            string balance = "0";
            string time = "0";
            bool ownaccounttransfer = false;
            double newbalance;
            string TranSubType = "";
            string Sch_Code = "";
            if (account_no == "")
                return Json(new { receipt = new { error = "Please provide an account number!" } });
            login_manager q = new login_manager();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlConnection connect = cc.getConnection();
            string sql1 = "select ac.*,cm.Cust_Name,ca.Add_Mobile from Gen_GlobalAccNo_M_Tbl ac inner join Cust_Master_M_Tbl cm on ac.Cust_Id=cm.Cust_Id inner join Cust_Address_M_Tbl ca on ac.Cust_Id=ca.Cust_Id where ac.Authorised='Y' and ac.Status is null and ac.Global_Acc_No =@acid";
            /*SELECT * FROM acc_master WHERE ACID=@acid*/
            SqlCommand com1 = new SqlCommand(sql1, connect);
            com1.Parameters.AddWithValue("@acid", account_no);
            DataSet dset1 = new DataSet();
            SqlDataAdapter da1 = new SqlDataAdapter();
            da1.SelectCommand = com1;
            da1.Fill(dset1);
            DataTable dTable2 = dset1.Tables[0];
            if (dTable2.Rows.Count > 0)
            {
                Sch_Code = dTable2.Rows[0]["Sch_Code"].ToString();
                DataSet dSet = new DataSet();
                //string sqlbal = "SELECT top 1 * FROM Gen_Tran_T_Tbl where Authorised='Y' and Acc_No=@acno ORDER BY Sl_No DESC";
                string sqlbal = " select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                SqlCommand combal = new SqlCommand(sqlbal, connection);
                combal.Parameters.AddWithValue("@acno", account_no);
                DataSet balset = new DataSet();
                da.SelectCommand = combal;
                da.Fill(balset);
                DataTable balTable = balset.Tables[0];
                if (balTable.Rows.Count > 0)
                    balance = balTable.Rows[0]["Balance"].ToString();
                var Accountdict = new Dictionary<string, string>();
                float x = float.Parse(balance);
                float y = float.Parse(withdrawal_amount);
                login_manager c = new login_manager();
                if (x >= y)
                {
                    if (c.OTPCheck(otp_val, otp_id, account_no))
                    {
                        ConnectionClass cs = new ConnectionClass();
                        string sqt = /*pm.getprocessqrystring("transaction_details");*/ "SELECT * FROM Gen_Tran_T_Tbl WHERE Authorised='Y' and Acc_No = @account_no";
                        SqlCommand com = new SqlCommand(sqt, connect);
                        DataSet DSet = new DataSet();
                        com.Parameters.AddWithValue("@account_no", account_no);
                        SqlDataAdapter dd = new SqlDataAdapter();
                        dd.SelectCommand = com;
                        dd.Fill(DSet);
                        DataTable dTable1 = DSet.Tables[0];
                        time = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ComManagerClass.getRandomNo();
                        //time = time.Substring(0, 10);
                        newbalance = Double.Parse(balance) - Double.Parse(withdrawal_amount);
                        ownaccounttransfer = q.Transacton(time, account_no, withdrawal_amount, "Dr", "C", "BY WITHDRAWAL", newbalance, agent_id, dTable1.Rows[0]["Vr_No"].ToString(), Sch_Code);
                        if (ownaccounttransfer)
                        {
                            string b = "xxxxxx" + account_no;
                            var dic = new Dictionary<string, object>();
                            dic.Add("ACC_NO", "xxxxxxxx" + b.Substring(8, 4));
                            dic.Add("TRAN_ID", time);
                            dic.Add("NAME", dTable2.Rows[0]["Cust_Name"].ToString());
                            //dic.Add("MOBILE", "xxxxxx" + dTable2.Rows[0]["Add_PhoneNumber"].ToString().Substring(7, 3));
                            dic.Add("MOBILE", "xxxxxx" + (dTable2.Rows[0]["Add_Mobile"].ToString().Length >= 10 ? dTable2.Rows[0]["Add_Mobile"].ToString().Substring(7, 3) : ""));
                            dic.Add("OLD_BALANCE", balance);
                            dic.Add("WITHDRAWAL_AMOUNT", withdrawal_amount);
                            dic.Add("CURRENT_BALANCE", newbalance);
                            dic.Add("WITHDRAWAL_DATE", DateTime.Now);
                            dic.Add("status", "1");
                            SMS sms = new SMS();
                            //sms.sendSMS("WDL", dic["WITHDRAWAL_AMOUNT"] + " to A/C No: " + dic["ACC_NO"] + " on " + DateTime.Now.ToString() + ", your current account balance is Rs." + dic["CURRENT_BALANCE"], dTable2.Rows[0]["Cust_Name"].ToString(), dTable2.Rows[0]["Add_Mobile"].ToString());
                            return Json(new { receipt = new { data = dic } });
                        }
                        return Json(new { receipt = new { error = "Transaction unsuccessfull!" } });
                    }
                    return Json(new { receipt = new { error = "Used OTP or Invalid OTP!" } });
                }
                return Json(new { receipt = new { error = "Insufficient balance in account" } });
            }
            return Json(new { receipt = new { error = "Not a valid account number!" } });
        }
        public class CashWithdrawalRequest
        {

            public string account_no { get; set; }
            public string withdrawal_amount { get; set; }
            public string auth_mode { get; set; }
            public string otp_val { get; set; }
            public string otp_id { get; set; }
            public string agent_id { get; set; }

        }

        //.............................................................CashDep.........................................................................................................

        //............................................................CashDep..........................................................................................................

        // POST api/Account/cashTransfer
        [Route("cashDep")]
        [HttpPost]
        public object cashDepAction(cashDepRequest request)
        {
            bool skipOTP;
            string account_no;
            string beni_account_no = request.account_no;
            string process_amount = request.deposit_amount;
            //string auth_mode = request.auth_mode;
            //string otp_val = request.otp_val;
            //string otp_id = request.otp_id;
            //int otp_skip = request.otp_skip;
            string agent_id = request.agent_id;
            //string transferType = request.transferType;
            string TranSubType = "";
            string bal = "";
            string bal1 = "";
            string k;
            string Sch_Code;
            string benSch_Code;
            login_manager c = new login_manager();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlDataAdapter da = new SqlDataAdapter();

            string sqlacno = "select * FROM Gen_GlobalAccNo_M_Tbl where Remarks=@rem  and Authorised='Y'";
            SqlCommand cmbac = new SqlCommand(sqlacno, connection);
            cmbac.Parameters.AddWithValue("@rem", "AGENT");
            DataSet bac = new DataSet();
            da.SelectCommand = cmbac;
            da.Fill(bac);
            DataTable benacno = bac.Tables[0];
            account_no = benacno.Rows[0]["Global_Acc_No"].ToString();
            Sch_Code = benacno.Rows[0]["Sch_Code"].ToString();
            if (account_no != null)
            {

                if (account_no != beni_account_no)
                {

                    string sqlbl1 = " select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                    //string sqlbal = pm.getprocessqrystring("cashdeposit_bal");
                    SqlCommand cmbl = new SqlCommand(sqlbl1, connection);
                    cmbl.Parameters.AddWithValue("@acno", account_no);
                    DataSet blst = new DataSet();
                    da.SelectCommand = cmbl;
                    da.Fill(blst);
                    DataTable blTbl = blst.Tables[0];
                    bal = blTbl.Rows[0]["Balance"].ToString();
                    string sqlgetbal = "SELECT top 1 * FROM Gen_Tran_T_Tbl where Authorised='Y' and Acc_No=@acno ORDER BY Sl_No DESC ";
                    //string sqlgetbal = pm.getprocessqrystring("transfer_getbalance");
                    SqlCommand comm = new SqlCommand(sqlgetbal, connection);
                    DataSet dSet = new DataSet();
                    comm.Parameters.AddWithValue("@acno", account_no);
                    //SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = comm;
                    da.Fill(dSet);
                    DataTable dt = dSet.Tables[0];

                    //bal = dt.Rows[0]["Balance"].ToString();
                    if (int.Parse(bal) >= int.Parse(process_amount))
                    {
                        string sql1 = "select ac.*,cm.Cust_Name,ca.Add_Mobile from Gen_GlobalAccNo_M_Tbl ac inner join Cust_Master_M_Tbl cm on ac.Cust_Id=cm.Cust_Id inner join Cust_Address_M_Tbl ca on ac.Cust_Id=ca.Cust_Id where ac.Authorised='Y' and ac.Status is null and ac.Global_Acc_No = @acid";
                        SqlCommand comm1 = new SqlCommand(sql1, connection);
                        comm1.Parameters.AddWithValue("@acid", account_no);
                        DataSet dset1 = new DataSet();
                        DataSet set = new DataSet();
                        da.SelectCommand = comm1;
                        da.Fill(dset1);
                        DataTable dTable1 = dset1.Tables[0];
                        if (dset1.Tables[0].Rows.Count > 0)
                        {
                            string custid = dTable1.Rows[0]["CUST_ID"].ToString();
                            string sql2 = "SELECT * FROM Cust_Master_M_Tbl WHERE Cust_Id = @custid";
                            SqlCommand comm2 = new SqlCommand(sql2, connection);
                            comm2.Parameters.AddWithValue("@custid", custid);
                            DataSet dset2 = new DataSet();
                            da.SelectCommand = comm2;
                            da.Fill(dset2);
                            DataTable dTable2 = dset2.Tables[0];
                            string time = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ComManagerClass.getRandomNo();
                            //time = time.Substring(0, 10);
                            if (dSet.Tables[0].Rows.Count > 0)
                            {
                                benSch_Code = dt.Rows[0]["Sch_Code"].ToString();
                                bal = blTbl.Rows[0]["Balance"].ToString();
                                k = dt.Rows[0]["Vr_No"].ToString();
                            }
                            else
                            {
                                bal = "0";
                                k = "1000";
                                benSch_Code = "00";
                            }
                            time = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ComManagerClass.getRandomNo();
                            //time = time.Substring(0, 10);
                            Double newbalance = Double.Parse(bal) - Double.Parse(process_amount);
                            bool ownaccounttransfer = c.Transacton1(time, account_no, process_amount, "Dr", "T", "Agent Transaction", newbalance, agent_id, dt.Rows[0]["Vr_No"].ToString(), Sch_Code);

                            string sql5 = "select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                            SqlCommand combal = new SqlCommand(sql5, connection);
                            combal.Parameters.AddWithValue("@acno", beni_account_no);
                            DataSet balset = new DataSet();
                            da.SelectCommand = combal;
                            da.Fill(balset);
                            DataTable balTable = balset.Tables[0];

                            string sql4 = "SELECT top 1 * FROM Gen_Tran_T_Tbl where Authorised='Y' and Acc_No=@acno ORDER BY Sl_No DESC ";
                            //string sql4 = pm.getprocessqrystring("transfer_getbalance");
                            SqlCommand comm4 = new SqlCommand(sql4, connection);
                            DataSet dSet4 = new DataSet();
                            comm4.Parameters.AddWithValue("@acno", beni_account_no);
                            SqlDataAdapter da1 = new SqlDataAdapter();
                            da1.SelectCommand = comm4;
                            da1.Fill(dSet4);
                            DataTable dt1 = dSet4.Tables[0];
                            if (dt1.Rows.Count > 0)
                                bal1 = balTable.Rows[0]["Balance"].ToString();
                            else
                                bal1 = "0";
                            Double newbalance1 = Double.Parse(bal1) + Double.Parse(process_amount);
                            bool ownaccounttransfera = c.Transacton1(time, beni_account_no, process_amount, "Cr", "T", "Agent Transaction", newbalance1, agent_id, dt1.Rows[0]["Vr_No"].ToString(), benSch_Code);
                            if (ownaccounttransfer & ownaccounttransfera)
                            {
                                //var dic = new Dictionary<string, object>();
                                //dic.Add("TRAN_ID", time);
                                //dic.Add("ACC_NO", "xxxxxxx" + account_no.ToString().Substring(3, 4));
                                //dic.Add("BEN_ACC_NO", "xxxxxxx" + beni_account_no.Substring(3, 4));
                                //dic.Add("NAME", dTable1.Rows[0]["Cust_Name"].ToString());
                                //dic.Add("MOBILE", "xxxxxx" + dTable1.Rows[0]["Add_Mobile"].ToString().Substring(7, 3));
                                //dic.Add("OLD_BALANCE", bal);
                                //dic.Add("WITHDRAWAL_AMOUNT", process_amount);
                                //dic.Add("CURRENT_BALANCE", newbalance);
                                //dic.Add("TRANSFER_DATE", DateTime.Now);
                                //var receipt = new { receipt = new { data = dic } };
                                //return Json(receipt);

                                string b = "xxxxxx" + account_no;
                                var dic = new Dictionary<string, object>();
                                dic.Add("ACC_NO", "xxxxxxxx" + b.Substring(8, 4));
                                dic.Add("TRAN_ID", time);
                                dic.Add("NAME", dTable1.Rows[0]["Cust_Name"].ToString() + " " + dTable1.Rows[0]["Cust_GuardianName"].ToString());
                                //dic.Add("MOBILE", "xxxxxx" + dTable1.Rows[0]["Add_PhoneNumber"].ToString().Substring(7, 3));
                                dic.Add("MOBILE", "xxxxxx" + (dTable1.Rows[0]["Add_Mobile"].ToString().Length >= 10 ? dTable1.Rows[0]["Add_Mobile"].ToString().Substring(7, 3) : ""));
                                dic.Add("OLD_BALANCE", bal);
                                dic.Add("DEPOSIT_AMOUNT", process_amount);
                                dic.Add("CURRENT_BALANCE", newbalance);
                                dic.Add("DEPOSIT_DATE", DateTime.Now.ToString());
                                dic.Add("status", "1");
                                SMS sms = new SMS();
                                //sms.sendSMS("CDT", dic["DEPOSIT_AMOUNT"] + " to A/C No:" + dic["ACC_NO"] + " on " + DateTime.Now.ToString() + ", your current account balance is Rs." + dic["CURRENT_BALANCE"], dTable2.Rows[0]["Cust_Name"].ToString(), dTable2.Rows[0]["Add_Mobile"].ToString());
                                return dic;
                            }
                            return Json(new { receipt = new { error = "Sorry, Transaction unsuccessfull!" } });
                        }
                        return Json(new { receipt = new { error = "Invalid account number!" } });
                    }
                    return Json(new { receipt = new { error = "Sorry, Insufficient balance!" } });
                }
                return Json(new { receipt = new { error = "Debit and Credit Accounts are Same!" } });
            }
            return Json(new { receipt = new { error = "Account number cannot be empty!" } });
        }
        public acc_transactions Transaction1(string TRAN_ID, string account_no, double amount, string TranType, string TranSubType, string particular, double NEW_BALANCE, string agent_id)
        {
            acc_transactions transactions = new acc_transactions();
            DateTime TXN_DATE = DateTime.Now;
            transactions.TRAN_DATE = TXN_DATE;
            transactions.ACID = account_no;
            transactions.TRAN_AMT = amount.ToString();
            transactions.TRAN_TYPE = TranType;
            transactions.TRAN_SUB_TYPE = TranSubType;
            transactions.TRAN_PARTICULAR = particular;
            transactions.BALANCE = NEW_BALANCE;
            transactions.ENTRY_USER_ID = agent_id;
            transactions.ENTRY_DATE = DateTime.Now;
            return transactions;
        }
        public class cashDepRequest
        {
            public string account_no { get; set; }
            public string deposit_amount { get; set; }
            public string agent_id { get; set; }
            public string particular { get; set; }
        }

        //.............................................................CashWd..........................................................................................................

        [Route("cashWd")]
        [HttpPost]
        public object cashWdAction(cashWdRequest request)
        {
            bool skipOTP;
            string account_no = request.account_no;
            string beni_account_no;
            string process_amount = request.withdrawal_amount;
            string auth_mode = request.auth_mode;
            string otp_val = request.otp_val;
            string otp_id = request.otp_id;
            //int otp_skip = request.otp_skip;
            string agent_id = request.agent_id;
            //string transferType = request.transferType;
            string TranSubType = "";
            string bal = "";
            string bal1 = "";
            string k;
            string vrno;
            string Sch_Code;
            string benSch_Code;
            login_manager c = new login_manager();
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlDataAdapter da = new SqlDataAdapter();
            //if (otp_skip > 0)
            //    skipOTP = true;
            //else
            //    skipOTP = c.OTPCheck(otp_val, otp_id, account_no);
            string sqlacno = "select * FROM Gen_GlobalAccNo_M_Tbl where Remarks=@rem  and Authorised='Y'";
            SqlCommand cmbac = new SqlCommand(sqlacno, connection);
            cmbac.Parameters.AddWithValue("@rem", "AGENT");
            DataSet bac = new DataSet();
            da.SelectCommand = cmbac;
            da.Fill(bac);
            DataTable benacno = bac.Tables[0];
            beni_account_no = benacno.Rows[0]["Global_Acc_No"].ToString();
            benSch_Code = benacno.Rows[0]["Sch_Code"].ToString();
            if (c.OTPCheck(otp_val, otp_id, account_no))
            {
                if (account_no != null)
                {
                    if (account_no != beni_account_no)
                    {

                        string sqlbl1 = " select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                        //string sqlbal = pm.getprocessqrystring("cashdeposit_bal");
                        SqlCommand cmbl = new SqlCommand(sqlbl1, connection);
                        cmbl.Parameters.AddWithValue("@acno", account_no);
                        DataSet blst = new DataSet();
                        da.SelectCommand = cmbl;
                        da.Fill(blst);
                        DataTable blTbl = blst.Tables[0];
                        bal = blTbl.Rows[0]["Balance"].ToString();
                        string sqlgetbal = "SELECT top 1 * FROM Gen_Tran_T_Tbl where Authorised='Y' and Acc_No=@acno ORDER BY Sl_No DESC ";
                        //string sqlgetbal = pm.getprocessqrystring("transfer_getbalance");
                        SqlCommand comm = new SqlCommand(sqlgetbal, connection);
                        DataSet dSet = new DataSet();
                        comm.Parameters.AddWithValue("@acno", account_no);
                        //SqlDataAdapter da = new SqlDataAdapter();
                        da.SelectCommand = comm;
                        da.Fill(dSet);
                        DataTable dt = dSet.Tables[0];
                        //bal = dt.Rows[0]["Balance"].ToString();
                        if (int.Parse(bal) >= int.Parse(process_amount))
                        {
                            string sql1 = "select ac.*,cm.Cust_Name,ca.Add_Mobile from Gen_GlobalAccNo_M_Tbl ac inner join Cust_Master_M_Tbl cm on ac.Cust_Id=cm.Cust_Id inner join Cust_Address_M_Tbl ca on ac.Cust_Id=ca.Cust_Id where ac.Authorised='Y' and ac.Status is null and ac.Global_Acc_No = @acid";
                            SqlCommand comm1 = new SqlCommand(sql1, connection);
                            comm1.Parameters.AddWithValue("@acid", account_no);
                            DataSet dset1 = new DataSet();
                            DataSet set = new DataSet();
                            da.SelectCommand = comm1;
                            da.Fill(dset1);
                            DataTable dTable1 = dset1.Tables[0];
                            if (dset1.Tables[0].Rows.Count > 0)
                            {
                                string custid = dTable1.Rows[0]["CUST_ID"].ToString();
                                string sql2 = "SELECT * FROM Cust_Master_M_Tbl WHERE Cust_Id = @custid";
                                SqlCommand comm2 = new SqlCommand(sql2, connection);
                                comm2.Parameters.AddWithValue("@custid", custid);
                                DataSet dset2 = new DataSet();
                                da.SelectCommand = comm2;
                                da.Fill(dset2);
                                DataTable dTable2 = dset2.Tables[0];
                                string time = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ComManagerClass.getRandomNo();
                                //time = time.Substring(0, 10);
                                if (dSet.Tables[0].Rows.Count > 0)
                                {
                                    Sch_Code = dt.Rows[0]["Sch_Code"].ToString();
                                    bal = blTbl.Rows[0]["Balance"].ToString();
                                    k = dt.Rows[0]["Vr_No"].ToString();
                                }
                                else
                                {
                                    Sch_Code = dt.Rows[0]["Sch_Code"].ToString();
                                    bal = "0";
                                    k = "1000";
                                }
                                time = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ComManagerClass.getRandomNo();
                                //time = time.Substring(0, 10);
                                Double newbalance = Double.Parse(bal) - Double.Parse(process_amount);
                                bool ownaccounttransfer = c.Transacton2(time, account_no, process_amount, "Dr", "T", "Agent Transaction", newbalance, agent_id, dt.Rows[0]["Vr_No"].ToString(), Sch_Code);

                                string sql5 = "select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                                SqlCommand combal = new SqlCommand(sql5, connection);
                                combal.Parameters.AddWithValue("@acno", beni_account_no);
                                DataSet balset = new DataSet();
                                da.SelectCommand = combal;
                                da.Fill(balset);
                                DataTable balTable = balset.Tables[0];

                                string sql4 = "SELECT top 1 * FROM Gen_Tran_T_Tbl where Authorised='Y' and Acc_No=@acno ORDER BY Sl_No DESC ";
                                //string sql4 = pm.getprocessqrystring("transfer_getbalance");
                                SqlCommand comm4 = new SqlCommand(sql4, connection);
                                DataSet dSet4 = new DataSet();
                                comm4.Parameters.AddWithValue("@acno", beni_account_no);
                                SqlDataAdapter da1 = new SqlDataAdapter();
                                da1.SelectCommand = comm4;
                                da1.Fill(dSet4);
                                DataTable dt1 = dSet4.Tables[0];
                                if (dt1.Rows.Count > 0)
                                    bal1 = balTable.Rows[0]["Balance"].ToString();
                                else
                                    bal1 = "0";
                                vrno = "1000";

                                string vr = (dt1.Rows.Count > 0) ? dt1.Rows[0]["Vr_No"].ToString() : vrno;
                                Double newbalance1 = Double.Parse(bal1) + Double.Parse(process_amount);
                                bool ownaccounttransfera = c.Transacton2(time, beni_account_no, process_amount, "Cr", "T", "Agent Transaction", newbalance1, agent_id, vr, benSch_Code);

                                if (ownaccounttransfer & ownaccounttransfera)
                                {
                                    //var dic = new Dictionary<string, object>();
                                    //dic.Add("TRAN_ID", time);
                                    //dic.Add("ACC_NO", "xxxxxxx" + account_no.ToString().Substring(3, 4));
                                    //dic.Add("BEN_ACC_NO", "xxxxxxx" + beni_account_no.Substring(3, 4));
                                    //dic.Add("NAME", dTable1.Rows[0]["Cust_Name"].ToString());
                                    //dic.Add("MOBILE", "xxxxxx" + dTable1.Rows[0]["Add_Mobile"].ToString().Substring(7, 3));
                                    //dic.Add("OLD_BALANCE", bal);
                                    //dic.Add("WITHDRAWAL_AMOUNT", process_amount);
                                    //dic.Add("CURRENT_BALANCE", newbalance);
                                    //dic.Add("TRANSFER_DATE", DateTime.Now);
                                    //var receipt = new { receipt = new { data = dic } };
                                    //return Json(receipt);

                                    string b = "xxxxxx" + account_no;
                                    var dic = new Dictionary<string, object>();
                                    dic.Add("ACC_NO", "xxxxxxxx" + b.Substring(8, 4));
                                    dic.Add("TRAN_ID", time);
                                    dic.Add("NAME", dTable2.Rows[0]["Cust_Name"].ToString());
                                    //dic.Add("MOBILE", "xxxxxx" + dTable2.Rows[0]["Add_PhoneNumber"].ToString().Substring(7, 3));
                                    dic.Add("MOBILE", "xxxxxx" + (dTable1.Rows[0]["Add_Mobile"].ToString().Length >= 10 ? dTable1.Rows[0]["Add_Mobile"].ToString().Substring(7, 3) : ""));
                                    dic.Add("OLD_BALANCE", bal);
                                    dic.Add("WITHDRAWAL_AMOUNT", process_amount);
                                    dic.Add("CURRENT_BALANCE", newbalance);
                                    dic.Add("WITHDRAWAL_DATE", DateTime.Now);
                                    dic.Add("status", "1");
                                    SMS sms = new SMS();
                                    //sms.sendSMS("WDL", dic["WITHDRAWAL_AMOUNT"] + " to A/C No: " + dic["ACC_NO"] + " on " + DateTime.Now.ToString() + ", your current account balance is Rs." + dic["CURRENT_BALANCE"], dTable1.Rows[0]["Cust_Name"].ToString(), dTable1.Rows[0]["Add_Mobile"].ToString());
                                    return Json(new { receipt = new { data = dic } });
                                }
                                return Json(new { receipt = new { error = "Sorry, Transaction unsuccessfull!" } });
                            }
                            return Json(new { receipt = new { error = "Invalid account number!" } });
                        }
                        return Json(new { receipt = new { error = "Sorry, Insufficient balance!" } });
                    }
                    return Json(new { receipt = new { error = "Debit and Credit Accounts are Same!" } });
                }
                return Json(new { receipt = new { error = "Account number cannot be empty!" } });
            }
            return Json(new { receipt = new { error = "Invalid OTP!" } });
        }
        public acc_transactions Transaction2(string TRAN_ID, string account_no, double amount, string TranType, string TranSubType, string particular, double NEW_BALANCE, string agent_id)
        {
            acc_transactions transactions = new acc_transactions();
            DateTime TXN_DATE = DateTime.Now;
            transactions.TRAN_DATE = TXN_DATE;
            transactions.ACID = account_no;
            transactions.TRAN_AMT = amount.ToString();
            transactions.TRAN_TYPE = TranType;
            transactions.TRAN_SUB_TYPE = TranSubType;
            transactions.TRAN_PARTICULAR = particular;
            transactions.BALANCE = NEW_BALANCE;
            transactions.ENTRY_USER_ID = agent_id;
            transactions.ENTRY_DATE = DateTime.Now;
            return transactions;
        }
        public class cashWdRequest
        {
            public string account_no { get; set; }
            public string withdrawal_amount { get; set; }
            public string auth_mode { get; set; }
            public string otp_val { get; set; }
            public string otp_id { get; set; }
            public string agent_id { get; set; }
        }

        //.............................................................CreateUser......................................................................................................

        // POST api/Account/CreateUser
        [Route("CreateUser")]
        [HttpPost]
        public object CreateUserAction(CreateUserRequest request)
        {
            string USER_ID = request.USER_ID;
            string USER_CODE = request.USER_CODE;
            string USER_TITLE = request.USER_TITLE;
            string USER_FIRST_NAME = request.USER_FIRST_NAME;
            string USER_MIDDLE_NAME = request.USER_MIDDLE_NAME;
            string USER_LAST_NAME = request.USER_LAST_NAME;
            string USER_INITIALS = request.USER_INITIALS;
            string USER_NAME = request.USER_NAME;
            string EMAIL_ID = request.EMAIL_ID;
            string PASSWORD = request.PASSWORD;
            string MOBILE_NO = request.MOBILE_NO;
            string CONTACT_NO = request.CONTACT_NO;
            string USER_SEX = request.USER_SEX;
            string DOB = request.DOB;
            string DOJ = request.DOJ;
            string USER_CLASS = request.USER_CLASS;
            string USER_GRADE = request.USER_GRADE;
            string USER_DESIGNATION = request.USER_DESIGNATION;
            string USER_DEPARTMENT = request.USER_DEPARTMENT;
            string REGION = request.REGION;
            string BRANCH_CODE = request.BRANCH_CODE;
            string FK_USERGROUP = request.FK_USERGROUP;
            string STATUS = request.STATUS;
            string PASSWORD_EXPIRY_DATE = request.PASSWORD_EXPIRY_DATE;
            string PASSWORD_CHANGE_DATE = request.PASSWORD_CHANGE_DATE;
            string IS_LOCKED = request.IS_LOCKED;
            string DEL_FLAG = request.DEL_FLAG;
            string IMEI_NUMBER = request.IMEI_NUMBER;
            string USER_ROLE = request.USER_ROLE;
            string hash = "";
            using (MD5 md5 = MD5.Create())
                hash = MD5Hash(PASSWORD);
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlDataAdapter da1 = new SqlDataAdapter();
            DataSet dset = new DataSet();
            string sql = "select * from user_master";
            SqlCommand cmd = new SqlCommand(sql, connection);
            da.SelectCommand = cmd;
            da.Fill(dset);
            DataTable dt = dset.Tables[0];
            if (!string.IsNullOrEmpty(EMAIL_ID))
            {
                string chk = "select * from user_master where EMAIL_ID=@EMAIL_ID and STATUS=@S AND DEL_FLAG=@D";
                SqlCommand com = new SqlCommand(chk, connection);
                com.Parameters.AddWithValue("@EMAIL_ID", EMAIL_ID);
                com.Parameters.AddWithValue("@S", 1);
                com.Parameters.AddWithValue("@D", 0);
                DataSet dset1 = new DataSet();
                da1.SelectCommand = com;
                da1.Fill(dset1);
                DataTable dt1 = dset1.Tables[0];
                if (dt1.Rows.Count > 0)
                    return Json(new { user = new { status = 0, error = "Email Id already Exist!" } });
            }
            if (!string.IsNullOrEmpty(MOBILE_NO))
            {
                string chk = "select * from user_master where MOBILE_NO=@MOBILE_NO and STATUS=@S AND DEL_FLAG=@D";
                SqlCommand com = new SqlCommand(chk, connection);
                com.Parameters.AddWithValue("@MOBILE_NO", MOBILE_NO);
                com.Parameters.AddWithValue("@S", 1);
                com.Parameters.AddWithValue("@D", 0);
                DataSet dset1 = new DataSet();
                da1.SelectCommand = com;
                da1.Fill(dset1);
                DataTable dt1 = dset1.Tables[0];
                if (dt1.Rows.Count > 0)
                    return Json(new { user = new { status = 0, error = "Mobile number already Exist!" } });
            }
            if (!string.IsNullOrEmpty(USER_NAME))
            {
                string chk = "select * from user_master where USER_NAME=@USER_NAME and STATUS=@S AND DEL_FLAG=@D";
                SqlCommand com = new SqlCommand(chk, connection);
                com.Parameters.AddWithValue("@USER_NAME", USER_NAME);
                com.Parameters.AddWithValue("@S", 1);
                com.Parameters.AddWithValue("@D", 0);
                DataSet dset1 = new DataSet();
                da1.SelectCommand = com;
                da1.Fill(dset1);
                DataTable dt1 = dset1.Tables[0];
                if (dt1.Rows.Count > 0)
                    return Json(new { user = new { status = 0, error = "Username already Exist!" } });
            }
            string ins = "insert into user_master (USER_ID,USER_CODE,USER_TITLE,USER_FIRST_NAME,USER_MIDDLE_NAME,USER_LAST_NAME,USER_INITIALS,USER_NAME,EMAIL_ID,PASSWORD,CONTACT_NO,USER_SEX,DOB,DOJ,USER_CLASS,USER_GRADE,USER_DESIGNATION,USER_DEPARTMENT,REGION,BRANCH_CODE,FK_USERGROUP,STATUS,PASSWORD_EXPIRY_DATE,PASSWORD_CHANGE_DATE,IS_LOCKED,DEL_FLAG,IMEI_NUMBER,USER_ROLE) values (@USER_ID,@USER_CODE,@USER_TITLE,@USER_FIRST_NAME,@USER_MIDDLE_NAME,@USER_LAST_NAME,@USER_INITIALS,@USER_NAME,@EMAIL_ID,@PASSWORD,@CONTACT_NO,@USER_SEX,@DOB,@DOJ,@USER_CLASS,@USER_GRADE,@USER_DESIGNATION,@USER_DEPARTMENT,@REGION,@BRANCH_CODE,@FK_USERGROUP,@STATUS,@PASSWORD_EXPIRY_DATE,@PASSWORD_CHANGE_DATE,@IS_LOCKED,@DEL_FLAG,@IMEI_NUMBER,@USER_ROLE); SELECT SCOPE_IDENTITY()";
            SqlCommand cmmd = new SqlCommand(ins, connection);
            cmmd.Parameters.AddWithValue("USER_ID", USER_ID);
            cmmd.Parameters.AddWithValue("USER_CODE", USER_CODE);
            cmmd.Parameters.AddWithValue("USER_TITLE", USER_TITLE);
            cmmd.Parameters.AddWithValue("USER_FIRST_NAME", USER_FIRST_NAME);
            cmmd.Parameters.AddWithValue("USER_MIDDLE_NAME", USER_MIDDLE_NAME);
            cmmd.Parameters.AddWithValue("USER_LAST_NAME", USER_LAST_NAME);
            cmmd.Parameters.AddWithValue("USER_INITIALS", USER_INITIALS);
            cmmd.Parameters.AddWithValue("USER_NAME", USER_NAME);
            cmmd.Parameters.AddWithValue("EMAIL_ID", EMAIL_ID);
            cmmd.Parameters.AddWithValue("PASSWORD", hash);
            cmmd.Parameters.AddWithValue("MOBILE_NO", MOBILE_NO);
            cmmd.Parameters.AddWithValue("CONTACT_NO", CONTACT_NO);
            cmmd.Parameters.AddWithValue("USER_SEX", USER_SEX);
            cmmd.Parameters.AddWithValue("DOB", DOB);
            cmmd.Parameters.AddWithValue("DOJ", DOJ);
            cmmd.Parameters.AddWithValue("USER_CLASS", USER_CLASS);
            cmmd.Parameters.AddWithValue("USER_GRADE", USER_GRADE);
            cmmd.Parameters.AddWithValue("USER_DESIGNATION", USER_DESIGNATION);
            cmmd.Parameters.AddWithValue("USER_DEPARTMENT", USER_DEPARTMENT);
            cmmd.Parameters.AddWithValue("REGION", REGION);
            cmmd.Parameters.AddWithValue("BRANCH_CODE", BRANCH_CODE);
            cmmd.Parameters.AddWithValue("FK_USERGROUP", FK_USERGROUP);
            cmmd.Parameters.AddWithValue("STATUS", STATUS);
            cmmd.Parameters.AddWithValue("PASSWORD_EXPIRY_DATE", PASSWORD_EXPIRY_DATE);
            cmmd.Parameters.AddWithValue("PASSWORD_CHANGE_DATE", PASSWORD_CHANGE_DATE);
            cmmd.Parameters.AddWithValue("IS_LOCKED", IS_LOCKED);
            cmmd.Parameters.AddWithValue("DEL_FLAG", DEL_FLAG);
            cmmd.Parameters.AddWithValue("IMEI_NUMBER", IMEI_NUMBER);
            cmmd.Parameters.AddWithValue("USER_ROLE", USER_ROLE);
            connection.Open();
            var i = cmmd.ExecuteScalar();
            if (!string.IsNullOrEmpty(i.ToString()))
                return Json(new { user = new { status = 1, data = new { UserCode = i, UserId = USER_ID } } });
            return Json(new { user = new { status = 0, error = "User creation failed!" } });
        }
        public class CreateUserRequest
        {
            public string USER_ID { get; set; }
            public string USER_CODE { get; set; }
            public string USER_TITLE { get; set; }
            public string USER_FIRST_NAME { get; set; }
            public string USER_MIDDLE_NAME { get; set; }
            public string USER_LAST_NAME { get; set; }
            public string USER_INITIALS { get; set; }
            public string USER_NAME { get; set; }
            public string EMAIL_ID { get; set; }
            public string PASSWORD { get; set; }
            public string MOBILE_NO { get; set; }
            public string CONTACT_NO { get; set; }
            public string USER_SEX { get; set; }
            public string DOB { get; set; }
            public string DOJ { get; set; }
            public string USER_CLASS { get; set; }
            public string USER_GRADE { get; set; }
            public string USER_DESIGNATION { get; set; }
            public string USER_DEPARTMENT { get; set; }
            public string REGION { get; set; }
            public string BRANCH_CODE { get; set; }
            public string FK_USERGROUP { get; set; }
            public string STATUS { get; set; }
            public string PASSWORD_EXPIRY_DATE { get; set; }
            public string PASSWORD_CHANGE_DATE { get; set; }
            public string IS_LOCKED { get; set; }
            public string DEL_FLAG { get; set; }
            public string IMEI_NUMBER { get; set; }
            public string USER_ROLE { get; set; }
        }
        //..........................................................CustConfirmBeneficiary................................................................................................
        // POST api/Account/CustConfirmBeneficiary
        [Route("CustConfirmBeneficiary")]

        //......................................................CustConfirmTransactionRequest................................................................................................
        // POST api/Account/CustConfirmTransactionRequest
        [Route("CustConfirmTransactionRequest")]

        //..............................................................CustConfirmWallet........................................................................................................
        // POST api/Account/CustConfirmWallet
        [Route("CustConfirmWallet")]

        //............................................................CustCreateBeneficiary................................................................................................
        // POST api/Account/CustConfirmBeneficiary
        [Route("CustCreateBeneficiary")]

        //...............................................................CustCreateWallet....................................................................................................
        // POST api/Account/CustCreateWallet
        [Route("CustCreateWallet")]

        //..............................................................CustDeletingaReceiver.......................................................................................
        // POST api/Account/CustDeletingaReceiver
        [Route("CustDeletingaReceiver")]

        //...............................................................CustMoneyTransferList.......................................................................................
        // POST api/Account/CustMoneyTransferList
        [Route("CustMoneyTransferList")]

        //..............................................................CustRequestingTransaction.......................................................................................
        // POST api/Account/CustRequestingTransaction
        [Route("CustRequestingTransaction")]

        //..............................................................CustResndingOTPforTransaction................................................................................
        // POST api/Account/CustResndingOTPforTransaction
        [Route("CustResndingOTPforTransaction")]

        //................................................................CustSenderReceiversList......................................................................................
        // POST api/Account/CustSenderReceiversList
        [Route("CustSenderReceiversList")]

        //............................................................CustSenderRegisteredReceiversList................................................................................................
        // POST api/Account/CustSenderRegisteredReceiversList
        [Route("CustSenderRegisteredReceiversList")]

        //...................................................................CustappUserLogin.........................................................................................................
        // POST api/Account/CustappUserLogin
        [Route("CustappUserLogin")]

        //..................................................................CustgetDetailsofReceiver...................................................................................................
        // POST api/Account/CustgetDetailsofReceiver
        [Route("CustgetDetailsofReceiver")]

        //.....................................................................getAccountHolder....................................................................................................
        // POST api/Account/GetAccountHolder
        [Route("getAccountHolder")]
        [HttpPost]
        public object getAccountHolderAction(getAccountHolderRequest request)
        {
            string acno = request.account_no;
            string balance = "0";
            if (acno != null)
            {

                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                string sql = /*pm.getprocessqrystring("getAccountHolder");*/"select  ga.Global_Acc_No AS 'ACID',c.[Cust_Name] as 'ACCT_NAME',c.Cust_Id,a.[Add_Mobile] as 'PHONE_NUM',CASE WHEN ga.Status='C' THEN 'CLOSED' ELSE 'ACTIVE' END AS 'ACCT_STATUS' from Cust_Master_M_Tbl c inner join Cust_Address_M_Tbl a on c.[Cust_Id]=a.[Cust_Id] INNER JOIN Gen_GlobalAccNo_M_Tbl ga on ga.Cust_Id=c.[Cust_Id] inner join Gen_SchemeMaster_P_Tbl b on ga.Sch_Code= b.Sch_Code where ga.Global_Acc_No= @acno and ga.Authorised='Y' and ga.Status is null and b.Sch_Category in(" + ConfigurationManager.AppSettings["DepositType"] + ")";
                //SELECT [ACID],[ACCT_NAME],[CUST_ID],[PHONE_NUM],[ACCT_STATUS]  FROM [DigiCob].[dbo].[acc_master] WHERE [ACID]=@acno ";
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@acno", acno);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                string sqlbal = "select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No =@acno  and Authorised = 'Y'";
                //string sqlbal = "select convert(nvarchar(50), ROUND(isnull((select sum((ISNULL(Cash, 0) + ISNULL(Transfer, 0)) * (CASE WHEN Sub_TranType = 'Dr'then - 1 else 1 end)) from Gen_Tran_T_Tbl am WHERE Authorised = 'Y' and am.Acc_No =@acno), 0),2)) +( case when isnull((select sum((ISNULL(Cash, 0) + ISNULL(Transfer, 0)) * (CASE WHEN Sub_TranType = 'Dr'then - 1 else 1 end)) from Gen_Tran_T_Tbl am WHERE Authorised = 'Y' and am.Acc_No =@acno),0)> 0 then ' Cr' else ' Dr' end) as 'BALANCE'";
                SqlCommand combal = new SqlCommand(sqlbal, connection);
                combal.Parameters.AddWithValue("@acno", acno);
                DataSet balset = new DataSet();
                da.SelectCommand = combal;
                da.Fill(balset);
                DataTable balTable = balset.Tables[0];
                if (balTable.Rows.Count > 0)
                    balance = balTable.Rows[0]["Balance"].ToString();
                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { account = new { error = "Account number doesn't exist!" } });
                DataTable dTable = dSet.Tables[0];
                var Accountdict = new Dictionary<string, string>();
                string sub = ("xxxxxxx" + (dTable.Rows[0]["PHONE_NUM"].ToString().Length >= 10 ? dTable.Rows[0]["PHONE_NUM"].ToString().Substring(7, 3) : ""));
                //dic.Add("MOBILE", "xxxxxx" + (dTable2.Rows[0]["Add_PhoneNumber"].ToString().Length >= 10 ? dTable2.Rows[0]["Add_PhoneNumber"].ToString().Substring(7, 3) : ""));
                Accountdict.Add("ACNO", dTable.Rows[0]["ACID"].ToString());
                Accountdict.Add("NAME", dTable.Rows[0]["ACCT_NAME"].ToString());
                Accountdict.Add("CUST_ID", dTable.Rows[0]["CUST_ID"].ToString());
                Accountdict.Add("MOBILE", sub);
                Accountdict.Add("CURRENT_BALANCE", balance);
                Accountdict.Add("ACC_STATUS", dTable.Rows[0]["ACCT_STATUS"].ToString());
                var jsonAccountstring = JsonConvert.SerializeObject(Accountdict);
                JObject jsonAccountObject = JObject.Parse(jsonAccountstring);
                var Datadict = new Dictionary<string, JObject>();
                Datadict.Add("data", jsonAccountObject);
                var jsonDatastring = JsonConvert.SerializeObject(Datadict);
                JObject jsonDataObject = JObject.Parse(jsonDatastring);
                var MainAccountdict = new Dictionary<string, JObject>();
                MainAccountdict.Add("account", jsonDataObject);
                var jsonMainObjectstring = JsonConvert.SerializeObject(MainAccountdict);
                JObject jsonMainAccountObject = JObject.Parse(jsonMainObjectstring);
                return jsonMainAccountObject;
            }
            return Json(new { account = new { error = "Account number cannot be empty!" } });
        }
        public class getAccountHolderRequest
        {
            public string account_no { get; set; }
        }
        //.............................................................getAccountListByCustomer...................................................................................................

        // POST api/Account/GetAccountListByCustomer
        [Route("getAccountListByCustomer")]


        //................................................................getAccountStatement..........................................................................................................
        // POST api/Account/GetAccountStatement
        [Route("getAccountStatement")]
        [HttpPost]
        public object getAccountStatementAction(getAccountStatementRequest request)
        {
            string account_no = request.account_no;
            string date_from = request.date_from;
            string date_to = request.date_to;
            int j = 0;
            if (string.IsNullOrEmpty(account_no))
                return Json(new { acc_statement = new { error = "Provide account number!" } });
            ConnectionClass cc = new ConnectionClass();
            SqlConnection con = cc.getConnection();
            SqlDataAdapter da0 = new SqlDataAdapter();
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();
            DataSet ds0 = new DataSet();
            DataTable dt0 = new DataTable();
            string sql0 = "SELECT * FROM customer_master WHERE PRIMARY_ACC_NO=@acc";
            SqlCommand cmd0 = new SqlCommand(sql0, con);
            cmd0.Parameters.AddWithValue("@acc", account_no);
            da0.SelectCommand = cmd0;
            da0.Fill(ds0);
            if (ds0.Tables.Count == 0)
                return Json(new { acc_statement = new { error = "Not a valid account number!" } });
            dt0 = ds0.Tables[0];
            string sql = "SELECT * FROM Gen_Tran_T_Tbl WHERE Transacted_Date >= @date_from and Transacted_Date <= @date_to  and Acc_No=@acno";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@date_to", date_to);
            cmd.Parameters.AddWithValue("@date_from", date_from);
            cmd.Parameters.AddWithValue("@acno", account_no);
            da.SelectCommand = cmd;
            da.Fill(ds);
            if (ds.Tables.Count == 0)
                return Json(new { acc_statement = new { error = "No transactions on this date!" } });
            DataTable dt = ds.Tables[0];
            List<trans> translist = new List<trans>();
            for (j = 0; j < dt.Rows.Count; j++)
            {
                trans obj = new trans();
                obj.TXN_ID = dt.Rows[j]["Tran_No"].ToString();
                obj.TXN_DATE = dt.Rows[j]["Tr_Date"].ToString();
                obj.PARTICULAR = dt.Rows[j]["Narration"].ToString();
                obj.DORC = dt.Rows[j]["Tran_Type"].ToString();
                obj.TRAN_TYPE = dt.Rows[j]["Tran_Type"].ToString();
                if (dt.Rows[j]["Narration"].ToString() == "BY TRANSFER")
                    obj.TXN_AMOUNT = dt.Rows[j]["Transfer"].ToString();
                else
                    obj.TXN_AMOUNT = dt.Rows[j]["Cash"].ToString();
                obj.BALANCE = dt.Rows[j]["Balance"].ToString();
                translist.Add(obj);
            }
            var datasall = new Dictionary<string, string>();
            datasall.Add("ACC_NO", "xxxxxxx" + dt.Rows[0]["Acc_No"].ToString().Substring(4, 3));
            datasall.Add("NAME", dt0.Rows[0]["FIRSTNAME"].ToString());
            datasall.Add("MOBILE", "xxxxxxx" + dt0.Rows[0]["MOBILE_NO"].ToString().Substring(7, 3));
            datasall.Add("TRANSACTONS", translist.ToString());
            datasall.Add("CURRENT_BALANCE", dt.Rows[(ds.Tables.Count) - 1]["Balance"].ToString());
            return Json(new { acc_statement = new { data = datasall } });

        }
        public class getAccountStatementRequest
        {
            public string account_no { get; set; }
            public string date_from { get; set; }
            public string date_to { get; set; }
        }
        public class trans
        {
            public string TXN_ID;
            public string TXN_DATE;
            public string PARTICULAR;
            public string DORC;
            public string TRAN_TYPE;
            public string TXN_AMOUNT;
            public string BALANCE;
        }
        //..............................................................getAccountStatusByRefId........................................................................................................

        // POST api/Account/GetAccountStatusByRefId
        [Route("getAccountStatusByRefId")]
        [HttpPost]
        public object getAccountStatusByRefIdAction(getAccountStatusByRefIdRequest request)
        {
            string rfid = request.custRefId;
            processManager pm = new processManager();
            string sql = "select  ga.Global_Acc_No AS 'ACID',c.[Cust_Name] as 'ACCT_NAME',a.Cust_Id,a.[Add_Mobile] as 'PHONE_NUM',CASE WHEN ga.Status='C' THEN 'CLOSED' ELSE 'ACTIVE' END AS 'ACCT_STATUS' from Cust_Master_M_Tbl c inner join Cust_Address_M_Tbl a on c.[Cust_Id]=a.[Cust_Id] INNER JOIN Gen_GlobalAccNo_M_Tbl ga on ga.Cust_Id=c.[Cust_Id] where ga.Global_Acc_No=@rfid";
            //string sql = pm.getprocessqrystring("getAccountStatusByRefId"); //"SELECT [ACID],[ACCT_NAME],[CUST_ID], [PHONE_NUM] ,[ACCT_STATUS] FROM [DigiCob].[dbo].[acc_master]  where [CUST_REF_ID]=@rfid ";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@rfid", rfid);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            if (dSet.Tables[0].Rows.Count <= 0)
                return Json(new { account = new { error = "Reference ID doesn't exist!" } });
            DataTable dTable = dSet.Tables[0];
            var Accountdict = new Dictionary<string, string>();
            Accountdict.Add("ACC_NO", dTable.Rows[0]["ACID"].ToString());
            Accountdict.Add("NAME", dTable.Rows[0]["ACCT_NAME"].ToString());
            Accountdict.Add("CUST_ID", dTable.Rows[0]["CUST_ID"].ToString());
            Accountdict.Add("MOBILE", "xxxxxxxx" + dTable.Rows[0]["PHONE_NUM"].ToString().Substring(7, 3));
            Accountdict.Add("ACC_STATUS", dTable.Rows[0]["ACCT_STATUS"].ToString());
            return Json(new { account = new { data = Accountdict } });
        }
        public class getAccountStatusByRefIdRequest
        {
            public string custRefId { get; set; }
        }
        //...........................................................getAreaList.................................................................................................................

        // POST api/Account/GetAreaList
        [Route("getAreaList")]
        [HttpPost]
        public object getAreaListAction(getAreaListRequest request)
        {
            string dstid = request.DISTRICT_ID;
            processManager pm = new processManager();
            string sql = pm.getprocessqrystring("getAreaList");// "SELECT ID,AREA_NAME,ID_AREA FROM [DigiCob].[dbo].[area_master]  where [DISTRICT_ID]=@dstid ";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand com = new SqlCommand(sql, connection);
            com.Parameters.AddWithValue("@dstid", dstid);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = com;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            if (dTable.Rows.Count <= 0)
                return Json(new { area_list = new { status = "0", msg = "No data found!" } });
            List<AreaList> AreaListList = new List<AreaList>();
            for (int i = 0; i < dTable.Rows.Count; i++)
            {
                AreaList obj1 = new AreaList();
                obj1.ID = dTable.Rows[i]["ID"].ToString();
                obj1.NAME = dTable.Rows[i]["AREA_NAME"].ToString();
                obj1.VALUE = dTable.Rows[i]["ID_AREA"].ToString();
                AreaListList.Add(obj1);
            }
            return Json(new { area_list = new { status = 1, data = AreaListList } });
        }
        public class getAreaListRequest
        {
            public string DISTRICT_ID { get; set; }
        }
        class AreaList
        {
            public string ID { get; set; }
            public string NAME { get; set; }
            public string VALUE { get; set; }
        }
        //..........................................................getBalanceWallet............................................................................................................

        // POST api/Account/GetBalanceWallet
        [Route("getBalanceWallet")]

        //.........................................................getCategoryList..........................................................................................................
        // POST api/Account/GetCategoryList
        [Route("getCategoryList")]

        //..........................................................getCircleList..........................................................................................................

        // POST api/Account/GetCircleList
        [Route("getCircleList")]
        [HttpPost]
        public object getCircleListAction()
        {
            processManager pm = new processManager();
            string sql = pm.getprocessqrystring("getCircleList"); //"SELECT * FROM [DigiCob].[dbo].[mobile_circle_master]";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            List<CircleList> CircleListList = new List<CircleList>();
            for (int i = 0; i < dTable.Rows.Count; i++)
            {
                CircleList obj1 = new CircleList();
                obj1.cir_id = dTable.Rows[i]["CIR_ID"].ToString();
                obj1.cir_name = dTable.Rows[i]["CIR_NAME"].ToString();
                obj1.id = dTable.Rows[i]["ID"].ToString();
                CircleListList.Add(obj1);
            }
            return Json(new { status = 1, data = CircleListList });
        }
        class CircleList
        {
            public string cir_id { get; set; }
            public string cir_name { get; set; }
            public string id { get; set; }
        }
        //.........................................................getCountryList............................................................................................................

        // POST api/Account/GetCountryList
        [Route("getCountryList")]
        [HttpPost]
        public object getCountryListAction()
        {
            processManager pm = new processManager();
            string sql = pm.getprocessqrystring("getCountryList"); // "SELECT * FROM [DigiCob].[dbo].[country_master]";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            List<CountryList> CountryListList = new List<CountryList>();
            for (int i = 0; i < dTable.Rows.Count; i++)
            {
                CountryList obj1 = new CountryList();
                obj1.ID = dTable.Rows[i]["ID"].ToString();
                obj1.NAME = dTable.Rows[i]["COUNTRY_NAME"].ToString();
                obj1.VALUE = dTable.Rows[i]["COUNTRY_ID"].ToString();
                CountryListList.Add(obj1);
            }
            return Json(new { country_list = new { status = 1, data = CountryListList } });
        }
        class CountryList
        {
            public string ID { get; set; }
            public string NAME { get; set; }
            public string VALUE { get; set; }
        }
        //.......................................................getCustUnderAgent........................................................................................................

        // POST api/Account/GetCustUnderAgent
        [Route("getCustUnderAgent")]
        [HttpPost]
        public object getCustUnderAgentAction(getCustUnderAgentRequest request)
        {
            string agent_id = request.agent_id;
            string branch_id = request.branch_id;
            string name = request.name;
            string acc_type = request.acc_type;
            string acc_cat = request.acc_cat;
            string sqlfinal = "";

            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            connection.Open();
            string agentCodeQuery = "SELECT AgentCode FROM Agent_Onboard WHERE AgentName = (SELECT First_Name FROM Gen_UserRegistration_M_Tbl WHERE UserId = @custid)";
            SqlCommand agentCodeCommand = new SqlCommand(agentCodeQuery, connection);
            agentCodeCommand.Parameters.AddWithValue("@custid", agent_id);
            string agentCode = agentCodeCommand.ExecuteScalar()?.ToString();

            DataSet dSet = new DataSet();
            SqlDataAdapter Da = new SqlDataAdapter();
            sqlfinal = @"select DISTINCT u.Cust_Id as CUST_ID,u.Ref_Id AS REFNO,a.Cust_Name as CUSTOMER_NAME,u.Global_Acc_No as ACID,(SELECT TOP 1 ca.Add_Mobile
                           FROM Cust_Address_M_Tbl ca
                           WHERE ca.Cust_Id = u.Cust_Id
                           ORDER BY ca.Add_AddsTypeId) AS MOBILE_NO from Gen_GlobalAccNo_M_Tbl u 
            inner join Cust_Master_M_Tbl a on u.Cust_Id = a.Cust_Id 
            left join Gen_SchemeMaster_P_Tbl b on u.Sch_Code= b.Sch_Code 
            left join Gen_RefCode_M_Tbl r on r.Code = b.Sch_Type 
            left join Gen_RefCode_M_Tbl s on s.Code = b.Sch_Category 
            left join Cust_Address_M_Tbl c on a.Cust_Id = c.Cust_Id 
            left join Gen_BranchRegistration_M_Tbl g on u.Br_Code=g.Branch_Code 
            LEFT JOIN Dep_Master_M_Tbl dm ON dm.Cust_Id = u.Cust_Id

            left join Gen_UserRegistration_M_Tbl q on u.Agent=q.UserId where u.Authorised='Y' AND dm.AgentIncentive =@agentCode and b.Sch_Category in(" + ConfigurationManager.AppSettings["DepositType"] + ")";
            /*select  a.Cust_Id,b.Global_Acc_No,c.Add_Mobile from [AdssDigicob].[dbo].[Cust_Master_M_Tbl] a inner join [AdssDigicob].[dbo].Gen_GlobalAccNo_M_Tbl b on a.Cust_Id = b.Cust_Id inner join [AdssDigicob].[dbo].[Cust_Address_M_Tbl] c on c.Cust_Id = a.Cust_Id*/

            //if (!String.IsNullOrEmpty(agent_id) && agent_id != "null")
            //    sqlfinal = sqlfinal + " and q.UserId like @agent_id";

            if (!String.IsNullOrEmpty(branch_id) && branch_id != "null")
                sqlfinal = sqlfinal + " and u.Br_Code like @branch_id ";

            if (!String.IsNullOrEmpty(name) && name != "null")
                sqlfinal = sqlfinal + " and a.Cust_Name LIKE @name";

            if (!String.IsNullOrEmpty(acc_type) && acc_type != "null")
                sqlfinal = sqlfinal + " and b.Sch_Code like @acc_type";

            if (!String.IsNullOrEmpty(acc_cat) && acc_cat != "null")
                sqlfinal = sqlfinal + " and b.Sch_Category like @acc_cat";

            SqlCommand comm = new SqlCommand(sqlfinal, connection);
            comm.Parameters.AddWithValue("@name", name + "%");
            comm.Parameters.AddWithValue("@acc_cat", acc_cat + "%");
            comm.Parameters.AddWithValue("@branch_id", branch_id + "%");
            comm.Parameters.AddWithValue("@agent_id", agent_id + "%");
            comm.Parameters.AddWithValue("@acc_type", acc_type + "%");
            comm.Parameters.AddWithValue("@agentCode", agentCode);
            Da.SelectCommand = comm;
            Da.Fill(dSet);
            DataTable DTable = dSet.Tables[0];
            System.Diagnostics.Debug.WriteLine(dSet.Tables[0].Rows.Count);
            if (dSet.Tables[0].Rows.Count <= 0)
                return Json(new { customer_list = new { error = "No results found!" } });
            List<Customerlist> Customerlist = new List<Customerlist>();
            for (int i = 0; i < dSet.Tables[0].Rows.Count; i++)
            {
                Customerlist list = new Customerlist();

                list.CUST_ID = DTable.Rows[i]["CUST_ID"].ToString();
                list.REFNO = DTable.Rows[i]["REFNO"].ToString();
                list.CUST_NAME = DTable.Rows[i]["CUSTOMER_NAME"].ToString();
                list.ACC_NO = DTable.Rows[i]["ACID"].ToString();
                list.MOBILE = DTable.Rows[i]["MOBILE_NO"].ToString();
                Customerlist.Add(list);
            }
            return Json(new { customer_list = new { data = Customerlist } });

        }
        public class getCustUnderAgentRequest
        {

            public string agent_id { get; set; }
            public string branch_id { get; set; }
            public string name { get; set; }
            public string acc_type { get; set; }
            public string acc_cat { get; set; }

        }
        public class Customerlist
        {

            public string CUST_ID;
            public string REFNO;
            public string CUST_NAME;
            public string ACC_NO;
            public string MOBILE;
        }

        //.......................................................getLoanCustUnderAgent....................................................................................................
        // POST api/Account/getLoanCustUnderAgent
        [Route("getLoanCustUnderAgent")]
        [HttpPost]
        public object getLoanCustUnderAgentAction(getLoanCustUnderAgentRequest request)
        {
            string agent_id = request.agent_id;
            string branch_id = request.branch_id;
            string acno = request.acno;
            string sch_code = request.sch_code;
            string sql = "";

            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            DataSet dSet = new DataSet();
            SqlDataAdapter Da = new SqlDataAdapter();
            sql = "select l.Cust_Id,c.Cust_Name,l.Ln_GlobalAccNo,g.Sch_Name,g.Sch_Code from Loan_Master_M_Tbl l inner join Gen_SchemeMaster_P_Tbl g on l.Sch_Code=g.Sch_Code inner join Cust_Master_M_Tbl c on l.Cust_Id=c.Cust_Id where (g.Sch_Type='LON' and l.Authorised='Y' and l.Ln_Status is null and l.Br_Code=@branch_id)";

            //if (!String.IsNullOrEmpty(agent_id) && agent_id != "null")
            //    sql = sql + " And (l.Ln_Agent_Code like @agent_id +'%' OR l.Ln_Agent_Code like '%'+ @agent_id) ";

            //if (!String.IsNullOrEmpty(branch_id) && branch_id != "null")
            //    sql = sql + " AND (l.Br_Code like @branch_id +'%' OR l.Br_Code like '%'+ @branch_id)";

            if (!String.IsNullOrEmpty(acno) && acno != "null")
            {
                sql = sql + " AND ((l.Ln_GlobalAccNo LIKE @acno +'%' OR l.Ln_GlobalAccNo like '%'+ @acno)";
                sql = sql + " OR (c.Cust_Name LIKE @acno +'%' OR c.Cust_Name like '%'+ @acno))";
            }

            if (!String.IsNullOrEmpty(sch_code) && sch_code != "null")
                sql = sql + " AND ((l.Sch_Code like @schcode + '%' OR l.Sch_Code like '%'+ @schcode))";


            SqlCommand cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@agent_id", agent_id);
            cmd.Parameters.AddWithValue("@branch_id", branch_id);
            cmd.Parameters.AddWithValue("@acno", acno);
            cmd.Parameters.AddWithValue("@schcode", sch_code);
            Da.SelectCommand = cmd;
            Da.Fill(dSet);
            DataTable DTable = dSet.Tables[0];
            System.Diagnostics.Debug.WriteLine(dSet.Tables[0].Rows.Count);
            if (dSet.Tables[0].Rows.Count <= 0)
                return Json(new { CustomerList = new { error = "No results found!" } });

            return Json(new { CustomerList = new { data = DTable } });
        }

        public class getLoanCustUnderAgentRequest
        {
            public string agent_id { get; set; }
            public string branch_id { get; set; }
            public string acno { get; set; }
            public string sch_code { get; set; }

        }
        //public class LoanCustlist
        //{
        //    public string CustId { get; set; }
        //    public string Name { get; set; }
        //    public string AccNo { get; set; }
        //    public DataTable Custlist { get; set; }
        //}



        //.......................................................getRDCLCustUnderAgent....................................................................................................
        // POST api/Account/getRDCLCustUnderAgent
        [Route("getRDCLCustUnderAgent")]
        [HttpPost]
        public object getRDCLCustUnderAgentAction(getRDCLCustUnderAgentRequest request)
        {
            string agent_id = request.agent_id;
            string branch_id = request.branch_id;
            string acno = request.acno;
            string sch_code = request.sch_code;
            string sql = "";

            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            DataSet dSet = new DataSet();
            SqlDataAdapter Da = new SqlDataAdapter();
            sql = "select r.Cust_Id,c.Cust_Name,r.RDCL_GlobalAccNo,g.Sch_Name,g.Sch_Code from RDCL_Master_M_Tbl r inner join Gen_SchemeMaster_P_Tbl g on r.Sch_Code=g.Sch_Code inner join Cust_Master_M_Tbl c on r.Cust_Id=c.Cust_Id where (g.Sch_Type='RDCL_T' and r.Authorised='Y'  and r.Br_Code=@branch_id)";

            //if (!String.IsNullOrEmpty(agent_id) && agent_id != "null")
            //    sql = sql + " And (r.RDCL_CollectionAgent like @agent_id +'%' OR r.RDCL_CollectionAgent like '%'+ @agent_id) ";

            if (!String.IsNullOrEmpty(branch_id) && branch_id != "null")
                sql = sql + " AND (r.Br_Code like @branch_id +'%' OR r.Br_Code like '%'+ @branch_id)";

            //if (!String.IsNullOrEmpty(acno) && acno != "null")
            //{ 
            //    sql = sql + " AND ((r.RDCL_GlobalAccNo LIKE @acno +'%' OR r.RDCL_GlobalAccNo like '%'+ @acno)";
            //    sql = sql + " OR (c.Cust_Name LIKE @acno +'%' OR c.Cust_Name like '%'+ @acno))";
            //}

            if (!String.IsNullOrEmpty(sch_code) && sch_code != "null")
                sql = sql + " AND ((r.Sch_Code like @schcode + '%' OR r.Sch_Code like '%'+ @schcode))";


            SqlCommand cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@agent_id", agent_id);
            cmd.Parameters.AddWithValue("@branch_id", branch_id);
            cmd.Parameters.AddWithValue("@acno", acno);
            cmd.Parameters.AddWithValue("@schcode", sch_code);
            Da.SelectCommand = cmd;
            Da.Fill(dSet);
            DataTable DTable = dSet.Tables[0];
            System.Diagnostics.Debug.WriteLine(dSet.Tables[0].Rows.Count);
            if (dSet.Tables[0].Rows.Count <= 0)
                return Json(new { CustomerList = new { error = "No results found!" } });

            return Json(new { CustomerList = new { data = DTable } });
        }

        public class getRDCLCustUnderAgentRequest
        {
            public string agent_id { get; set; }
            public string branch_id { get; set; }
            public string acno { get; set; }
            public string sch_code { get; set; }

        }
        //.......................................................getCustomerDetails.......................................................................................................

        // POST api/Account/GetCustomerDetails
        [Route("getCustomerDetails")]
        [HttpPost]
        public object getCustomerDetailsAction(getCustomerDetailsRequest request)
        {
            string CUST_REF_ID = request.CUST_REF_ID;
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            if (string.IsNullOrEmpty(CUST_REF_ID))
                return Json(new { customer_list = new { status = 0, error = "Fill reference id, please!" } });
            //string sql = "SELECT   u.* ,a.BRANCH_NAME,CSM.STATE_NAME as CState,PSM.STATE_NAME as PState , CDM.DISTRICT_NAME as CDistrict,PDM.DISTRICT_NAME as PDistrict, CAM.AREA_NAME as CCity,PAM.AREA_NAME as PCity , DOCS.PROOF_OF_IDENTITY_DATA,DOCS.PROOF_OF_ADDRESS_DATA,DOCS.DOB_PROOF_DATA,DOCS.SIGNATURE_DATA,DOCS.PHOTOGRAPH_DATA,DOCS.FINGER_PRINT_DATA,DOCS.ID_FORMAT,DOCS.ADDR_FORMAT,DOCS.DOB_FORMAT,DOCS.SIGN_FORMAT,DOCS.PHOTO_FORMAT,ttl.MASTER_NAME as TTL_NAME,gnd.MASTER_NAME as GND_NAME,occu.MASTER_NAME as OCCU_NAME, A_TYPE.MASTER_NAME as ACC_TYPE,C_TYPE.MASTER_NAME as CUST_TYPE FROM customer_master u  left join branch_master a ON u.BRANCH_CODE = a.BRANCH_CODE LEFT JOIN state_master CSM ON u.CORRES_STATE = CSM.STATE_ID LEFT JOIN district_master CDM ON u.CORRES_DISTRICT = CDM.DISTRICT_ID LEFT JOIN area_master CAM ON u.CORRES_CITY = CAM.ID_AREA LEFT JOIN state_master PSM ON u.PERM_STATE = PSM.STATE_ID LEFT JOIN district_master PDM ON u.PERM_DISTRICT = PDM.DISTRICT_ID LEFT JOIN area_master PAM ON u.PERM_CITY = PAM.ID_AREA LEFT JOIN documents DOCS ON u.REFNO = DOCS.REF_NO LEFT JOIN masters ttl ON u.TITLE = ttl.CODE LEFT JOIN masters gnd ON u.GENDER = gnd.CODE LEFT JOIN masters occu ON u.OCCUPATION = occu.CODE LEFT JOIN masters A_TYPE ON u.ACCOUNTTYPE = A_TYPE.CODE LEFT JOIN masters C_TYPE ON u.CUSTOMERTYPE = C_TYPE.code WHERE u.CUST_ID = @CUST_ID /*and ttl.CATEGORY='NTITLE'*/ and gnd.CATEGORY='GNDR' /*and occu.CATEGORY='OCCU' and A_TYPE.CATEGORY='ACC_TYPE' and C_TYPE.CATEGORY='CONSTITUTION'*/";
            string sql = "SELECT u.* ,a.BRANCH_NAME,CSM.STATE_NAME as CState,PSM.STATE_NAME as PState , CDM.DISTRICT_NAME as CDistrict,PDM.DISTRICT_NAME as PDistrict, CAM.AREA_NAME as CCity,PAM.AREA_NAME as PCity , DOCS.PROOF_OF_IDENTITY_DATA,DOCS.PROOF_OF_ADDRESS_DATA,DOCS.DOB_PROOF_DATA,DOCS.SIGNATURE_DATA,DOCS.PHOTOGRAPH_DATA,DOCS.FINGER_PRINT_DATA,DOCS.ID_FORMAT,DOCS.ADDR_FORMAT,DOCS.DOB_FORMAT,DOCS.SIGN_FORMAT,DOCS.PHOTO_FORMAT,ttl.MASTER_NAME as TTL_NAME,gnd.MASTER_NAME as GND_NAME,occu.MASTER_NAME as OCCU_NAME, A_TYPE.MASTER_NAME as ACC_TYPE,C_TYPE.MASTER_NAME as CUST_TYPE FROM customer_master u  left join branch_master a ON u.BRANCH_CODE = a.BRANCH_CODE LEFT JOIN state_master CSM ON u.CORRES_STATE = CSM.STATE_ID LEFT JOIN district_master CDM ON u.CORRES_DISTRICT = CDM.DISTRICT_ID LEFT JOIN area_master CAM ON u.CORRES_CITY = CAM.ID_AREA LEFT JOIN state_master PSM ON u.PERM_STATE = PSM.STATE_ID LEFT JOIN district_master PDM ON u.PERM_DISTRICT = PDM.DISTRICT_ID LEFT JOIN area_master PAM ON u.PERM_CITY = PAM.ID_AREA LEFT JOIN documents DOCS ON u.REFNO = DOCS.REF_NO LEFT JOIN masters ttl ON u.TITLE = ttl.CODE LEFT JOIN masters gnd ON u.GENDER = gnd.CODE LEFT JOIN masters occu ON u.OCCUPATION = occu.CODE LEFT JOIN masters A_TYPE ON u.ACCOUNTTYPE = A_TYPE.CODE LEFT JOIN masters C_TYPE ON u.CUSTOMERTYPE = C_TYPE.code WHERE u.REFNO = @CUST_REF_ID and gnd.CATEGORY = 'GNDR'";

            SqlCommand cmd = new SqlCommand(sql, connection);

            cmd.Parameters.AddWithValue("@CUST_REF_ID", CUST_REF_ID);
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();
            da.SelectCommand = cmd;
            da.Fill(ds);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                string docsql = "select * from documents where REF_NO=@refno";
                SqlCommand doccmd = new SqlCommand(docsql, connection);
                doccmd.Parameters.AddWithValue("@refno", dt.Rows[0]["REFNO"].ToString());
                SqlDataAdapter docda = new SqlDataAdapter();
                DataSet docset = new DataSet();
                docda.SelectCommand = doccmd;
                docda.Fill(docset);
                DataTable docdt = docset.Tables[0];
                var customer = new Dictionary<string, object>();
                if (docdt.Rows.Count <= 0)
                {
                    customer.Add("proofOfIdentity", "-");
                    customer.Add("identityProofNo", "-");
                    customer.Add("identityProofIssuedBy", "-");
                    customer.Add("identityProofIssueDate", "-");
                    customer.Add("identityProofSubmitted", false);
                    customer.Add("proofOfAddress", "-");
                    customer.Add("addressProofNo", "-");
                    customer.Add("addressProofIssuedBy", "-");
                    customer.Add("addressProofIssueDate", "-");
                    customer.Add("addressProofSubmitted", false);
                    goto A;
                }
                if (docdt.Rows[0]["PROOF_OF_IDENTITY_DATA"].ToString() != " ")
                {
                    customer.Add("proofOfIdentity", docdt.Rows[0]["PROOF_OF_IDENTITY_DATA"].ToString());
                    customer.Add("identityProofNo", "-");
                    customer.Add("identityProofIssuedBy", "-");
                    customer.Add("identityProofIssueDate", "-");
                    customer.Add("identityProofSubmitted", true);
                }
                else
                {
                    customer.Add("proofOfIdentity", "-");
                    customer.Add("identityProofNo", "-");
                    customer.Add("identityProofIssuedBy", "-");
                    customer.Add("identityProofIssueDate", "-");
                    customer.Add("identityProofSubmitted", false);
                }
                if (docdt.Rows[0]["PROOF_OF_ADDRESS_DATA"].ToString() != " ")
                {
                    customer.Add("proofOfAddress", docdt.Rows[0]["PROOF_OF_ADDRESS_DATA"].ToString());
                    customer.Add("addressProofNo", "-");
                    customer.Add("addressProofIssuedBy", "-");
                    customer.Add("addressProofIssueDate", "-");
                    customer.Add("addressProofSubmitted", true);
                }
                else
                {
                    customer.Add("proofOfAddress", "-");
                    customer.Add("addressProofNo", "-");
                    customer.Add("addressProofIssuedBy", "-");
                    customer.Add("addressProofIssueDate", "-");
                    customer.Add("addressProofSubmitted", false);
                }
                if (docdt.Rows[0]["SIGNATURE_DATA"].ToString() != " ")
                {
                }
                else
                {
                }
                if (docdt.Rows[0]["PHOTOGRAPH_DATA"].ToString() != " ")
                {
                }
                else
                {
                }
                if (docdt.Rows[0]["FINGER_PRINT_DATA"].ToString() != " ")
                {
                }
                else
                {
                }
            A:
                customer.Add("refno", dt.Rows[0]["REFNO"].ToString());
                customer.Add("category", "MEM");//dt.Rows[0]["CATEGORY"].ToString());
                customer.Add("custId", dt.Rows[0]["CUST_ID"].ToString());
                customer.Add("firstname", dt.Rows[0]["FIRSTNAME"].ToString());
                customer.Add("middlename", dt.Rows[0]["MIDDLENAME"].ToString());
                customer.Add("lastname", dt.Rows[0]["LASTNAME"].ToString());
                customer.Add("customerName", dt.Rows[0]["CUSTOMER_NAME"].ToString());
                customer.Add("constitution", dt.Rows[0]["CONSTITUTION"].ToString());
                customer.Add("corresAddress1", dt.Rows[0]["CORRES_ADDRESS1"].ToString());
                customer.Add("corresAddress2", dt.Rows[0]["CORRES_ADDRESS2"].ToString());
                customer.Add("corresLandmark", dt.Rows[0]["CORRES_LANDMARK"].ToString());
                customer.Add("corresPin", dt.Rows[0]["CORRES_PIN"].ToString());
                customer.Add("corresCareof", dt.Rows[0]["CORRES_CAREOF"].ToString());
                customer.Add("corresSameAsPerm", dt.Rows[0]["CORRES_SAME_AS_PERM"].ToString());
                customer.Add("permAddress1", dt.Rows[0]["PERM_ADDRESS1"].ToString());
                customer.Add("permAddress2", dt.Rows[0]["PERM_ADDRESS2"].ToString());
                customer.Add("permLandmark", dt.Rows[0]["PERM_LANDMARK"].ToString());
                customer.Add("permPin", dt.Rows[0]["PERM_PIN"].ToString());
                customer.Add("permCareof", dt.Rows[0]["PERM_CAREOF"].ToString());
                customer.Add("mobileNo", dt.Rows[0]["MOBILE_NO"].ToString());
                customer.Add("productCode", dt.Rows[0]["PRODUCT_CODE"].ToString());
                customer.Add("modeOperation", dt.Rows[0]["MODE_OPERATION"].ToString());
                customer.Add("branchCode", dt.Rows[0]["BRANCH_CODE"].ToString());
                customer.Add("cbsStatus", dt.Rows[0]["CBS_STATUS"].ToString());
                customer.Add("createdBy", dt.Rows[0]["CREATED_BY"].ToString());
                customer.Add("id", dt.Rows[0]["ID"].ToString());
                customer.Add("agentId", dt.Rows[0]["AGENT_ID"].ToString());
                customer.Add("userName", dt.Rows[0]["USER_NAME"].ToString());
                customer.Add("password", dt.Rows[0]["PASSWORD"].ToString());
                customer.Add("passwordExpiryDate", dt.Rows[0]["PASSWORD_EXPIRY_DATE"].ToString());
                customer.Add("passwordChangeDate", dt.Rows[0]["PASSWORD_CHANGE_DATE"].ToString());
                customer.Add("isLocked", dt.Rows[0]["IS_LOCKED"].ToString());
                customer.Add("delFlag", dt.Rows[0]["DEL_FLAG"].ToString());
                customer.Add("passwordWrongCount", dt.Rows[0]["PASSWORD_WRONG_COUNT"].ToString());
                customer.Add("appUsageApproved", dt.Rows[0]["APP_USAGE_APPROVED"].ToString());
                customer.Add("status", dt.Rows[0]["STATUS"].ToString());
                customer.Add("emailId", dt.Rows[0]["EMAIL_ID"].ToString());
                customer.Add("primaryAccNo", dt.Rows[0]["PRIMARY_ACC_NO"].ToString());
                customer.Add("verifiedBy", dt.Rows[0]["VERIFIED_BY"].ToString());
                customer.Add("verifiedDate", dt.Rows[0]["VERIFIED_DATE"].ToString());
                customer.Add("nomineeName", dt.Rows[0]["NOMINEE_NAME"].ToString());
                customer.Add("nomineeAddress", dt.Rows[0]["NOMINEE_ADDRESS"].ToString());
                customer.Add("nomineeRelation", dt.Rows[0]["NOMINEE_RELATION"].ToString());
                customer.Add("opBal", dt.Rows[0]["OP_BAL"].ToString());
                customer.Add("IntroType", dt.Rows[0]["DOB_PROOF_SUBMITTED"].ToString());
                customer.Add("IntroAddr", dt.Rows[0]["INTRO_ADDR"].ToString());
                customer.Add("IntroMobileNo", dt.Rows[0]["INTRO_MOBILE_NO"].ToString());
                customer.Add("MothersName", dt.Rows[0]["MOTHERS_NAME"].ToString());
                customer.Add("Aadhar", dt.Rows[0]["AADHAR"].ToString());
                customer.Add("PanNo", dt.Rows[0]["PANNO"].ToString());
                customer.Add("Nationality", dt.Rows[0]["NATIONALITY"].ToString());
                customer.Add("Religion", dt.Rows[0]["RELIGION"].ToString());
                customer.Add("Caste", dt.Rows[0]["CASTE"].ToString());
                customer.Add("MaritalStatus", dt.Rows[0]["MARITAL_STATUS"].ToString());
                customer.Add("ContactNo", dt.Rows[0]["CONTACT_NO"].ToString());
                customer.Add("PermContry", dt.Rows[0]["PERM_COUNTRY"].ToString());
                customer.Add("EmpId", dt.Rows[0]["EMP_ID"].ToString());
                customer.Add("dob", dt.Rows[0]["DOB"].ToString());
                customer.Add("branchName", dt.Rows[0]["BRANCHNAME"].ToString());
                customer.Add("corresState", dt.Rows[0]["CState"].ToString());
                customer.Add("permState", dt.Rows[0]["PState"].ToString());
                customer.Add("corresDistrict", dt.Rows[0]["CDistrict"].ToString());
                customer.Add("permDistrict", dt.Rows[0]["PDistrict"].ToString());
                customer.Add("corresCity", dt.Rows[0]["CCity"].ToString());
                customer.Add("permCity", dt.Rows[0]["PCity"].ToString());
                customer.Add("title", dt.Rows[0]["TTL_NAME"].ToString());
                customer.Add("gender", dt.Rows[0]["GND_NAME"].ToString());
                customer.Add("occupation", dt.Rows[0]["OCCU_NAME"].ToString());
                customer.Add("accounttype", dt.Rows[0]["ACC_TYPE"].ToString());
                customer.Add("customertype", dt.Rows[0]["CUST_TYPE"].ToString());
                customer.Add("PHOTOGRAPH_DATA", dt.Rows[0]["PHOTOGRAPH_DATA"].ToString());
                customer.Add("PROOF_OF_IDENTITY_DATA", dt.Rows[0]["PROOF_OF_IDENTITY_DATA"].ToString());
                customer.Add("PROOF_OF_ADDRESS_DATA", dt.Rows[0]["PROOF_OF_ADDRESS_DATA"].ToString());
                customer.Add("DOB_PROOF_DATA", dt.Rows[0]["DOB_PROOF_DATA"].ToString());
                customer.Add("SIGNATURE_DATA", dt.Rows[0]["SIGNATURE_DATA"].ToString());
                customer.Add("FINGER_PRINT_DATA", /*dt.Rows[0]["FINGER_PRINT_FORMAT"].ToString() + "," + */dt.Rows[0]["FINGER_PRINT_DATA"].ToString());
                return Json(new { customer_list = new { status = 1, data = customer } });
            }
            else
                return Json(new { customer_list = new { status = 0, error = "No data found, check reference id!" } });
        }
        public class getCustomerDetailsRequest
        {
            public string CUST_REF_ID { get; set; }
        }
        //....................................................getCustomerDetailsByCustID................................................................................................

        // POST api/Account/GetCustomerDetailsByCustID
        [Route("getCustomerDetailsByCustID")]
        [HttpPost]
        public object getCustomerDetailsByCustIDAction(getCustomerDetailsByCustIDRequest request)
        {
            string CUST_ID = request.CUST_ID;
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            if (string.IsNullOrEmpty(CUST_ID))
                return Json(new { customer_list = new { status = 0, error = "Fill customer id, please!" } });
            //string sql = "SELECT   u.* ,a.BRANCH_NAME,CSM.STATE_NAME as CState,PSM.STATE_NAME as PState , CDM.DISTRICT_NAME as CDistrict,PDM.DISTRICT_NAME as PDistrict, CAM.AREA_NAME as CCity,PAM.AREA_NAME as PCity , DOCS.PROOF_OF_IDENTITY_DATA,DOCS.PROOF_OF_ADDRESS_DATA,DOCS.DOB_PROOF_DATA,DOCS.SIGNATURE_DATA,DOCS.PHOTOGRAPH_DATA,DOCS.FINGER_PRINT_DATA,DOCS.ID_FORMAT,DOCS.ADDR_FORMAT,DOCS.DOB_FORMAT,DOCS.SIGN_FORMAT,DOCS.PHOTO_FORMAT,ttl.MASTER_NAME as TTL_NAME,gnd.MASTER_NAME as GND_NAME,occu.MASTER_NAME as OCCU_NAME, A_TYPE.MASTER_NAME as ACC_TYPE,C_TYPE.MASTER_NAME as CUST_TYPE FROM customer_master u  left join branch_master a ON u.BRANCH_CODE = a.BRANCH_CODE LEFT JOIN state_master CSM ON u.CORRES_STATE = CSM.STATE_ID LEFT JOIN district_master CDM ON u.CORRES_DISTRICT = CDM.DISTRICT_ID LEFT JOIN area_master CAM ON u.CORRES_CITY = CAM.ID_AREA LEFT JOIN state_master PSM ON u.PERM_STATE = PSM.STATE_ID LEFT JOIN district_master PDM ON u.PERM_DISTRICT = PDM.DISTRICT_ID LEFT JOIN area_master PAM ON u.PERM_CITY = PAM.ID_AREA LEFT JOIN documents DOCS ON u.REFNO = DOCS.REF_NO LEFT JOIN masters ttl ON u.TITLE = ttl.CODE LEFT JOIN masters gnd ON u.GENDER = gnd.CODE LEFT JOIN masters occu ON u.OCCUPATION = occu.CODE LEFT JOIN masters A_TYPE ON u.ACCOUNTTYPE = A_TYPE.CODE LEFT JOIN masters C_TYPE ON u.CUSTOMERTYPE = C_TYPE.code WHERE u.CUST_ID = @CUST_ID /*and ttl.CATEGORY='NTITLE'*/ and gnd.CATEGORY='GNDR' /*and occu.CATEGORY='OCCU' and A_TYPE.CATEGORY='ACC_TYPE' and C_TYPE.CATEGORY='CONSTITUTION'*/";
            string sql = "SELECT u.* ,a.BRANCH_NAME,CSM.STATE_NAME as CState,PSM.STATE_NAME as PState , CDM.DISTRICT_NAME as CDistrict,PDM.DISTRICT_NAME as PDistrict, CAM.AREA_NAME as CCity,PAM.AREA_NAME as PCity , DOCS.PROOF_OF_IDENTITY_DATA,DOCS.PROOF_OF_ADDRESS_DATA,DOCS.DOB_PROOF_DATA,DOCS.SIGNATURE_DATA,DOCS.PHOTOGRAPH_DATA,DOCS.FINGER_PRINT_DATA,DOCS.ID_FORMAT,DOCS.ADDR_FORMAT,DOCS.DOB_FORMAT,DOCS.SIGN_FORMAT,DOCS.PHOTO_FORMAT,ttl.MASTER_NAME as TTL_NAME,gnd.MASTER_NAME as GND_NAME,occu.MASTER_NAME as OCCU_NAME, A_TYPE.MASTER_NAME as ACC_TYPE,C_TYPE.MASTER_NAME as CUST_TYPE FROM customer_master u  left join branch_master a ON u.BRANCH_CODE = a.BRANCH_CODE LEFT JOIN state_master CSM ON u.CORRES_STATE = CSM.STATE_ID LEFT JOIN district_master CDM ON u.CORRES_DISTRICT = CDM.DISTRICT_ID LEFT JOIN area_master CAM ON u.CORRES_CITY = CAM.ID_AREA LEFT JOIN state_master PSM ON u.PERM_STATE = PSM.STATE_ID LEFT JOIN district_master PDM ON u.PERM_DISTRICT = PDM.DISTRICT_ID LEFT JOIN area_master PAM ON u.PERM_CITY = PAM.ID_AREA LEFT JOIN documents DOCS ON u.REFNO = DOCS.REF_NO LEFT JOIN masters ttl ON u.TITLE = ttl.CODE LEFT JOIN masters gnd ON u.GENDER = gnd.CODE LEFT JOIN masters occu ON u.OCCUPATION = occu.CODE LEFT JOIN masters A_TYPE ON u.ACCOUNTTYPE = A_TYPE.CODE LEFT JOIN masters C_TYPE ON u.CUSTOMERTYPE = C_TYPE.code WHERE u.CUST_ID = @CUST_ID and gnd.CATEGORY = 'GNDR'";
            SqlCommand cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@CUST_ID", CUST_ID);
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();
            da.SelectCommand = cmd;
            da.Fill(ds);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                string docsql = "select * from documents where REF_NO=@refno";
                SqlCommand doccmd = new SqlCommand(docsql, connection);
                doccmd.Parameters.AddWithValue("@refno", dt.Rows[0]["REFNO"].ToString());
                SqlDataAdapter docda = new SqlDataAdapter();
                DataSet docset = new DataSet();
                docda.SelectCommand = doccmd;
                docda.Fill(docset);
                DataTable docdt = docset.Tables[0];
                var customer = new Dictionary<string, object>();
                if (docdt.Rows[0]["PROOF_OF_IDENTITY_DATA"].ToString() != null)
                {
                    customer.Add("proofOfIdentity", docdt.Rows[0]["PROOF_OF_IDENTITY_DATA"].ToString());
                    customer.Add("identityProofNo", "-");
                    customer.Add("identityProofIssuedBy", "-");
                    customer.Add("identityProofIssueDate", "-");
                    customer.Add("identityProofSubmitted", true);
                }
                else
                {
                    customer.Add("proofOfIdentity", "-");
                    customer.Add("identityProofNo", "-");
                    customer.Add("identityProofIssuedBy", "-");
                    customer.Add("identityProofIssueDate", "-");
                    customer.Add("identityProofSubmitted", false);
                }
                if (docdt.Rows[0]["PROOF_OF_ADDRESS_DATA"].ToString() != null)
                {
                    customer.Add("proofOfAddress", docdt.Rows[0]["PROOF_OF_ADDRESS_DATA"].ToString());
                    customer.Add("addressProofNo", "-");
                    customer.Add("addressProofIssuedBy", "-");
                    customer.Add("addressProofIssueDate", "-");
                    customer.Add("addressProofSubmitted", true);
                }
                else
                {
                    customer.Add("proofOfAddress", "-");
                    customer.Add("addressProofNo", "-");
                    customer.Add("addressProofIssuedBy", "-");
                    customer.Add("addressProofIssueDate", "-");
                    customer.Add("addressProofSubmitted", false);
                }
                if (docdt.Rows[0]["SIGNATURE_DATA"].ToString() != null)
                {
                }
                else
                {
                }
                if (docdt.Rows[0]["PHOTOGRAPH_DATA"].ToString() != null)
                {
                }
                else
                {
                }
                if (docdt.Rows[0]["FINGER_PRINT_DATA"].ToString() != null)
                {
                }
                else
                {
                }
                customer.Add("refno", dt.Rows[0]["REFNO"].ToString());
                customer.Add("category", "MEM");//dt.Rows[0]["CATEGORY"].ToString());
                customer.Add("custId", dt.Rows[0]["CUST_ID"].ToString());
                customer.Add("firstname", dt.Rows[0]["FIRSTNAME"].ToString());
                customer.Add("middlename", dt.Rows[0]["MIDDLENAME"].ToString());
                customer.Add("lastname", dt.Rows[0]["LASTNAME"].ToString());
                customer.Add("customerName", dt.Rows[0]["CUSTOMER_NAME"].ToString());
                customer.Add("constitution", dt.Rows[0]["CONSTITUTION"].ToString());
                customer.Add("corresAddress1", dt.Rows[0]["CORRES_ADDRESS1"].ToString());
                customer.Add("corresAddress2", dt.Rows[0]["CORRES_ADDRESS2"].ToString());
                customer.Add("corresLandmark", dt.Rows[0]["CORRES_LANDMARK"].ToString());
                customer.Add("corresPin", dt.Rows[0]["CORRES_PIN"].ToString());
                customer.Add("corresCareof", dt.Rows[0]["CORRES_CAREOF"].ToString());
                customer.Add("corresSameAsPerm", dt.Rows[0]["CORRES_SAME_AS_PERM"].ToString());
                customer.Add("permAddress1", dt.Rows[0]["PERM_ADDRESS1"].ToString());
                customer.Add("permAddress2", dt.Rows[0]["PERM_ADDRESS2"].ToString());
                customer.Add("permLandmark", dt.Rows[0]["PERM_LANDMARK"].ToString());
                customer.Add("permPin", dt.Rows[0]["PERM_PIN"].ToString());
                customer.Add("permCareof", dt.Rows[0]["PERM_CAREOF"].ToString());
                customer.Add("mobileNo", dt.Rows[0]["MOBILE_NO"].ToString());
                customer.Add("productCode", dt.Rows[0]["PRODUCT_CODE"].ToString());
                customer.Add("modeOperation", dt.Rows[0]["MODE_OPERATION"].ToString());
                customer.Add("branchCode", dt.Rows[0]["BRANCH_CODE"].ToString());
                customer.Add("cbsStatus", dt.Rows[0]["CBS_STATUS"].ToString());
                customer.Add("createdBy", dt.Rows[0]["CREATED_BY"].ToString());
                customer.Add("id", dt.Rows[0]["ID"].ToString());
                customer.Add("agentId", dt.Rows[0]["AGENT_ID"].ToString());
                customer.Add("userName", dt.Rows[0]["USER_NAME"].ToString());
                customer.Add("password", dt.Rows[0]["PASSWORD"].ToString());
                customer.Add("passwordExpiryDate", dt.Rows[0]["PASSWORD_EXPIRY_DATE"].ToString());
                customer.Add("passwordChangeDate", dt.Rows[0]["PASSWORD_CHANGE_DATE"].ToString());
                customer.Add("isLocked", dt.Rows[0]["IS_LOCKED"].ToString());
                customer.Add("delFlag", dt.Rows[0]["DEL_FLAG"].ToString());
                customer.Add("passwordWrongCount", dt.Rows[0]["PASSWORD_WRONG_COUNT"].ToString());
                customer.Add("appUsageApproved", dt.Rows[0]["APP_USAGE_APPROVED"].ToString());
                customer.Add("status", dt.Rows[0]["STATUS"].ToString());
                customer.Add("emailId", dt.Rows[0]["EMAIL_ID"].ToString());
                customer.Add("primaryAccNo", dt.Rows[0]["PRIMARY_ACC_NO"].ToString());
                customer.Add("verifiedBy", dt.Rows[0]["VERIFIED_BY"].ToString());
                customer.Add("verifiedDate", dt.Rows[0]["VERIFIED_DATE"].ToString());
                customer.Add("nomineeName", dt.Rows[0]["NOMINEE_NAME"].ToString());
                customer.Add("nomineeAddress", dt.Rows[0]["NOMINEE_ADDRESS"].ToString());
                customer.Add("nomineeRelation", dt.Rows[0]["NOMINEE_RELATION"].ToString());
                customer.Add("opBal", dt.Rows[0]["OP_BAL"].ToString());
                customer.Add("IntroType", dt.Rows[0]["DOB_PROOF_SUBMITTED"].ToString());
                customer.Add("IntroAddr", dt.Rows[0]["INTRO_ADDR"].ToString());
                customer.Add("IntroMobileNo", dt.Rows[0]["INTRO_MOBILE_NO"].ToString());
                customer.Add("MothersName", dt.Rows[0]["MOTHERS_NAME"].ToString());
                customer.Add("Aadhar", dt.Rows[0]["AADHAR"].ToString());
                customer.Add("PanNo", dt.Rows[0]["PANNO"].ToString());
                customer.Add("Nationality", dt.Rows[0]["NATIONALITY"].ToString());
                customer.Add("Religion", dt.Rows[0]["RELIGION"].ToString());
                customer.Add("Caste", dt.Rows[0]["CASTE"].ToString());
                customer.Add("MaritalStatus", dt.Rows[0]["MARITAL_STATUS"].ToString());
                customer.Add("ContactNo", dt.Rows[0]["CONTACT_NO"].ToString());
                customer.Add("PermContry", dt.Rows[0]["PERM_COUNTRY"].ToString());
                customer.Add("EmpId", dt.Rows[0]["EMP_ID"].ToString());
                customer.Add("dob", dt.Rows[0]["DOB"].ToString());
                customer.Add("branchName", dt.Rows[0]["BRANCHNAME"].ToString());
                customer.Add("corresState", dt.Rows[0]["CState"].ToString());
                customer.Add("permState", dt.Rows[0]["PState"].ToString());
                customer.Add("corresDistrict", dt.Rows[0]["CDistrict"].ToString());
                customer.Add("permDistrict", dt.Rows[0]["PDistrict"].ToString());
                customer.Add("corresCity", dt.Rows[0]["CCity"].ToString());
                customer.Add("permCity", dt.Rows[0]["PCity"].ToString());
                customer.Add("title", dt.Rows[0]["TTL_NAME"].ToString());
                customer.Add("gender", dt.Rows[0]["GND_NAME"].ToString());
                customer.Add("occupation", dt.Rows[0]["OCCU_NAME"].ToString());
                customer.Add("accounttype", dt.Rows[0]["ACC_TYPE"].ToString());
                customer.Add("customertype", dt.Rows[0]["CUST_TYPE"].ToString());
                customer.Add("PHOTOGRAPH_DATA", dt.Rows[0]["PHOTO_FORMAT"].ToString() + "," + dt.Rows[0]["PHOTOGRAPH_DATA"].ToString());
                customer.Add("PROOF_OF_IDENTITY_DATA", dt.Rows[0]["ID_FORMAT"].ToString() + "," + dt.Rows[0]["PROOF_OF_IDENTITY_DATA"].ToString());
                customer.Add("PROOF_OF_ADDRESS_DATA", dt.Rows[0]["ADDR_FORMAT"].ToString() + "," + dt.Rows[0]["PROOF_OF_ADDRESS_DATA"].ToString());
                customer.Add("DOB_PROOF_DATA", dt.Rows[0]["DOB_FORMAT"].ToString() + "," + dt.Rows[0]["DOB_PROOF_DATA"].ToString());
                customer.Add("SIGNATURE_DATA", dt.Rows[0]["SIGN_FORMAT"].ToString() + "," + dt.Rows[0]["SIGNATURE_DATA"].ToString());
                customer.Add("FINGER_PRINT_DATA", /*dt.Rows[0]["FINGER_PRINT_FORMAT"].ToString() + "," + */dt.Rows[0]["FINGER_PRINT_DATA"].ToString());
                return Json(new { customer_list = new { status = 1, data = customer } });
            }
            else
                return Json(new { customer_list = new { status = 0, error = "No data found, check customer id!" } });
        }
        public class getCustomerDetailsByCustIDRequest
        {
            public string CUST_ID { get; set; }
        }
        //.....................................................getCustomerKYC_ByCustID......................................................................................................
        // POST api/Account/GetCustomerKYC_ByCustID
        [Route("getCustomerKYC_ByCustID")]
        [HttpPost]
        public object getCustomerKYC_ByCustIDAction(getCustomerKYC_ByCustIDRequest request)
        {
            string CUST_ID = request.CUST_ID;
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            string sql = "SELECT * FROM [AdssDigicob].[dbo].[Cust_Master_M_Tbl] WHERE [Cust_Id]=@CUST_ID";
            //SELECT * FROM customer_master where CUST_ID=@CUST_ID";
            SqlCommand cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@CUST_ID", CUST_ID);
            DataSet dset = new DataSet();
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            da.Fill(dset);
            DataTable dt = dset.Tables[0];
            if (dt.Rows.Count > 0)
            {
                string sql1 = "select * from documents where REF_NO=@REFNO and IS_ACTIVE=@IS_ACTIVE";
                SqlCommand cmd1 = new SqlCommand(sql1, connection);
                cmd1.Parameters.AddWithValue("@REFNO", dt.Rows[0]["REFNO"].ToString());
                cmd1.Parameters.AddWithValue("@IS_ACTIVE", 1);
                da.SelectCommand = cmd1;
                da.Fill(ds);
                DataTable dtb = ds.Tables[0];
                if (dtb.Rows.Count > 0)
                    return Json(new { status = 1, data = "KYC exist!" });
                else
                    return Json(new { status = 0, data = "KYC not exist!" });
            }
            return Json(new { status = 0, data = "Check customer id!" });
        }
        public class getCustomerKYC_ByCustIDRequest
        {
            public string CUST_ID { get; set; }
        }
        //....................................................getCustomerListByAgent.......................................................................................................
        // POST api/Account/GetCustomerListByAgent
        [Route("getCustomerListByAgent")]
        [HttpPost]
        public object getCustomerListByAgentAction(getCustomerListByAgentRequest request)
        {
            string agent_id = request.agent_id;
            string branch_id = request.branch_id;
            string sqlfinal = "";
            sqlfinal = "SELECT * FROM customer_master u LEFT JOIN acc_master a on a.CUST_ID = u.CUST_ID WHERE u.DEL_FLAG = 0 and u.STATUS = 1";
            if (!string.IsNullOrEmpty(agent_id))
                sqlfinal = sqlfinal + " and u.AGENT_ID = @agent_id";
            if (!string.IsNullOrEmpty(branch_id))
                sqlfinal = sqlfinal + " and u.BRANCH_CODE = @branch_id";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sqlfinal, connection);
            comm.Parameters.AddWithValue("@branch_id", branch_id);
            comm.Parameters.AddWithValue("@agent_id", agent_id);
            DataSet dSet = new DataSet();
            SqlDataAdapter Da = new SqlDataAdapter();
            Da.SelectCommand = comm;
            Da.Fill(dSet);
            DataTable DTable = dSet.Tables[0];
            List<CustomerList> Customerlist = new List<CustomerList>();
            if (DTable.Rows.Count <= 0)
                return Json(new { customer_list = new { error = "No results found!" } });
            for (int i = 0; i < DTable.Rows.Count; i++)
            {
                CustomerList list = new CustomerList();
                list.CUST_ID = DTable.Rows[i]["CUST_ID"].ToString();
                list.REFNO = DTable.Rows[i]["REFNO"].ToString();
                list.CUST_NAME = DTable.Rows[i]["CUSTOMER_NAME"].ToString();
                Customerlist.Add(list);
            }
            return Json(new { customer_list = new { data = Customerlist } });
        }
        public class getCustomerListByAgentRequest
        {

            public string agent_id { get; set; }
            public string branch_id { get; set; }
        }
        public class CustomerList
        {
            public string CUST_ID;
            public string REFNO;
            public string CUST_NAME;
        }
        //.......................................................getDistrictList....................................................................................................

        // POST api/Account/GetDistrictList
        [Route("getDistrictList")]
        [HttpPost]
        public object getDistrictListAction(getDistrictListRequest request)
        {
            string STATE_ID = request.STATE_ID;
            processManager pm = new processManager();
            string sql = pm.getprocessqrystring("getDistrictList"); //"SELECT ID,DISTRICT_NAME,DISTRICT_ID FROM [DigiCob].[dbo].[district_master] WHERE [STATE_ID]=@STATE_ID";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@STATE_ID", STATE_ID);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;

            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            if (dTable.Rows.Count <= 0)
                return Json(new { district_list = new { status = 0, msg = "Given StateID doesn't exist!" } });
            List<DistrictList> DistrictListList = new List<DistrictList>();
            for (int i = 0; i < dTable.Rows.Count; i++)
            {
                DistrictList obj1 = new DistrictList();
                obj1.ID = dTable.Rows[i]["ID"].ToString();
                obj1.NAME = dTable.Rows[i]["DISTRICT_NAME"].ToString();
                obj1.VALUE = dTable.Rows[i]["DISTRICT_ID"].ToString();
                DistrictListList.Add(obj1);
            }
            return Json(new { district_list = new { status = 1, data = DistrictListList } });
        }
        class DistrictList
        {
            public string ID;
            public string NAME;
            public string VALUE;
        }
        public class getDistrictListRequest
        {
            public string STATE_ID { get; set; }
        }
        //.........................................................getLoanAccountHolder...................................................................................................

        // POST api/Account/GetLoanAccountHolder 
        [Route("getLoanAccountHolder")]
        [HttpPost]
        public object getLoanAccountHolderAction(getLoanAccountHolderRequest request)
        {
            string acno = request.account_no;
            DateTime ddate = request.demandDate;
            string flag = request.flag;
            //string agent = request.agent;
            string schemeCode = request.sch_code;
            string branch_id = request.branch_id;
            string sql = "";
            if (acno != "")
            {
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                sql = "select l.Ln_GlobalAccNo,l.Ln_MemNo,l.Cust_Id,l.Ln_Type,l.Ln_LoanAmount,l.Ln_Period,l.Ln_IntRate,c.Cust_Name,l.Ln_InstallmentNo,Convert(nvarchar(10),l.Ln_LoanDate,20)Ln_LoanDate,l.Ln_Status from Loan_Master_M_Tbl l inner join Gen_SchemeMaster_P_Tbl g on l.Sch_Code=g.Sch_Code inner join Cust_Master_M_Tbl c on l.Cust_Id=c.Cust_Id where g.Sch_Type='LON' and Ln_Status is null and l.Authorised='Y' and l.Ln_GlobalAccNo = @acno";
                if (branch_id != "null" && branch_id != "")
                    sql = sql + " and l.Br_Code = @branch_id ";

                if (schemeCode != "null" && schemeCode != "")
                    sql = sql + " and l.Sch_Code = @schcode";

                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@acno", acno);
                comm.Parameters.AddWithValue("@branch_id", branch_id);
                comm.Parameters.AddWithValue("@schcode", schemeCode);
                //comm.Parameters.AddWithValue("@code",agent);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { Status = 0, error = "Account Number Does Not Exist!" });
                DataTable dTable = dSet.Tables[0];
                DataTable dt = new DataTable();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd = new SqlCommand("Loan_Calculation_Manager_Sp", connection);
                    cmd.Parameters.AddWithValue("@Accno", acno);
                    cmd.Parameters.AddWithValue("@Demanddate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@flag", null);
                    SqlDataAdapter sda = new SqlDataAdapter();
                    sda.SelectCommand = cmd;
                    sda.SelectCommand.CommandType = CommandType.StoredProcedure;
                    sda.Fill(dt);
                }
                catch
                {
                }
                //string message = "C";
                //string msg = "NC";
                responseLoanAccountNo loanac = new responseLoanAccountNo();
                loanac.ACNO = dTable.Rows[0]["Ln_GlobalAccNo"].ToString();
                loanac.Member_No = dTable.Rows[0]["Ln_MemNo"].ToString();
                loanac.CUST_NO = dTable.Rows[0]["Cust_Id"].ToString();
                loanac.Name = dTable.Rows[0]["Cust_Name"].ToString();
                loanac.LoanNo = dTable.Rows[0]["Ln_InstallmentNo"].ToString();
                loanac.LoanDate = dTable.Rows[0]["Ln_LoanDate"].ToString();
                loanac.InterestRate = dTable.Rows[0]["Ln_IntRate"].ToString();
                loanac.LoanAmount = dTable.Rows[0]["Ln_LoanAmount"].ToString();
                loanac.LoanType = dTable.Rows[0]["Ln_Type"].ToString();
                loanac.LoanPeriod = dTable.Rows[0]["Ln_Period"].ToString();
                if (dTable.Rows[0]["Ln_Status"].ToString() == "C")

                {
                    loanac.Status = "C";
                }
                else
                {
                    loanac.Status = "NC";
                }
                loanac.Receiptdetails = dt;
                return loanac;

            }
            return Json(new { Status = 0, error = "Account number cannot be empty!" });
        }

        public class getLoanAccountHolderRequest
        {
            public string account_no { get; set; }
            public DateTime demandDate { get; set; }
            public string flag { get; set; }
            public string branch_id { get; set; }
            public string sch_code { get; set; }
            //public string agent { get; set; }

        }
        public class responseLoanAccountNo
        {
            public string ACNO { get; set; }
            public string Member_No { get; set; }
            public string CUST_NO { get; set; }
            public string Name { get; set; }
            public string LoanNo { get; set; }
            public string LoanDate { get; set; }
            public string InterestRate { get; set; }
            public string LoanAmount { get; set; }
            public string LoanType { get; set; }
            public string LoanPeriod { get; set; }
            public DataTable Receiptdetails { get; set; }
            public string Status { get; set; }
        }



        //.........................................................getRDCLAccountHolder...................................................................................................

        // POST api/Account/GetLoanAccountHolder 
        [Route("getRDCLAccountHolder")]
        [HttpPost]
        public object getrdclAccountHolderAction(getRDCLAccountHolderRequest request)
        {
            string acno = request.account_no;
            DateTime ddate = request.demandDate;
            string flag = request.flag;
            //string agent = request.agent;
            string schemeCode = request.sch_code;
            string branch_id = request.branch_id;
            string sql = "";
            if (acno != "")
            {
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                sql = "select r.RDCL_GlobalAccNo,r.Cust_Id,r.RDCL_CollectionType,r.RDCL_SchemeAmount,c.Cust_Name,Convert(nvarchar(10),r.RDCL_OpeningDate,20)RDCL_OpeningDate from RDCL_Master_M_Tbl r inner join Gen_SchemeMaster_P_Tbl g on r.Sch_Code=g.Sch_Code inner join Cust_Master_M_Tbl c on r.Cust_Id=c.Cust_Id where g.Sch_Type='RDCL_t'and r.Authorised='Y' and r.RDCL_GlobalAccNo = @acno";
                if (branch_id != "null" && branch_id != "")
                    sql = sql + " and r.Br_Code = @branch_id ";

                if (schemeCode != "null" && schemeCode != "")
                    sql = sql + " and r.Sch_Code = @schcode";

                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@acno", acno);
                comm.Parameters.AddWithValue("@branch_id", branch_id);
                comm.Parameters.AddWithValue("@schcode", schemeCode);
                //comm.Parameters.AddWithValue("@code",agent);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { Status = 0, error = "Account Number Does Not Exist!" });
                DataTable dTable = dSet.Tables[0];
                DataTable dt = new DataTable();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd = new SqlCommand("Loan_Calculation_Manager_Sp", connection);
                    cmd.Parameters.AddWithValue("@Accno", acno);
                    cmd.Parameters.AddWithValue("@Demanddate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@flag", null);
                    SqlDataAdapter sda = new SqlDataAdapter();
                    sda.SelectCommand = cmd;
                    sda.SelectCommand.CommandType = CommandType.StoredProcedure;
                    sda.Fill(dt);
                }
                catch
                {
                }
                //string message = "C";
                //string msg = "NC";
                responseRDCLAccountNo RDCLac = new responseRDCLAccountNo();
                RDCLac.ACNO = dTable.Rows[0]["RDCL_GlobalAccNo"].ToString();
                //loanac.Member_No = dTable.Rows[0]["Ln_MemNo"].ToString();
                RDCLac.CUST_NO = dTable.Rows[0]["Cust_Id"].ToString();
                RDCLac.Name = dTable.Rows[0]["Cust_Name"].ToString();
                //loanac.LoanNo = dTable.Rows[0]["Ln_InstallmentNo"].ToString();
                RDCLac.LoanDate = dTable.Rows[0]["RDCL_OpeningDate"].ToString();
                //loanac.InterestRate = dTable.Rows[0]["Ln_IntRate"].ToString();
                RDCLac.LoanAmount = dTable.Rows[0]["RDCL_SchemeAmount"].ToString();
                //loanac.LoanType = dTable.Rows[0]["Ln_Type"].ToString();
                //loanac.LoanPeriod = dTable.Rows[0]["Ln_Period"].ToString();
                //if(dTable.Rows[0]["Ln_Status"].ToString() == "C")

                //{
                //    RDCLac.Status = "C";
                //}
                //else
                //{
                //    RDCLac.Status = "NC";
                //}
                RDCLac.Receiptdetails = dt;
                return RDCLac;

            }
            return Json(new { Status = 0, error = "Account number cannot be empty!" });
        }

        public class getRDCLAccountHolderRequest
        {
            public string account_no { get; set; }
            public DateTime demandDate { get; set; }
            public string flag { get; set; }
            public string branch_id { get; set; }
            public string sch_code { get; set; }
            //public string agent { get; set; }

        }
        public class responseRDCLAccountNo
        {
            public string ACNO { get; set; }
            //public string Member_No { get; set; }
            public string CUST_NO { get; set; }
            public string Name { get; set; }
            //public string LoanNo { get; set; }
            public string LoanDate { get; set; }
            //public string InterestRate { get; set; }
            public string LoanAmount { get; set; }
            //public string LoanType { get; set; }
            //public string LoanPeriod { get; set; }
            public DataTable Receiptdetails { get; set; }
            public string Status { get; set; }
        }





        //.........................................................getLoanInstallmentDetails..............................................................................................

        // POST api/Account/GetLoanInstallmentDetails
        [Route("getLoanInstallmentDetails")]
        [HttpPost]
        public object getLoanInstallmentDetails(getInstallmentRequest request)
        {
            string acno = request.account_no;
            if (acno != "")
            {
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                string sql = "select * from Loan_Master_M_Tbl where Ln_GlobalAccNo = @acno";
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@acno", acno);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { account = new { error = "Account number doesn't exist!" } });
                DataTable dTable = dSet.Tables[0];

                string sql1 = "select Sl_No,convert(varchar, Tr_Date, 105) as Tr_Date,Cash from Gen_Tran_T_Tbl where Acc_No = @acno";
                SqlCommand cmd = new SqlCommand(sql1, connection);
                cmd.Parameters.AddWithValue("@acno", acno);
                DataSet ds = new DataSet();
                SqlDataAdapter sd = new SqlDataAdapter();
                sd.SelectCommand = cmd;
                sd.Fill(ds);
                DataTable dt = ds.Tables[0];


                ResponseInstallment rins = new ResponseInstallment();
                rins.AccNo = dTable.Rows[0]["Ln_GlobalAccNo"].ToString();
                rins.InstallmentNo = dTable.Rows[0]["Ln_InstallmentNo"].ToString();
                rins.InstallmentAmt = dTable.Rows[0]["Ln_InstallmentAmount"].ToString();
                //string date = Convert.ToDateTime(dt.Rows[0]["Tr_Date"]).ToString("dd-MM-yyyy hh:mm:ss");
                //rins.TransactionDate = dt.Rows[0]["Tr_Date"].ToString();
                rins.TransactionDetails = dt;
                return rins;
            }
            return Json(new { account = new { error = "Account number cannot be empty!" } });
        }

        public class getInstallmentRequest
        {
            public string account_no { get; set; }
        }
        public class ResponseInstallment
        {
            public string AccNo { get; set; }
            public string InstallmentNo { get; set; }
            public string InstallmentAmt { get; set; }
            //public string TransactionDate { get; set; }
            public DataTable TransactionDetails { get; set; }

        }

        //..............................................................getLoanScheme...............................................................................................

        // POST api/Account/GetLoanScheme
        [Route("getLoanScheme")]
        [HttpPost]
        public object getLoanScheme()
        {

            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            string sql = "select Sch_Code,Sch_Name from Gen_SchemeMaster_P_Tbl where Sch_Type='LON'";
            SqlCommand comm = new SqlCommand(sql, connection);
            //comm.Parameters.AddWithValue("@scheme", scheme);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            if (dSet.Tables[0].Rows.Count <= 0)
                return Json(new { receipt = new { error = new { msg = "Scheme doesn't exist!" } } });
            DataTable dTable = dSet.Tables[0];
            return Json(new { Scheme = dTable }); ;

        }


        //..............................................................getRDCLScheme...............................................................................................

        // POST api/Account/GetLoanScheme
        [Route("getRDCLScheme")]
        [HttpPost]
        public object getRDCLScheme()
        {

            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            string sql = "select Sch_Code,Sch_Name from Gen_SchemeMaster_P_Tbl where Sch_Type='RDCL_T'";
            SqlCommand comm = new SqlCommand(sql, connection);
            //comm.Parameters.AddWithValue("@scheme", scheme);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            if (dSet.Tables[0].Rows.Count <= 0)
                return Json(new { receipt = new { error = new { msg = "Scheme doesn't exist!" } } });
            DataTable dTable = dSet.Tables[0];
            return Json(new { Scheme = dTable }); ;

        }


        //..............................................................getMasters..................................................................................................

        // POST api/Account/getMasters
        [Route("getMasters")]
        [HttpPost]
        public object getMastersAction(getMastersRequest request)
        {
            string category = request.CAT_ID;
            processManager pm = new processManager();
            string sql = pm.getprocessqrystring("getMasters"); //"SELECT ID,MASTER_NAME,SHORT_NAME FROM [DigiCob].[dbo].[masters] WHERE [CATEGORY]=@category";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@category", category);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            if (dTable.Rows.Count <= 0)
                return Json(new { masters = new { status = 0, msg = "Invalid category!" } });
            List<MastersList> MastersListList = new List<MastersList>();
            for (int i = 0; i < dTable.Rows.Count; i++)
            {
                MastersList obj1 = new MastersList();
                obj1.ID = dTable.Rows[i]["ID"].ToString();
                obj1.NAME = dTable.Rows[i]["MASTER_NAME"].ToString();
                obj1.VALUE = dTable.Rows[i]["SHORT_NAME"].ToString();
                MastersListList.Add(obj1);
            }
            return Json(new { masters = new { status = 1, data = MastersListList } });
        }
        class MastersList
        {
            public string ID { get; set; }
            public string NAME { get; set; }
            public string VALUE { get; set; }
        }
        public class getMastersRequest
        {
            public string CAT_ID { get; set; }
        }
        //..........................................................getMastersAll....................................................................................................

        // POST api/Account/GetMastersAll
        [Route("getMastersAll")]
        [HttpPost]
        public object getMastersAllAction()
        {
            string[] data = new string[20];
            string[] CAT_ID = new string[10] { "NTITLE", "GNDR", "MARSTATUS", "OCCU", "ACC_TYPE", "MODE_OPER", "CONSTITUTION", "ACC_CTG", "ACC_RELAT", "BRANCH_DETAILS" };
            processManager pm = new processManager();
            string sql = @"SELECT [CODE] as [ID]
      ,[CODE]
      ,[Name] as [MASTER_NAME]
      ,case when [Type_Code] ='006' then 'NTITLE'  
	   when [Type_Code] ='001' then 'GNDR'
	   when [Type_Code] ='013' then 'MARSTATUS'
	   when [Type_Code] ='011' then 'OCCU'
	   --when [Type_Code] ='' then 'ACC_TYPE' from scheme tbl
	   when [Type_Code] ='016' then 'MODE_OPER'
	   when [Type_Code] ='' then 'CONSTITUTION'
	   when [Type_Code] ='' then 'ACC_CTG'
	   when [Type_Code] ='005' then 'ACC_RELAT'
	   --when [Type_Code] ='' then 'BRANCH_DETAILS' from branch tbl
	   end
	  as [CATEGORY]
        FROM [dbo].[Gen_RefCode_M_Tbl] where [Type_Code] in ( '006', '001', '013', '011', '016', 'CONSTITUTION', 'ACC_CTG', '005' )

        UNION ALL
        select 
               [Branch_Code] as [ID]
              ,[Branch_Code] as 'CODE'
              ,[Branch_Name] as [MASTER_NAME]
	          ,'BRANCH_DETAILS' as [CATEGORY]
        from [dbo].[Gen_BranchRegistration_M_Tbl] 
        UNION ALL
        select 
               [Sch_Code] as [ID]
              ,[Sch_Code] as 'CODE'
              ,[Sch_Name]  as [MASTER_NAME]
	          ,'ACC_TYPE' as [CATEGORY]
        from [dbo].[Gen_SchemeMaster_P_Tbl] 
        where Sch_Category in ('SB','RD')";//pm.getprocessqrystring("getMastersAll"); // "select * from masters";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection conn = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, conn);
            DataSet dset = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dset);
            DataTable dTable = dset.Tables[0];
            List<MastersAllList> List_NTITLE = new List<MastersAllList>();
            List<MastersAllList> List_GNDR = new List<MastersAllList>();
            List<MastersAllList> List_MARSTATUS = new List<MastersAllList>();
            List<MastersAllList> List_OCCU = new List<MastersAllList>();
            List<MastersAllList> List_ACC_TYPE = new List<MastersAllList>();
            List<MastersAllList> List_MODE_OPER = new List<MastersAllList>();
            List<MastersAllList> List_CONSTITUTION = new List<MastersAllList>();
            List<MastersAllList> List_ACC_CTG = new List<MastersAllList>();
            List<MastersAllList> List_ACC_RELAT = new List<MastersAllList>();
            List<MastersAllList> List_BRANCH_DETAILS = new List<MastersAllList>();
            for (int i = 0; i < CAT_ID.Length; i++)
            {
                DataRow[] result = dTable.Select("CATEGORY = '" + CAT_ID[i] + "'");
                if (result.Length > 0)
                    foreach (DataRow row in result)
                    {
                        MastersAllList obj1 = new MastersAllList();
                        obj1.ID = row["ID"].ToString();
                        obj1.NAME = row["MASTER_NAME"].ToString();
                        obj1.VALUE = row["CODE"].ToString();
                        if (CAT_ID[i] == "NTITLE")
                        { List_NTITLE.Add(obj1); }
                        else if (CAT_ID[i] == "GNDR")
                        { List_GNDR.Add(obj1); }
                        else if (CAT_ID[i] == "MARSTATUS")
                        { List_MARSTATUS.Add(obj1); }
                        else if (CAT_ID[i] == "OCCU")
                        { List_OCCU.Add(obj1); }
                        else if (CAT_ID[i] == "ACC_CTG")
                        { List_ACC_CTG.Add(obj1); }
                        else if (CAT_ID[i] == "MODE_OPER")
                        { List_MODE_OPER.Add(obj1); }
                        else if (CAT_ID[i] == "CONSTITUTION")
                        { List_CONSTITUTION.Add(obj1); }
                        else if (CAT_ID[i] == "ACC_RELAT")
                        { List_ACC_RELAT.Add(obj1); }
                        else if (CAT_ID[i] == "ACC_TYPE")
                        { List_ACC_TYPE.Add(obj1); }
                        else if (CAT_ID[i] == "BRANCH_DETAILS")
                        { List_BRANCH_DETAILS.Add(obj1); }
                    }
                else
                {
                    MastersAllList obj1 = new MastersAllList();
                    obj1.ID = "1";
                    obj1.NAME = "DATA NOT AVAILABLE";
                    obj1.VALUE = "1";
                    if (CAT_ID[i] == "NTITLE")
                    { List_NTITLE.Add(obj1); }
                    else if (CAT_ID[i] == "GNDR")
                    { List_GNDR.Add(obj1); }
                    else if (CAT_ID[i] == "MARSTATUS")
                    { List_MARSTATUS.Add(obj1); }
                    else if (CAT_ID[i] == "OCCU")
                    { List_OCCU.Add(obj1); }
                    else if (CAT_ID[i] == "ACC_CTG")
                    { List_ACC_CTG.Add(obj1); }
                    else if (CAT_ID[i] == "MODE_OPER")
                    { List_MODE_OPER.Add(obj1); }
                    else if (CAT_ID[i] == "CONSTITUTION")
                    { List_CONSTITUTION.Add(obj1); }
                    else if (CAT_ID[i] == "ACC_RELAT")
                    { List_ACC_RELAT.Add(obj1); }
                    else if (CAT_ID[i] == "ACC_TYPE")
                    { List_ACC_TYPE.Add(obj1); }
                    else if (CAT_ID[i] == "BRANCH_DETAILS")
                    { List_BRANCH_DETAILS.Add(obj1); }
                }
            }
            MastersAllList_Data Data_NTITLE = new MastersAllList_Data();
            MastersAllList_Data Data_GNDR = new MastersAllList_Data();
            MastersAllList_Data Data_MARSTATUS = new MastersAllList_Data();
            MastersAllList_Data Data_OCCU = new MastersAllList_Data();
            MastersAllList_Data Data_ACC_TYPE = new MastersAllList_Data();
            MastersAllList_Data Data_MODE_OPER = new MastersAllList_Data();
            MastersAllList_Data Data_CONSTITUTION = new MastersAllList_Data();
            MastersAllList_Data Data_ACC_CTG = new MastersAllList_Data();
            MastersAllList_Data Data_ACC_RELAT = new MastersAllList_Data();
            MastersAllList_Data Data_BRANCH_DETAILS = new MastersAllList_Data();
            Data_NTITLE.data = List_NTITLE;
            Data_GNDR.data = List_GNDR;
            Data_MARSTATUS.data = List_MARSTATUS;
            Data_OCCU.data = List_OCCU;
            Data_ACC_TYPE.data = List_ACC_TYPE;
            Data_MODE_OPER.data = List_MODE_OPER;
            Data_CONSTITUTION.data = List_CONSTITUTION;
            Data_ACC_CTG.data = List_ACC_CTG;
            Data_ACC_RELAT.data = List_ACC_RELAT;
            Data_BRANCH_DETAILS.data = List_BRANCH_DETAILS;
            MastersAllList_Out _outObj = new MastersAllList_Out();
            _outObj.NTITLE = Data_NTITLE;
            _outObj.GNDR = Data_GNDR;
            _outObj.MARSTATUS = Data_MARSTATUS;
            _outObj.OCCU = Data_OCCU;
            _outObj.ACC_TYPE = Data_ACC_TYPE;
            _outObj.MODE_OPER = Data_MODE_OPER;
            _outObj.CONSTITUTION = Data_CONSTITUTION;
            _outObj.ACC_CTG = Data_ACC_CTG;
            _outObj.ACC_RELAT = Data_ACC_RELAT;
            _outObj.BRANCH_DETAILS = Data_BRANCH_DETAILS;
            return _outObj;
        }
        class MastersAllList
        {
            public string ID { get; set; }
            public string NAME { get; set; }
            public string VALUE { get; set; }
        }
        class MastersAllList_Data
        {
            public List<MastersAllList> data { get; set; }
        }
        class MastersAllList_Out
        {
            public MastersAllList_Data NTITLE { get; set; }
            public MastersAllList_Data GNDR { get; set; }
            public MastersAllList_Data MARSTATUS { get; set; }
            public MastersAllList_Data OCCU { get; set; }
            public MastersAllList_Data ACC_TYPE { get; set; }
            public MastersAllList_Data MODE_OPER { get; set; }
            public MastersAllList_Data CONSTITUTION { get; set; }
            public MastersAllList_Data ACC_CTG { get; set; }
            public MastersAllList_Data ACC_RELAT { get; set; }
            public MastersAllList_Data BRANCH_DETAILS { get; set; }
        }
        //..............................................................getMenuList.....................................................................................................

        // POST api/Account/GetMenuList
        [Route("getMenuList")]
        [HttpPost]
        public object getMenuListAction()
        {
            processManager pm = new processManager();
            string sql = pm.getprocessqrystring("getMenuList"); //"SELECT MENUID,MENUSTRING,MENUID FROM [DigiCob].[dbo].[menu_master]";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            //comm.Parameters.AddWithValue("@category"       , category);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            List<MenuList> MenuListList = new List<MenuList>();
            for (int i = 0; i < dTable.Rows.Count; i++)
            {
                MenuList obj1 = new MenuList();
                obj1.ID = dTable.Rows[i]["MENUID"].ToString();
                obj1.NAME = dTable.Rows[i]["MENUSTRING"].ToString();
                obj1.VALUE = dTable.Rows[i]["MENUID"].ToString();
                MenuListList.Add(obj1);
            }
            return Json(new { menu_list = new { status = 1, data = MenuListList } });
        }
        class MenuList
        {
            public string ID;
            public string NAME;
            public string VALUE;
        }
        //............................................................getMenuListByUserRole...................................................................................................

        // POST api/Account/GetMenuListByUserRole
        [Route("getMenuListByUserRole")]
        [HttpPost]
        public object getMenuListByUserRoleAction(getMenuListByUserRoleRequest request)
        {
            string userrole = request.USER_ROLE;
            processManager pm = new processManager();
            string sql = pm.getprocessqrystring("getMenuListByUserRole"); // "SELECT MENUID,MENUSTRING,MENUstring,TOOLTIP,LINKPAGE,MENU_LINK_ID FROM [DigiCob].[dbo].[menu_master] WHERE [USER_ROLE]=@userrole";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@userrole", userrole);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            if (dTable.Rows.Count <= 0)
                return Json(new { menu_list = new { status = 0, msg = "Given UserRole doesn't exist!" } });
            List<MenuRoleList> MenuRoleListList = new List<MenuRoleList>();
            for (int i = 0; i < dTable.Rows.Count; i++)
            {
                MenuRoleList obj1 = new MenuRoleList();
                obj1.ID = dTable.Rows[i]["MENUID"].ToString();
                obj1.NAME = dTable.Rows[i]["MENUSTRING"].ToString();
                obj1.VALUE = dTable.Rows[i]["MENUID"].ToString();
                obj1.TOOLTIP = dTable.Rows[i]["TOOLTIP"].ToString();
                obj1.LINK_PAGE = dTable.Rows[i]["LINKPAGE"].ToString();
                obj1.LINK_ID = dTable.Rows[i]["MENU_LINK_ID"].ToString();
                MenuRoleListList.Add(obj1);
            }
            return Json(new { menu_list = new { status = 1, data = MenuRoleListList } });
        }
        class MenuRoleList
        {
            public string ID;
            public string NAME;
            public string VALUE;
            public string TOOLTIP;
            public string LINK_PAGE;
            public string LINK_ID;
            //public string FA_CLASS;
        }
        public class getMenuListByUserRoleRequest
        {
            public string USER_ROLE { get; set; }
        }
        //................................................................getMenuMainList..................................................................................................

        // POST api/Account/GetMenuMainList
        [Route("getMenuMainList")]

        //...............................................................getMenuPositionList......................................................................................................

        // POST api/Account/GetMenuPositionList
        [Route("getMenuPositionList")]
        [HttpPost]
        public object getMenuPositionListAction(getMenuPositionListRequest request)
        {
            string parentid = request.PARENT_ID;
            processManager pm = new processManager();
            string sql = pm.getprocessqrystring("getMenuPositionList");// "SELECT MENUID,MENUSTRING FROM [DigiCob].[dbo].[menu_master] WHERE [PARENTID]=@parentid";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@parentid", parentid);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            if (dTable.Rows.Count <= 0)
                return Json(new { menu_pos_list = new { status = 0, msg = "Given ParentID doesn't exist!" } });
            List<ParenttMenuRoleList> ParentMenuRoleListList = new List<ParenttMenuRoleList>();
            for (int i = 0; i < dTable.Rows.Count; i++)
            {
                ParenttMenuRoleList obj1 = new ParenttMenuRoleList();
                obj1.ID = dTable.Rows[i]["MENUID"].ToString();
                obj1.NAME = dTable.Rows[i]["MENUSTRING"].ToString();
                obj1.VALUE = dTable.Rows[i]["MENUID"].ToString();
                ParentMenuRoleListList.Add(obj1);
            }
            return Json(new { menu_pos_list = new { status = 1, data = ParentMenuRoleListList } });
        }
        class ParenttMenuRoleList
        {
            public string ID;
            public string NAME;
            public string VALUE;
        }
        public class getMenuPositionListRequest
        {
            public string PARENT_ID { get; set; }
        }
        //....................................................................getMiniStatement.................................................................................................

        // POST api/Account/GetMiniStatement
        [Route("getMiniStatement")]
        [HttpPost]
        public object getMiniStatementAction(getMiniStatementRequest request)
        {
            string acno = request.account_no;
            if (acno != null)
            {
                processManager pm = new processManager();
                /* string sql = pm.getprocessqrystring("getMiniStatement");*/// "select u.ACID,u.ACC_NAME,u.BALANCE,p.PHONE_NUM  from acc_transactions u ,acc_master p where u.ACID = p.ACID and u.ACID= @acno";
                string sql = "select ac.*,cm.Cust_Name,ca.Add_Mobile from Gen_GlobalAccNo_M_Tbl ac inner join Cust_Master_M_Tbl cm on ac.Cust_Id=cm.Cust_Id inner join Cust_Address_M_Tbl ca on ac.Cust_Id=ca.Cust_Id where ac.Authorised='Y' and ac.Global_Acc_No =@acno";
                ConnectionClass cc = new ConnectionClass();
                string bal = "0";
                SqlConnection connection = cc.getConnection();
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@acno", acno);
                DataSet dset = new DataSet();
                DataSet dset1 = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dset);
                DataTable dTable = dset.Tables[0];
                if (dTable.Rows.Count <= 0)
                    return Json(new { receipt = new { error = "Invalid data!" } });
                string x = "xxxxxx" + dTable.Rows[0]["Global_Acc_No"].ToString();
                // string sql1                                           = pm.getprocessqrystring("getMiniStatementTransaction");// "select 
                string sql1 = "select * from Gen_Tran_T_Tbl where Authorised='Y' and Acc_No=@acno order by Sl_No desc";
                SqlCommand comm1 = new SqlCommand(sql1, connection);
                comm1.Parameters.AddWithValue("@acno", acno);
                da.SelectCommand = comm1;
                da.Fill(dset1);
                DataTable dt = dset1.Tables[0];

                string sql2 = "select isnull(SUM(((ISNULL(Transfer, 0) + ISNULL(Cash, 0) )* (case when Sub_TranType = 'Cr' then 1 else -1 end))),0) as Balance from Gen_Tran_T_Tbl am where am.Acc_No = @acno and Authorised = 'Y'";
                SqlCommand comm2 = new SqlCommand(sql2, connection);
                comm2.Parameters.AddWithValue("@acno", acno);
                DataSet dset2 = new DataSet();
                da.SelectCommand = comm2;
                da.Fill(dset2);
                DataTable dt1 = dset2.Tables[0];
                List<TransactionList> TransactionListList = new List<TransactionList>();
                if (dt.Rows.Count == 0)
                {
                    TransactionList obj1 = new TransactionList();
                    obj1.TXN_ID = "0";
                    obj1.TXN_DATE = "0";
                    obj1.PARTICULAR = "0";
                    obj1.DORC = "0";
                    obj1.TRAN_TYPE = "0";
                    obj1.TXN_AMOUNT = "0";
                    obj1.BALANCE = "0";
                    TransactionListList.Add(obj1);
                    goto A;
                }


                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    TransactionList obj1 = new TransactionList();
                    obj1.TXN_ID = dt.Rows[i]["Tran_No"].ToString();
                    obj1.TXN_DATE = Convert.ToDateTime(dt.Rows[i]["Tr_Date"].ToString()).ToString("dd-MM-yyyy");
                    obj1.PARTICULAR = dt.Rows[i]["Narration"].ToString();
                    obj1.DORC = dt.Rows[i]["Tran_Type"].ToString();
                    obj1.TRAN_TYPE = dt.Rows[i]["Sub_TranType"].ToString();
                    obj1.TXN_AMOUNT = dt.Rows[i]["Cash"].ToString();
                    if (obj1.TXN_AMOUNT == "0")
                    {
                        obj1.TXN_AMOUNT = dt.Rows[i]["Transfer"].ToString();
                    }
                    obj1.BALANCE = dt.Rows[i]["Balance"].ToString();
                    TransactionListList.Add(obj1);
                    if (i > 10)
                        break;
                }
                bal = dt1.Rows[0]["Balance"].ToString();
            A: var dict = new Dictionary<string, object>();
                int Acclength = x.Length;
                dict.Add("ACC_NO", "xxxxxxxx" + x.Substring((Acclength - 3), 3));
                dict.Add("NAME", dTable.Rows[0]["Cust_Name"].ToString());
                int length = dTable.Rows[0]["Add_Mobile"].ToString().Length;
                dict.Add("MOBILE", "xxxxxxx" + dTable.Rows[0]["Add_Mobile"].ToString().Substring((length - 3), 3));
                dict.Add("TRANSACTONS", TransactionListList);
                dict.Add("CURRENT_BALANCE", bal);
                return Json(new { mini_statement = new { data = dict } });
            }
            else
                return Json(new { receipt = new { error = "Not a valid account number or No transactions done!" } });
        }
        class StatementMenuRoleList
        {
            public string ACC_NO { get; set; }
            public string NAME { get; set; }
            public string MOBILE { get; set; }
        }
        class TransactionList
        {
            public string TXN_ID;
            public string TXN_DATE;
            public string PARTICULAR;
            public string DORC;
            public string TRAN_TYPE;
            public string TXN_AMOUNT;
            public string BALANCE;
        }
        public class getMiniStatementRequest
        {
            public string account_no { get; set; }
        }
        //................................................................getOperatorList...............................................................................................

        // POST api/Account/GetOperatorList
        [Route("getOperatorList")]
        [HttpPost]
        public object getOperatorListAction(getOperatorListRequest request)
        {
            processManager pm = new processManager();
            string type = request.type;
            string sql = pm.getprocessqrystring("getOperatorList"); //"SELECT * FROM [DigiCob].[dbo].[mobile_operator_master] WHERE [TYPE]=@type";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@type", type);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            if (dTable.Rows.Count <= 0)
                return Json(new { status = "0", msg = "No circles found!" });
            List<OperatorList> OperatorListList = new List<OperatorList>();
            for (int i = 0; i < dTable.Rows.Count; i++)
            {
                OperatorList obj1 = new OperatorList();
                obj1.opr_id = dTable.Rows[i]["OPR_ID"].ToString();
                obj1.opr_name = dTable.Rows[i]["OPR_NAME"].ToString();
                obj1.type = dTable.Rows[i]["TYPE"].ToString();
                obj1.id = dTable.Rows[i]["ID"].ToString();
                OperatorListList.Add(obj1);
            }
            return Json(new { status = 1, data = OperatorListList });
        }
        class OperatorList
        {
            public string opr_id;
            public string opr_name;
            public string type;
            public string id;
        }
        public class getOperatorListRequest
        {
            public string type { get; set; }
        }
        //..........................................................getRechargeList...................................................................................................

        // POST api/Account/GetRechargeList
        [Route("getRechargeList")]
        //[HttpPost]
        //public object getRechargeListAction(getRechargeListRequest request)
        //{

        //}
        //public class getRechargeListRequest
        //{
        //    public string {}
        //}

        //..........................................................getRechargeStatus.................................................................................................

        // POST api/Account/GetRechargeStatus
        [Route("getRechargeStatus")]
        [HttpPost]
        public object getRechargeStatusAction(getRechargeStatusRequest request)
        {
            string[] data = new string[100];
            string user_txn_id = request.user_txn_id;
            if (string.IsNullOrEmpty(user_txn_id))
                return Json(new { status = 0, msg = "Please provide a transaction ID" });
            var requestt = (HttpWebRequest)WebRequest.Create("http://2.ponnusonline.com/webApi/rechargeStatus.php?uid=616e76696e&pin=8ca06014476a17d500265f1bcef22e39&txid=" + user_txn_id + "");
            var response = (HttpWebResponse)requestt.GetResponse();
            var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
            if (responseString.Length > 27)
            {
                data = responseString.Split(',');
                return Json(new { status = 1, msg = data[2] });
            }
            data = responseString.Split(',');
            return Json(new { status = 1, msg = data[1] });
        }
        public class getRechargeStatusRequest
        {
            public string user_txn_id { get; set; }
        }
        //............................................................getStateList...................................................................................................

        // POST api/Account/GetStateList
        [Route("getStateList")]
        [HttpPost]
        public object getStateListAction(getStateListRequest request)
        {
            processManager pm = new processManager();
            string COUNTRY_ID = request.COUNTRY_ID;
            string sql = pm.getprocessqrystring("getStateList"); //"SELECT ID,STATE_NAME,STATE_ID FROM [DigiCob].[dbo].[state_master] WHERE [COUNTRY_ID]=@COUNTRY_ID";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@COUNTRY_ID", COUNTRY_ID);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            if (dTable.Rows.Count <= 0)
                return Json(new { state_list = new { status = 0, msg = "Given CountryID doesn't exist!" } });
            List<StateList> StateListList = new List<StateList>();
            for (int i = 0; i < dTable.Rows.Count; i++)
            {
                StateList obj1 = new StateList();
                obj1.ID = dTable.Rows[i]["ID"].ToString();
                obj1.NAME = dTable.Rows[i]["STATE_NAME"].ToString();
                obj1.VALUE = dTable.Rows[i]["STATE_ID"].ToString();
                StateListList.Add(obj1);
            }
            return Json(new { state_list = new { status = 1, data = StateListList } });
        }
        class StateList
        {
            public string ID;
            public string NAME;
            public string VALUE;
        }
        public class getStateListRequest
        {
            public string COUNTRY_ID { get; set; }
        }
        //.......................................................getSubMenuList....................................................................................................

        // POST api/Account/GetSubMenuList
        [Route("getSubMenuList")]
        [HttpPost]
        public object getSubMenuListAction(getSubMenuListRequest request)
        {
            processManager pm = new processManager();
            string PARENT_MENU = request.PARENT_MENU;
            string sql = pm.getprocessqrystring("getSubMenuList");// "SELECT MENUID,MENUSTRING,MENUstring,TOOLTIP,LINKPAGE,MENU_LINK_ID FROM [DigiCob].[dbo].[menu_master] WHERE [PARENTID]=@PARENT_MENU";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@PARENT_MENU", PARENT_MENU);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];
            if (dTable.Rows.Count <= 0)
                return Json(new { menu_list = new { status = 0, msg = "Given ParentID doesn't exist!" } });
            List<ParentMenuRoleList> ParentMenuRoleListList = new List<ParentMenuRoleList>();
            for (int i = 0; i < dTable.Rows.Count; i++)
            {
                ParentMenuRoleList obj1 = new ParentMenuRoleList();
                obj1.ID = dTable.Rows[i]["MENUID"].ToString();
                obj1.NAME = dTable.Rows[i]["MENUSTRING"].ToString();
                obj1.VALUE = dTable.Rows[i]["MENUID"].ToString();
                obj1.TOOLTIP = dTable.Rows[i]["TOOLTIP"].ToString();
                obj1.LINK_PAGE = dTable.Rows[i]["LINKPAGE"].ToString();
                obj1.LINK_ID = dTable.Rows[i]["MENU_LINK_ID"].ToString();
                ParentMenuRoleListList.Add(obj1);
            }

            return Json(new { menu_list = new { status = 1, data = ParentMenuRoleListList } });
        }
        class ParentMenuRoleList
        {
            public string ID;
            public string NAME;
            public string VALUE;
            public string TOOLTIP;
            public string LINK_PAGE;
            public string LINK_ID;
        }
        public class getSubMenuListRequest
        {
            public string PARENT_MENU { get; set; }
        }
        //.....................................................getTransactionDetails...........................................................................................

        // POST api/Account/GetTransactionDetails
        [Route("getTransactionDetails")]
        [HttpPost]
        public object getTransactionDetailsAction(getTransactionDetailsRequest request)
        {
            string id = request.transaction_id;
            if (string.IsNullOrEmpty(id))
                return Json(new { account = new { error = "Provide ID!" } });
            processManager pm = new processManager();
            //string sql = pm.getprocessqrystring("getTransactionDetails"); // "SELECT * FROM [DigiCob].[dbo].[acc_transactions]  where [TRAN_ID]=@id ";
            string sql = "select * from Gen_Tran_T_Tbl where Tran_No=@id";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand comm = new SqlCommand(sql, connection);
            comm.Parameters.AddWithValue("@id", id);
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable tb = dSet.Tables[0];
            if (tb.Rows.Count <= 0)
                return Json(new { account = new { error = "Invalid ID!" } });
            else
                return Json(new { account = new { data = tb } });
            //DataTable dTable = dSet.Tables[0];
            //var Accountdict = new Dictionary<string, string>();
            //Accountdict.Add("ID", dTable.Rows[0]["ID"].ToString());
            //Accountdict.Add("TRAN_ID", dTable.Rows[0]["TRAN_ID"].ToString());
            //Accountdict.Add("TRAN_DATE", dTable.Rows[0]["CUST_ID"].ToString());
            //Accountdict.Add("PART_TRAN_SRL_NUM", dTable.Rows[0]["PART_TRAN_SRL_NUM"].ToString());
            //Accountdict.Add("DEL_FLG", dTable.Rows[0]["DEL_FLG"].ToString());
            //Accountdict.Add("TXN_CODE", dTable.Rows[0]["TXN_CODE"].ToString());
            //Accountdict.Add("TXN_REJ_CODE", dTable.Rows[0]["TXN_REJ_CODE"].ToString());
            //Accountdict.Add("TRAN_TYPE", dTable.Rows[0]["TRAN_TYPE"].ToString());
            //Accountdict.Add("PART_TRAN_TYPE", dTable.Rows[0]["PART_TRAN_TYPE"].ToString());
            //Accountdict.Add("GL_SUB_HEAD_CODE", dTable.Rows[0]["GL_SUB_HEAD_CODE"].ToString());
            //Accountdict.Add("ACID", dTable.Rows[0]["ACID"].ToString());
            //Accountdict.Add("VALUE_DATE", dTable.Rows[0]["VALUE_DATE"].ToString());
            //Accountdict.Add("TRAN_AMT", dTable.Rows[0]["TRAN_AMT"].ToString());
            //Accountdict.Add("TRAN_PARTICULAR", dTable.Rows[0]["TRAN_PARTICULAR"].ToString());
            //Accountdict.Add("BALANCE", dTable.Rows[0]["BALANCE"].ToString());
            //Accountdict.Add("ENTRY_USER_ID", dTable.Rows[0]["ENTRY_USER_ID"].ToString());
            //Accountdict.Add("VFD_USER_ID", dTable.Rows[0]["VFD_USER_ID"].ToString());
            //Accountdict.Add("ENTRY_DATE", dTable.Rows[0]["ENTRY_DATE"].ToString());
            //Accountdict.Add("VFD_DATE", dTable.Rows[0]["VFD_DATE"].ToString());
            //Accountdict.Add("REF_NUM", dTable.Rows[0]["REF_NUM"].ToString());
            //Accountdict.Add("INSTRMNT_TYPE", dTable.Rows[0]["INSTRMNT_TYPE"].ToSt ring());
            //Accountdict.Add("INSTRMNT_DATE", dTable.Rows[0]["INSTRMNT_DATE"].ToString());
            //Accountdict.Add("INSTRMNT_NUM", dTable.Rows[0]["INSTRMNT_NUM"].ToString());
            //Accountdict.Add("INSTRMNT_ALPHA", dTable.Rows[0]["INSTRMNT_ALPHA"].ToString());
            //Accountdict.Add("TRAN_RMKS", dTable.Rows[0]["TRAN_RMKS"].ToString());
            //Accountdict.Add("CUST_ID", dTable.Rows[0]["CUST_ID"].ToString());
            //Accountdict.Add("BR_CODE", dTable.Rows[0]["BR_CODE"].ToString());
            //Accountdict.Add("TRAN_CRNCY_CODE", dTable.Rows[0]["TRAN_CRNCY_CODE"].ToString());
            //Accountdict.Add("SOL_ID", dTable.Rows[0]["SOL_ID"].ToString());
            //Accountdict.Add("BANK_CODE", dTable.Rows[0]["BANK_CODE"].ToString());
            //Accountdict.Add("ACC_TYPE", dTable.Rows[0]["ACC_TYPE"].ToString());
            //Accountdict.Add("ACNO", dTable.Rows[0]["ACNO"].ToString());
            //Accountdict.Add("TXN_ORIGIN", dTable.Rows[0]["TXN_ORIGIN"].ToString());
            //Accountdict.Add("INTFLAG", dTable.Rows[0]["INTFLAG"].ToString());
            //Accountdict.Add("ORG_TRAN_ID", dTable.Rows[0]["ORG_TRAN_ID"].ToString());
            //Accountdict.Add("WLT_TRAN_ID", dTable.Rows[0]["WLT_TRAN_ID"].ToString());
            //Accountdict.Add("REMARKS", dTable.Rows[0]["REMARKS"].ToString());
            //Accountdict.Add("VOUCHER_NO", dTable.Rows[0]["VOUCHER_NO"].ToString());
            //Accountdict.Add("BR_VOUCHER_NO", dTable.Rows[0]["BR_VOUCHER_NO"].ToString());
            //Accountdict.Add("TRN_MODE", dTable.Rows[0]["TRN_MODE"].ToString());
            //Accountdict.Add("CHQ_DD_NO", dTable.Rows[0]["CHQ_DD_NO"].ToString());
            //Accountdict.Add("CHQ_DD_DATE", dTable.Rows[0]["CHQ_DD_DATE"].ToString());
            //Accountdict.Add("ACC_NAME", dTable.Rows[0]["ACC_NAME"].ToString());
            //var jsonAccountstring = JsonConvert.SerializeObject(Accountdict);
            //JObject jsonAccountObject = JObject.Parse(jsonAccountstring);
            //var Datadict = new Dictionary<string, JObject>();
            //Datadict.Add("data", jsonAccountObject);
            //var jsonDatastring = JsonConvert.SerializeObject(Datadict);
            //JObject jsonDataObject = JObject.Parse(jsonDatastring);
            //var MainAccountdict = new Dictionary<string, JObject>();
            //MainAccountdict.Add("details", jsonDataObject);
            //var jsonMainObjectstring = JsonConvert.SerializeObject(MainAccountdict);
            //JObject jsonMainAccountObject = JObject.Parse(jsonMainObjectstring);
            //return jsonMainAccountObject;
        }
        public class getTransactionDetailsRequest
        {
            public string transaction_id { get; set; }
        }
        //..........................................................newCustomer.....................................................................................................

        // POST api/Account/NewCustomer
        [Route("newCustomer")]
        [HttpPost]
        public object newCustomerAction(newCustomerRequest request)
        {
            string TITLE = request.TITLE;
            string FIRSTNAME = request.FIRSTNAME;
            string MIDDLENAME = request.MIDDLENAME;
            string LASTNAME = request.LASTNAME;
            string GENDER = request.GENDER;
            string MOTHERS_NAME = request.MOTHERS_NAME;
            DateTime DOB = request.DOB;
            string AADHAR = request.AADHAR;
            string PANNO = request.PANNO;
            string OCCUPATION = request.OCCUPATION;
            string NATIONALITY = request.NATIONALITY;
            string RELIGION = request.RELIGION;
            string CASTE = request.CASTE;
            string MARITAL_STATUS = request.MARITAL_STATUS;
            string EMAIL_ID = request.EMAIL_ID;
            string MOBILE_NO = request.MOBILE_NO;
            string CONTACT_NO = request.CONTACT_NO;
            string CORRES_CAREOF = request.CORRES_CAREOF;
            string CORRES_LANDMARK = request.CORRES_LANDMARK;
            string CORRES_COUNTRY = request.CORRES_COUNTRY;
            string CORRES_STATE = request.CORRES_STATE;
            string CORRES_DISTRICT = request.CORRES_DISTRICT;
            string CORRES_CITY = request.CORRES_CITY;
            string CORRES_PIN = request.CORRES_PIN;
            string CORRES_SAME_AS_PERM = request.CORRES_SAME_AS_PERM;
            string PERM_CAREOF = request.PERM_CAREOF;
            string PERM_LANDMARK = request.PERM_LANDMARK;
            string PERM_COUNTRY = request.PERM_COUNTRY;
            string PERM_STATE = request.PERM_STATE;
            string PERM_DISTRICT = request.PERM_DISTRICT;
            string PERM_CITY = request.PERM_CITY;
            string PERM_PIN = request.PERM_PIN;
            string IS_ID_PROOF_SUBMITTED = request.IS_ID_PROOF_SUBMITTED;
            string IDENTITY_PROOF_NO = request.IDENTITY_PROOF_NO;
            string IDENTITY_PROOF_ISSUED_BY = request.IDENTITY_PROOF_ISSUED_BY;
            DateTime IDENTITY_PROOF_ISSUE_DATE = request.IDENTITY_PROOF_ISSUE_DATE;
            string DOB_PROOF = request.DOB_PROOF;
            string DOB_PROOF_NO = request.DOB_PROOF_NO;
            string DOB_PROOF_ISSUED_BY = request.DOB_PROOF_ISSUED_BY;
            DateTime DOB_PROOF_ISSUE_DATE = request.DOB_PROOF_ISSUE_DATE;
            string ADDRESS_PROOF_NO = request.ADDRESS_PROOF_NO;
            string ADDRESS_PROOF_ISSUED_BY = request.ADDRESS_PROOF_ISSUED_BY;
            DateTime ADDRESS_PROOF_ISSUE_DATE = request.ADDRESS_PROOF_ISSUE_DATE;
            string BRANCH_CODE = request.BRANCH_CODE;
            string PRODUCT_CODE = request.PRODUCT_CODE;
            string CONSTITUTION = request.CONSTITUTION;
            string CATEGORY = request.CATEGORY;
            string EMP_ID = request.EMP_ID;
            string INTRO_NAME = request.INTRO_NAME;
            string INTRO_TYPE = request.INTRO_TYPE;
            string INTRO_ADDR = request.INTRO_ADDR;
            string INTRO_REFDETAIL = request.INTRO_REFDETAIL;
            string INTRO_MOBILE_NO = request.INTRO_MOBILE_NO;
            string INTRO_CONTACT_NO = request.INTRO_CONTACT_NO;
            string BRANCHNAME = request.BRANCHNAME;
            string CREATED_BY = request.CREATED_BY;
            int STD_CODE = request.STD_CODE;
            int LANDLINE_NO = request.LANDLINE_NO;
            string ACCOUNTTYPE = request.ACCOUNTTYPE;
            string MACID = request.MACID;
            string AGENT = request.AGENT;
            string Refid = "";
            string CORRES_BUILDING = request.CORRES_BUILDING;
            string PERM_BUILDING = request.PERM_BUILDING;
            string PERM_STREET = request.PERM_STREET;
            string IDENTITY_PROOF = request.IDENTITY_PROOF;
            string IDENTITY_PROOF_DATA = request.IDENTITY_PROOF_DATA;
            string IS_DOB_SUBMITTED = request.IS_DOB_SUBMITTED;
            string DOB_PROOF_DATA = request.DOB_PROOF_DATA;
            string IS_ADDR_PROOF_SUBMITTED = request.IS_ADDR_PROOF_SUBMITTED;
            string ADDRESS_PROOF = request.ADDRESS_PROOF;
            string ADDRESS_PROOF_DATA = request.ADDRESS_PROOF_DATA;
            string PHOTOGRAPH_SUBMITTED = request.PHOTOGRAPH_SUBMITTED;
            string PHOTOGRAPH_DATA = request.PHOTOGRAPH_DATA;
            string SIGNATURE_SUBMITTED = request.SIGNATURE_SUBMITTED;
            string SIGNATURE_DATA = request.SIGNATURE_DATA;
            string BIOMETRIC_SUBMITTED = request.BIOMETRIC_SUBMITTED;
            string BIOMETRIC_DATA = request.BIOMETRIC_DATA;
            string MODE_OF_OPERATION = request.MODE_OF_OPERATION;
            string ACC_OP_BAL = request.ACC_OP_BAL;
            string NOM_NAME = request.NOMINEE_ADDRESS;
            string NOM_ADDR = request.NOMINEE_ADDRESS;
            string NOM_REL = request.NOMINEE_RELATION;
            string REMARKS = request.REMARKS;
            string CORRES_ADDRESS1 = request.CORRES_ADDRESS1;
            string CORRES_ADDRESS2 = request.CORRES_ADDRESS2;
            string PERM_ADDRESS1 = request.PERM_ADDRESS1;
            string PERM_ADDRESS2 = request.PERM_ADDRESS2;
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            if (CORRES_SAME_AS_PERM != null)
            {
                PERM_CAREOF = CORRES_CAREOF;
                PERM_LANDMARK = CORRES_LANDMARK;
                PERM_COUNTRY = CORRES_COUNTRY;
                PERM_STATE = CORRES_STATE;
                PERM_DISTRICT = CORRES_DISTRICT;
                PERM_CITY = CORRES_CITY;
                PERM_PIN = CORRES_PIN;
            }
            if (IS_ADDR_PROOF_SUBMITTED != "")
            {
            }
            if (IS_DOB_SUBMITTED != "")
            {
            }
            if (PHOTOGRAPH_SUBMITTED != "")
            {
            }
            if (SIGNATURE_SUBMITTED != "")
            {
            }
            if (BIOMETRIC_SUBMITTED != "")
            {
            }
            var dic = new Dictionary<string, object>();
            dic.Add("EMAIL", EMAIL_ID);
            dic.Add("MOBILE", MOBILE_NO);
            dic.Add("NAME", FIRSTNAME + MIDDLENAME + LASTNAME);
            dic.Add("DOB", DOB);
            dic.Add("ID_YES", IS_ID_PROOF_SUBMITTED);
            dic.Add("ID_NO", IDENTITY_PROOF_NO);
            dic.Add("ID_ISSUE_DATE", IDENTITY_PROOF_ISSUE_DATE);
            dic.Add("ADDR_NO", ADDRESS_PROOF_NO);
            dic.Add("ADDR_ISSUE_DATE", ADDRESS_PROOF_ISSUE_DATE);
            dic.Add("BIRTH_NO", DOB_PROOF_NO);
            dic.Add("BIRTH_TYPE", DOB_PROOF);
            dic.Add("BIRTH_ISSUE_DATE", DOB_PROOF_ISSUE_DATE);
            dic.Add("ADDR_YES", IS_ADDR_PROOF_SUBMITTED);
            dic.Add("BIRTH_YES", IS_DOB_SUBMITTED);
            dic.Add("PERM_ADDR1", PERM_BUILDING);
            dic.Add("PERM_ADDR2", PERM_STREET);
            dic.Add("ADDR_TYPE", ADDRESS_PROOF);
            dic.Add("ID_TYPE", IDENTITY_PROOF);
            processManager pm = new processManager();
            login_manager lm = new login_manager();
            int Duplicate = lm.CheckDuplicate(dic);
            switch (Duplicate)
            {
                case 1:
                    return Json(new { status = "0", msg = "E-mail already exist!" });
                case 2:
                    return Json(new { status = "0", msg = "Mobile number already exist!" });
                case 3:
                    return Json(new { status = "0", msg = "Customer already exist!" });
                case 4:
                    return Json(new { status = "0", msg = "ID proof document duplication!" });
                case 5:
                    return Json(new { status = "0", msg = "Address proof document duplication!" });
                case 6:
                    return Json(new { status = "0", msg = "Birth proof Document duplication!" });
                default:
                    break;
            }
            string sql = /*pm.getprocessqrystring("NewCustomer");*/ "INSERT INTO customer_master(TITLE, FIRSTNAME, MIDDLENAME, LASTNAME, GENDER, MOTHERS_NAME, DOB, AADHAR, PANNO, OCCUPATION, NATIONALITY, RELIGION, CASTE, MARITAL_STATUS, EMAIL_ID, MOBILE_NO,CONTACT_NO, CORRES_CAREOF,CORRES_LANDMARK,CORRES_COUNTRY,CORRES_STATE,CORRES_DISTRICT,CORRES_CITY,CORRES_PIN,CORRES_SAME_AS_PERM,PERM_CAREOF,PERM_LANDMARK,PERM_COUNTRY,PERM_STATE,PERM_DISTRICT,PERM_CITY,PERM_PIN,IDENTITY_PROOF_NO,IDENTITY_PROOF_ISSUED_BY,IDENTITY_PROOF_ISSUE_DATE,DOB_PROOF,DOB_PROOF_NO,DOB_PROOF_ISSUED_BY,DOB_PROOF_ISSUE_DATE,ADDRESS_PROOF_NO,ADDRESS_PROOF_ISSUED_BY,ADDRESS_PROOF_ISSUE_DATE,BRANCH_CODE,PRODUCT_CODE,CONSTITUTION,CATEGORY,EMP_ID,INTRO_NAME,INTRO_TYPE,INTRO_ADDR,INTRO_REFDETAIL,INTRO_MOBILE_NO,INTRO_CONTACT_NO,BRANCHNAME,CREATED_BY,MACID,CBS_STATUS,AGENT_ID,ACCOUNTTYPE)  VALUES (@TITLE, @FIRSTNAME, @MIDDLENAME, @LASTNAME, @GENDER, @MOTHERS_NAME, @DOB, @AADHAR, @PANNO, @OCCUPATION, @NATIONALITY, @RELIGION, @CASTE, @MARITAL_STATUS, @EMAIL_ID, @MOBILE_NO, @CONTACT_NO, @CORRES_CAREOF,@CORRES_LANDMARK,@CORRES_COUNTRY,@CORRES_STATE,@CORRES_DISTRICT,@CORRES_CITY,@CORRES_PIN,@CORRES_SAME_AS_PERM,@PERM_CAREOF,@PERM_LANDMARK,@PERM_COUNTRY,@PERM_STATE,@PERM_DISTRICT,@PERM_CITY,@PERM_PIN,@IDENTITY_PROOF_NO,@IDENTITY_PROOF_ISSUED_BY,@IDENTITY_PROOF_ISSUE_DATE,@DOB_PROOF,@DOB_PROOF_NO,@DOB_PROOF_ISSUED_BY,@DOB_PROOF_ISSUE_DATE,@ADDRESS_PROOF_NO,@ADDRESS_PROOF_ISSUED_BY,@ADDRESS_PROOF_ISSUE_DATE,@BRANCH_CODE,@PRODUCT_CODE,@CONSTITUTION,@CATEGORY,@EMP_ID,@INTRO_NAME,@INTRO_TYPE,@INTRO_ADDR,@INTRO_REFDETAIL,@INTRO_MOBILE_NO,@INTRO_CONTACT_NO,@BRANCHNAME,@CREATED_BY,@MACID,@CBS_STATUS,@AGENT_ID,@ACCOUNTTYPE)";
            //string sql = "INSERT INTO Cust_Address_M_Tbl (Add_Address,Add_Pincode,Add_PhoneNumber,Add_Mobile,Add_Email) VALUES (@address,@pincode,@phone,@contactno,@email)";
            SqlCommand comm = new SqlCommand(sql, connection);
            //comm.Parameters.AddWithValue("@address", CORRES_CAREOF + "," + CORRES_BUILDING + "," + CORRES_LANDMARK + "," + CORRES_CITY + "," + CORRES_DISTRICT + "," + CORRES_STATE + "," + CORRES_COUNTRY);
            connection.Open();
            comm.Parameters.AddWithValue("@MOBILE_NO", MOBILE_NO);
            comm.Parameters.AddWithValue("@CONTACT_NO", CONTACT_NO);
            comm.Parameters.AddWithValue("@EMAIL_ID", EMAIL_ID);
            comm.Parameters.AddWithValue("@TITLE", TITLE);
            comm.Parameters.AddWithValue("@FIRSTNAME", FIRSTNAME);
            comm.Parameters.AddWithValue("@MIDDLENAME", MIDDLENAME);
            comm.Parameters.AddWithValue("@LASTNAME", LASTNAME);
            comm.Parameters.AddWithValue("@GENDER", GENDER);
            comm.Parameters.AddWithValue("@MOTHERS_NAME", MOTHERS_NAME);
            comm.Parameters.AddWithValue("@DOB", DOB);
            comm.Parameters.AddWithValue("@AADHAR", AADHAR);
            comm.Parameters.AddWithValue("@PANNO", PANNO);
            comm.Parameters.AddWithValue("@OCCUPATION", OCCUPATION);
            comm.Parameters.AddWithValue("@NATIONALITY", NATIONALITY);
            comm.Parameters.AddWithValue("@RELIGION", RELIGION);
            comm.Parameters.AddWithValue("@CASTE", CASTE);
            comm.Parameters.AddWithValue("@MARITAL_STATUS", MARITAL_STATUS);
            comm.Parameters.AddWithValue("@CORRES_CAREOF", CORRES_CAREOF);
            comm.Parameters.AddWithValue("@CORRES_LANDMARK", CORRES_LANDMARK);
            comm.Parameters.AddWithValue("@CORRES_COUNTRY", CORRES_COUNTRY);
            comm.Parameters.AddWithValue("@CORRES_STATE", CORRES_STATE);
            comm.Parameters.AddWithValue("@CORRES_DISTRICT", CORRES_DISTRICT);
            comm.Parameters.AddWithValue("@CORRES_CITY", CORRES_CITY);
            comm.Parameters.AddWithValue("@CORRES_PIN", CORRES_PIN);
            comm.Parameters.AddWithValue("@CORRES_SAME_AS_PERM", CORRES_SAME_AS_PERM);
            comm.Parameters.AddWithValue("@PERM_CAREOF", PERM_CAREOF);
            comm.Parameters.AddWithValue("@PERM_LANDMARK", PERM_LANDMARK);
            comm.Parameters.AddWithValue("@PERM_COUNTRY", PERM_COUNTRY);
            comm.Parameters.AddWithValue("@PERM_STATE", PERM_STATE);
            comm.Parameters.AddWithValue("@PERM_DISTRICT", PERM_DISTRICT);
            comm.Parameters.AddWithValue("@PERM_CITY", PERM_CITY);
            comm.Parameters.AddWithValue("@PERM_PIN", PERM_PIN);
            comm.Parameters.AddWithValue("@IDENTITY_PROOF_NO", IDENTITY_PROOF_NO);
            comm.Parameters.AddWithValue("@IDENTITY_PROOF_ISSUED_BY", IDENTITY_PROOF_ISSUED_BY);
            comm.Parameters.AddWithValue("@IDENTITY_PROOF_ISSUE_DATE", IDENTITY_PROOF_ISSUE_DATE);
            comm.Parameters.AddWithValue("@DOB_PROOF", DOB_PROOF);
            comm.Parameters.AddWithValue("@DOB_PROOF_NO", DOB_PROOF_NO);
            comm.Parameters.AddWithValue("@DOB_PROOF_ISSUED_BY", DOB_PROOF_ISSUED_BY);
            comm.Parameters.AddWithValue("@DOB_PROOF_ISSUE_DATE", DOB_PROOF_ISSUE_DATE);
            comm.Parameters.AddWithValue("@ADDRESS_PROOF_NO", ADDRESS_PROOF_NO);
            comm.Parameters.AddWithValue("@ADDRESS_PROOF_ISSUED_BY", ADDRESS_PROOF_ISSUED_BY);
            comm.Parameters.AddWithValue("@ADDRESS_PROOF_ISSUE_DATE", ADDRESS_PROOF_ISSUE_DATE);
            comm.Parameters.AddWithValue("@BRANCH_CODE", BRANCH_CODE);
            comm.Parameters.AddWithValue("@PRODUCT_CODE", PRODUCT_CODE);
            comm.Parameters.AddWithValue("@CONSTITUTION", CONSTITUTION);
            comm.Parameters.AddWithValue("@CATEGORY", CATEGORY);
            comm.Parameters.AddWithValue("@EMP_ID", EMP_ID);
            comm.Parameters.AddWithValue("@INTRO_NAME", INTRO_NAME);
            comm.Parameters.AddWithValue("@INTRO_TYPE", INTRO_TYPE);
            comm.Parameters.AddWithValue("@INTRO_ADDR", INTRO_ADDR);
            comm.Parameters.AddWithValue("@INTRO_REFDETAIL", INTRO_REFDETAIL);
            comm.Parameters.AddWithValue("@INTRO_MOBILE_NO", INTRO_MOBILE_NO);
            comm.Parameters.AddWithValue("@INTRO_CONTACT_NO", INTRO_CONTACT_NO);
            comm.Parameters.AddWithValue("@BRANCHNAME", BRANCHNAME);
            comm.Parameters.AddWithValue("@CREATED_BY", CREATED_BY);
            comm.Parameters.AddWithValue("@MACID", MACID);
            comm.Parameters.AddWithValue("@CBS_STATUS", "PENDING");
            comm.Parameters.AddWithValue("@AGENT_ID", AGENT);
            comm.Parameters.AddWithValue("@ACCOUNTTYPE", ACCOUNTTYPE);
            comm.Parameters.AddWithValue("@CORRES_BUILDING", CORRES_BUILDING);
            //comm.Parameters.AddWithValue("@CORRES_STREET"                   , CORRES_STREET                   );
            //comm.Parameters.AddWithValue("@PERM_BUILDING"                   , PERM_BUILDING                   );
            //comm.Parameters.AddWithValue("@PERM_STREET"                     , PERM_STREET                     );
            //comm.Parameters.AddWithValue("@STD_CODE"                        , STD_CODE                        );
            //comm.Parameters.AddWithValue("@CORRES_IS_ID_PROOF_SUBMITTEDCITY", CORRES_IS_ID_PROOF_SUBMITTEDCITY);
            //comm.Parameters.AddWithValue("@IDENTITY_PROOF"                  , IDENTITY_PROOF                  );
            //comm.Parameters.AddWithValue("@LANDLINE_NO"                     , LANDLINE_NO                     );
            //comm.Parameters.AddWithValue("@IDENTITY_PROOF_DATA"             , IDENTITY_PROOF_DATA             );
            //comm.Parameters.AddWithValue("@IS_DOB_SUBMITTED"                , IS_DOB_SUBMITTED                );
            //comm.Parameters.AddWithValue("@DOB_PROOF_DATA"                  , DOB_PROOF_DATA                  );
            //comm.Parameters.AddWithValue("@IS_ADDR_PROOF_SUBMITTED"         , IS_ADDR_PROOF_SUBMITTED         );
            //comm.Parameters.AddWithValue("@ADDRESS_PROOF"                   , ADDRESS_PROOF                   );
            //comm.Parameters.AddWithValue("@ADDRESS_PROOF_DATA"              , ADDRESS_PROOF_DATA              );
            //comm.Parameters.AddWithValue("@PHOTOGRAPH_SUBMITTED"            , PHOTOGRAPH_SUBMITTED            );
            //comm.Parameters.AddWithValue("@PHOTOGRAPH_DATA"                 , PHOTOGRAPH_DATA                 );
            //comm.Parameters.AddWithValue("@SIGNATURE_SUBMITTED"             , SIGNATURE_SUBMITTED             );
            //comm.Parameters.AddWithValue("@SIGNATURE_DATA"                  , SIGNATURE_DATA                  );
            //comm.Parameters.AddWithValue("@MODE_OF_OPERATION"               , MODE_OF_OPERATION               );
            //comm.Parameters.AddWithValue("@ACC_OP_BAL"                      , ACC_OP_BAL                      );
            //comm.Parameters.AddWithValue("@NOM_NAME"                        , NOM_NAME                        );
            //comm.Parameters.AddWithValue("@NOM_ADDR"                        , NOM_ADDR                        );
            //comm.Parameters.AddWithValue("@NOM_REL"                         , NOM_REL                         );
            //comm.Parameters.AddWithValue("@BIOMETRIC_SUBMITTED"             , BIOMETRIC_SUBMITTED             );
            //comm.Parameters.AddWithValue("@BIOMETRIC_DATA"                  , BIOMETRIC_DATA                  );
            if (comm.ExecuteNonQuery() > 0)
            {
                string sql2 = "select top 1 ID,FIRSTNAME,MIDDLENAME,LASTNAME,CBS_STATUS from customer_master order by ID desc";
                SqlCommand comd = new SqlCommand(sql2, connection);
                comd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = comd;
                da.Fill(ds);
                DataTable dTable = ds.Tables[0];
                Refid = "REFC000" + dTable.Rows[0]["ID"].ToString();
                string name = dTable.Rows[0]["FIRSTNAME"].ToString() + " " + dTable.Rows[0]["MIDDLENAME"].ToString() + " " + dTable.Rows[0]["LASTNAME"].ToString();
                string status = dTable.Rows[0]["CBS_STATUS"].ToString();
                string sql1 = "update customer_master set REFNO=@refno where ID=@id";
                SqlCommand com = new SqlCommand(sql1, connection);
                com.Parameters.AddWithValue("@refno", Refid);
                com.Parameters.AddWithValue("@id", dTable.Rows[0]["ID"].ToString());
                com.ExecuteNonQuery();
                string sql3 = "INSERT INTO  (REF_NO,PROOF_OF_IDENTITY_DATA,PROOF_OF_ADDRESS_DATA,DOB_PROOF_DATA,SIGNATURE_DATA,PHOTOGRAPH_DATA,FINGER_PRINT_DATA,IS_ACTIVE,ID_FORMAT,ADDR_FORMAT,DOB_FORMAT,SIGN_FORMAT,PHOTO_FORMAT,FINGER_PRINT_FORMAT) VALUES(@REF_NO,@PROOF_OF_IDENTITY_DATA,@PROOF_OF_ADDRESS_DATA,@DOB_PROOF_DATA,@SIGNATURE_DATA,@PHOTOGRAPH_DATA,@FINGER_PRINT_DATA,@IS_ACTIVE,@ID_FORMAT,@ADDR_FORMAT,@DOB_FORMAT,@SIGN_FORMAT,@PHOTO_FORMAT,@FINGER_PRINT_FORMAT)";
                SqlCommand comm1 = new SqlCommand(sql3, connection);
                comm1.Parameters.AddWithValue("@REF_NO", Refid);
                comm1.Parameters.AddWithValue("@PROOF_OF_IDENTITY_DATA", IDENTITY_PROOF_DATA);
                comm1.Parameters.AddWithValue("@PROOF_OF_ADDRESS_DATA", ADDRESS_PROOF_DATA);
                comm1.Parameters.AddWithValue("@DOB_PROOF_DATA", DOB_PROOF_DATA);
                comm1.Parameters.AddWithValue("@SIGNATURE_DATA", SIGNATURE_DATA);
                comm1.Parameters.AddWithValue("@PHOTOGRAPH_DATA", PHOTOGRAPH_DATA);
                comm1.Parameters.AddWithValue("@FINGER_PRINT_DATA", BIOMETRIC_DATA);
                comm1.Parameters.AddWithValue("@IS_ACTIVE", 0);
                comm1.Parameters.AddWithValue("@ID_FORMAT", "");
                comm1.Parameters.AddWithValue("@ADDR_FORMAT", "");
                comm1.Parameters.AddWithValue("@DOB_FORMAT", "");
                comm1.Parameters.AddWithValue("@SIGN_FORMAT", "");
                comm1.Parameters.AddWithValue("@PHOTO_FORMAT", "");
                comm1.Parameters.AddWithValue("@FINGER_PRINT_FORMAT", "");
                comm1.ExecuteNonQuery();
                connection.Close();
                var dic1 = new Dictionary<string, string>();
                dic1.Add("REF_ID", Refid);
                dic1.Add("ACC_REF_ID", "");
                dic1.Add("NAME", name);
                dic1.Add("ACC_STATUS", status);
                return Json(new { account_info = new { status = "1", data = dic1 } });
            }
            return Json(new { status = "0", msg = "Failed to create account, try again!" });
        }
        public class newCustomerRequest
        {
            public string SIGNATURE_DATA { get; set; }

            public string SIGNATURE_SUBMITTED { get; set; }

            public string PHOTOGRAPH_DATA { get; set; }

            public string PHOTOGRAPH_SUBMITTED { get; set; }

            public string ADDRESS_PROOF_DATA { get; set; }

            public string ADDRESS_PROOF { get; set; }

            public string IS_ADDR_PROOF_SUBMITTED { get; set; }

            public string DOB_PROOF_DATA { get; set; }

            public string IDENTITY_PROOF_DATA { get; set; }

            public string IS_DOB_SUBMITTED { get; set; }

            public string PERM_STREET { get; set; }

            public string CORRES_BUILDING { get; set; }

            public string CORRES_STREET { get; set; }

            public string BIOMETRIC_DATA { get; set; }

            public string BIOMETRIC_SUBMITTED { get; set; }

            public string CATEGORY { get; set; }

            public string AGENT { get; set; }

            public string ACC_OP_BAL { get; set; }

            public string MODE_OF_OPERATION { get; set; }

            public string IDENTITY_PROOF { get; set; }

            public string CORRES_CITY { get; set; }

            public string PERM_BUILDING { get; set; }

            public string DEVICE_TYPE { get; set; }

            public string IS_ID_PROOF_SUBMITTED { get; set; }

            public DateTime ADDRESS_PROOF_ISSUE_DATE { get; set; }

            public string DEVICE_NO { get; set; }

            public string ACCOUNT_NO { get; set; }

            public string STAN_NO { get; set; }

            public string LINKED_AC_NOS { get; set; }

            public string CUST_ID { get; set; }

            public string PROOF_OF_IDENTITY { get; set; }

            public string PROOF_OF_ADDRESS { get; set; }

            public string DOB_PROOF { get; set; }

            public string TITLE { get; set; }

            public string FIRSTNAME { get; set; }

            public string MIDDLENAME { get; set; }

            public string LASTNAME { get; set; }

            public DateTime DOB { get; set; }

            public DateTime DOB_PROOF_ISSUE_DATE { get; set; }

            public string CUSTOMER_NAME { get; set; }

            public string GENDER { get; set; }

            public string OCCUPATION { get; set; }

            public string REMARKS { get; set; }

            public string CONSTITUTION { get; set; }

            public string OPERATIVE_ACCT_NO { get; set; }

            public string CORRES_ADDRESS1 { get; set; }

            public string CORRES_ADDRESS2 { get; set; }

            public string CORRES_LANDMARK { get; set; }

            public string CORRES_DISTRICT { get; set; }

            public string CORRES_STATE { get; set; }

            public string CORRES_PIN { get; set; }

            public string CORRES_CAREOF { get; set; }

            public string CORRES_SAME_AS_PERM { get; set; }

            public string PERM_ADDRESS1 { get; set; }

            public string PERM_ADDRESS2 { get; set; }

            public string PERM_ADDRESS3 { get; set; }

            public string PERM_LANDMARK { get; set; }

            public string PERM_DISTRICT { get; set; }

            public string PERM_STATE { get; set; }

            public string PERM_PIN { get; set; }

            public string PERM_CITY { get; set; }

            public string PERM_CAREOF { get; set; }

            public string EMAIL_ID { get; set; }

            public string MOBILE_NO { get; set; }

            public int STD_CODE { get; set; }

            public int LANDLINE_NO { get; set; }

            public string IDENTITY_PROOF_NO { get; set; }

            public string IDENTITY_PROOF_ISSUED_BY { get; set; }

            public DateTime IDENTITY_PROOF_ISSUE_DATE { get; set; }

            public short IDENTITY_PROOF_SUBMITTED { get; set; }

            public string ADDRESS_PROOF_NO { get; set; }

            public string ADDRESS_PROOF_ISSUED_BY { get; set; }

            public short ADDRESS_PROOF_SUBMITTED { get; set; }

            public string DOB_PROOF_NO { get; set; }

            public string DOB_PROOF_ISSUED_BY { get; set; }

            public short DOB_PROOF_SUBMITTED { get; set; }

            public string MULTIPLE_PHOTOS { get; set; }

            public string PRODUCT_CODE { get; set; }

            public string MODE_OPERATION { get; set; }

            public string BRANCH_CODE { get; set; }

            public string AGENT_ID { get; set; }

            public string CBS_REF_NO { get; set; }

            public string CBS_STATUS { get; set; }

            public string APP_NO { get; set; }

            public string CREATED_BY { get; set; }

            public DateTime CREATED_DATE { get; set; }

            public string UPDATED_BY { get; set; }

            public DateTime UPDATED_DATE { get; set; }

            public string CUSTOMERNAME { get; set; }

            public string ACCOUNTTYPE { get; set; }

            public string NAME { get; set; }

            public string PRODUCTCODEDESCRIPTION { get; set; }

            public string MODE_OPERATION_DESCRIPTION { get; set; }

            public string CONSTITUTION_DESCRIPTION { get; set; }

            public string GENDERTEXT { get; set; }

            public string BRANCHNAME { get; set; }

            public string CUSTOMERTYPE { get; set; }

            public string MACID { get; set; }

            public string REQUESTID { get; set; }

            public string EDIT_PERM_ADDRESS_DETAILS { get; set; }

            public string EDIT_CORRES_ADDRESS_DETAILS { get; set; }

            public string EDIT_DOB { get; set; }

            public string EDT_EMAIL { get; set; }

            public string EDIT_MOBILE { get; set; }

            public string USER_NAME { get; set; }

            public string PASSWORD { get; set; }

            public DateTime LAST_LOGIN_TIME { get; set; }

            public DateTime PASSWORD_EXPIRY_DATE { get; set; }

            public DateTime PASSWORD_CHANGE_DATE { get; set; }

            public short IS_LOCKED { get; set; }

            public short DEL_FLAG { get; set; }

            public string IMEI_NUMBER { get; set; }

            public int PASSWORD_WRONG_COUNT { get; set; }

            public DateTime PASSWORD_WRONG_DATE { get; set; }

            public short APP_USAGE_APPROVED { get; set; }

            public short STATUS { get; set; }

            public string SENDER_ID { get; set; }

            public short WALLET_APPROVED { get; set; }

            public string PRIMARY_ACC_NO { get; set; }

            public string VERIFIED_BY { get; set; }

            public DateTime VERIFIED_DATE { get; set; }

            public string NOMINEE_NAME { get; set; }

            public string NOMINEE_ADDRESS { get; set; }

            public string NOMINEE_RELATION { get; set; }

            public double OP_BAL { get; set; }

            public string INTRO_NAME { get; set; }

            public string INTRO_TYPE { get; set; }

            public string INTRO_ADDR { get; set; }

            public string INTRO_REFDETAIL { get; set; }

            public string INTRO_MOBILE_NO { get; set; }

            public string INTRO_CONTACT_NO { get; set; }

            public string MOTHERS_NAME { get; set; }

            public string AADHAR { get; set; }

            public string PANNO { get; set; }

            public string NATIONALITY { get; set; }

            public string RELIGION { get; set; }

            public string CASTE { get; set; }

            public string MARITAL_STATUS { get; set; }

            public string CONTACT_NO { get; set; }

            public string CORRES_COUNTRY { get; set; }

            public string PERM_COUNTRY { get; set; }

            public string EMP_ID { get; set; }
        }
        //........................................................PasswordChange.......................................................................................................
        // POST api/Account/PasswordChange
        [Route("passwordChange")]
        [HttpPost]
        public object passwordChangeAction(passwordChangeRequest request)
        {
            string UserID = request.userid;
            string OldPassword = request.oldPassword;
            string NewPassword = request.new_password;
            string RetypeNewPassword = request.re_password;
            if (NewPassword == RetypeNewPassword)
            {
                processManager pm = new processManager();
                string sql = /*pm.getprocessqrystring("PasswordChangeSelect");*/ "SELECT * FROM Gen_UserRegistration_M_Tbl WHERE UserId = @UserID";
                //string sql = "UPDATE [DigiCob].[dbo].[user_master] SET [PASSWORD]= @NewPassword  WHERE [USER_ID]=@UserID ";
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                //SqlCommand comm1                    = new SqlCommand(sql1, connection);
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@UserID", UserID);
                //comm1.Parameters.AddWithValue("@UserID", UserID);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                DataTable dtbl = dSet.Tables[0];
                if (dtbl.Rows.Count <= 0)
                    return Json(new { status = "0", msg = "Check given UserID!" });
                else
                {
                    //string hash = "";
                    //using (MD5 md5 = MD5.Create())
                    //    hash = MD5Hash(OldPassword);
                    //if (hash == dtbl.Rows[0]["Password"].ToString())
                    if (NewPassword == dtbl.Rows[0]["Password"].ToString())
                        return Json(new { status = "0", msg = "Old password should not match!" });
                    else
                    {
                        processManager pm1 = new processManager();
                        //string sqlp = /*pm.getprocessqrystring("PasswordChange");*/"UPDATE [DigiCob].[dbo].[user_master] SET [PASSWORD]= @NewPassword,PASSWORD_CHANGE_DATE=@date,PASSWORD_WRONG_COUNT=@count,PASSWORD_EXPIRY_DATE=@dateexp  WHERE [USER_ID]=@UserID";
                        string sqlp = "UPDATE Gen_UserRegistration_M_Tbl SET Password= @NewPassword,Password_Wrong_Count=@count  WHERE UserId=@UserID";
                        SqlCommand com = new SqlCommand(sqlp, connection);
                        com.Parameters.AddWithValue("@UserID", UserID);
                        com.Parameters.AddWithValue("@NewPassword", NewPassword);
                        //com.Parameters.AddWithValue("@NewPassword", MD5Hash(NewPassword));
                        //com.Parameters.AddWithValue("@date", DateTime.Now);
                        //com.Parameters.AddWithValue("@dateexp", DateTime.Now.AddMonths(1));
                        com.Parameters.AddWithValue("@count", 0);
                        da.SelectCommand = com;
                        da.Fill(dSet);
                        if (dSet.Tables[0].Rows.Count <= 0)
                            return Json(new { status = "0", msg = "Some error occured!" });
                        else
                            return Json(new { status = "1", msg = "Password successfully changed!" });
                    }
                }
            }
            else
                return Json(new { status = "0", msg = "Passwords should match!" });

        }
        public class passwordChangeRequest
        {
            public string userid { get; set; }
            public string oldPassword { get; set; }
            public string new_password { get; set; }
            public string re_password { get; set; }
        }
        //..........................................................UserRegister.....................................................................................................

        // POST api/Account/UserRegister
        [Route("userRegister")]
        [HttpPost]
        public object userRegisterAction(userRegisterRequest request)
        {
            string accountno = request.account_no;
            string mobile = request.mobile_no;
            string password = request.password;
            if (!(string.IsNullOrEmpty(accountno) && string.IsNullOrEmpty(mobile) && string.IsNullOrEmpty(password)))
            {
                ConnectionClass cc = new ConnectionClass();
                processManager pm = new processManager();
                string sql = /*pm.getprocessqrystring("UserRegisterSelect");*/"SELECT [PHONE_NUM] FROM [DigiCob].[dbo].[acc_master]  where [ACNO]=@accountno";
                SqlConnection connection = cc.getConnection();
                SqlCommand comm = new SqlCommand(sql, connection);
                connection.Open();
                DataSet dSet = new DataSet();
                comm.Parameters.AddWithValue("@accountno", accountno);
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                if (dSet.Tables[0].Rows.Count >= 0)
                    return Json(new { status = "0", error = "User already exist!" });
                DataTable dTable = dSet.Tables[0];

                if (dTable.Rows[0]["PHONE_NUM"].ToString() != mobile)
                    return Json(new { status = "0", error = "Given mobile number is not registered with this account!" });
                else
                {
                    string dateInString = DateTime.Now.ToString("yyyy-MM-dd");
                    DateTime startDate = DateTime.Parse(dateInString);
                    DateTime expiryDate = startDate.AddDays(30);
                    processManager pm1 = new processManager();
                    string sql1 = /*pm1.getprocessqrystring("UserRegister");*/ "INSERT INTO  [DigiCob].[dbo].[customer_master] ([MOBILE_NO],[PASSWORD_CHANGE_DATE],[PASSWORD_EXPIRY_DATE],[DEL_FLAG],[IS_LOCKED],[PASSWORD],[APP_USAGE_APPROVED]) VALUES (mobile,startDate,expiryDate,0,0,password,1)";
                    SqlCommand commm = new SqlCommand(sql1, connection);
                    int i = commm.ExecuteNonQuery();
                    connection.Close();
                    if (i >= 1)
                        return Json(new { status = "1", msg = "User creation success!" });

                    return Json(new { status = "0", error = "User creation failed!" });
                }
            }
            return Json(new { status = "0", error = "All fields need to be filled!" });
        }
        public class userRegisterRequest
        {
            public string account_no { get; set; }
            public string mobile_no { get; set; }
            public string password { get; set; }
        }
        //.............................................................SearchCustomers............................................................................................       
        // POST api/Account/SearchCustomers
        [Route("searchCustomers")]
        [HttpPost]
        public object SearchCustomerAction(SearchCustomerRequest request)
        {
            string FILTER = request.FILTER;
            string SEARCH_QUERY = request.SEARCH_QUERY;
            var dict = new Dictionary<string, string>();
            string sql;
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            DataSet dSet = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();

            switch (FILTER)
            {
                case "CUST_ID":
                    sql = "SELECT u.*,a.BRANCH_NAME FROM customer_master u LEFT JOIN branch_master a on u.BRANCH_CODE = a.BRANCH_CODE WHERE u.CUST_ID =@custid and u.DEL_FLAG=0";
                    SqlCommand comm = new SqlCommand(sql, connection);
                    comm.Parameters.AddWithValue("@custid", SEARCH_QUERY);
                    da.SelectCommand = comm;
                    da.Fill(dSet);
                    break;
                case "ACID":
                    sql = "SELECT u.*,a.BRANCH_NAME FROM customer_master u LEFT JOIN branch_master a on u.BRANCH_CODE = a.BRANCH_CODE WHERE u.PRIMARY_ACC_NO LIKE @paccno and u.DEL_FLAG=0";
                    SqlCommand comm1 = new SqlCommand(sql, connection);
                    comm1.Parameters.AddWithValue("@Paccno", SEARCH_QUERY);
                    da.SelectCommand = comm1;
                    da.Fill(dSet);
                    break;
                case "CUST_NAME":
                    sql = "SELECT u.*,a.BRANCH_NAME FROM customer_master u LEFT JOIN branch_master a on u.BRANCH_CODE = a.BRANCH_CODE WHERE u.CUSTOMER_NAME LIKE  @name" + "% and u.DEL_FLAG=0";
                    SqlCommand comm2 = new SqlCommand(sql, connection);
                    comm2.Parameters.AddWithValue("@name", SEARCH_QUERY);
                    da.SelectCommand = comm2;
                    da.Fill(dSet);
                    break;
                case "REF_NO":
                    sql = "SELECT u.*,a.BRANCH_NAME FROM customer_master u LEFT JOIN branch_master a on u.BRANCH_CODE = a.BRANCH_CODE WHERE u.REFNO = @refno and u.DEL_FLAG=0";
                    SqlCommand comm3 = new SqlCommand(sql, connection);
                    comm3.Parameters.AddWithValue("@refno", SEARCH_QUERY);
                    da.SelectCommand = comm3;
                    da.Fill(dSet);
                    break;
                case "MOBILE":
                    sql = "SELECT u.*,a.BRANCH_NAME FROM customer_master u LEFT JOIN branch_master a on u.BRANCH_CODE = a.BRANCH_CODE WHERE u.MOBILE_NO LIKE @numb and u.DEL_FLAG=0";
                    SqlCommand comm4 = new SqlCommand(sql, connection);
                    comm4.Parameters.AddWithValue("@numb", SEARCH_QUERY);
                    da.SelectCommand = comm4;
                    da.Fill(dSet);
                    break;
            }
            DataTable dt = dSet.Tables[0];
            if (dt.Rows.Count > 0)
            {
                List<cust> custList = new List<cust>();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    cust obj = new cust();
                    obj.ID = dt.Rows[i]["ID"].ToString();
                    obj.REF_NO = dt.Rows[i]["REFNO"].ToString();
                    obj.CUST_ID = dt.Rows[i]["CUST_ID"].ToString();
                    obj.NAME = dt.Rows[i]["CUSTOMER_NAME"].ToString();
                    obj.BRANCH = dt.Rows[i]["BRANCH_NAME"].ToString() + "(" + dt.Rows[i]["BRANCH_CODE"].ToString() + ")";
                    obj.STATUS = dt.Rows[i]["CBS_STATUS"].ToString();
                    custList.Add(obj);
                }
                return Json(new { customer_list = new { status = 1, data = custList } });
            }
            return Json(new { customer_list = new { status = 0, error = "No results found!" } });
        }
        public class SearchCustomerRequest
        {
            public string FILTER { get; set; }
            public string SEARCH_QUERY { get; set; }
        }
        class cust
        {
            public string ID { get; set; }
            public string REF_NO { get; set; }
            public string CUST_ID { get; set; }
            public string NAME { get; set; }
            public string BRANCH { get; set; }
            public string STATUS { get; set; }
        }
        //................................................................Test...................................................................................................

        // POST api/Account/Test
        [Route("Test")]

        //...............................................................TestMT.....................................................................................................

        // POST api/Account/TestMT
        [Route("testMT")]

        //.............................................................UserListbyRole..............................................................................................

        // POST api/Account/UserListbyRole
        [Route("userListbyRole")]
        [HttpPost]
        public object UserListbyRoleAction(UserListbyRoleRequest request)
        {
            string role = request.ROLE;
            ConnectionClass cc = new ConnectionClass();
            SqlConnection conn = cc.getConnection();
            SqlDataAdapter da = new SqlDataAdapter();
            DataSet ds = new DataSet();
            string sql = "select * from user_master where USER_ROLE=@role and STATUS=@s";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@s", 1);
            cmd.Parameters.AddWithValue("@role", role);
            da.SelectCommand = cmd;
            da.Fill(ds);
            if (ds.Tables.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];
                    List<data> datalist = new List<data>();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        data obj = new data();
                        obj.ID = dt.Rows[i]["ID"].ToString();
                        obj.NAME = dt.Rows[i]["USER_FIRST_NAME"].ToString() + " " + dt.Rows[i]["USER_LAST_NAME"].ToString();
                        obj.VALUE = dt.Rows[i]["ID"].ToString();
                        datalist.Add(obj);
                    }
                    return Json(new { status = 1, data = datalist });
                }
            return Json(new { status = 0, msg = "Invalid role!" });
        }
        public class UserListbyRoleRequest
        {
            public string ROLE { get; set; }
        }
        public class data
        {
            public string ID;
            public string NAME;
            public string VALUE;
        }
        //..................................................................UserLogin...............................................................................................

        //POST api/Account/UserLogin
        [Route("userLogin")]
        [HttpPost]
        public object userLoginAction(userLoginRequest request)
        {
            string password = request.password;
            string username = request.username;
            //string hash = "";
            if (string.IsNullOrEmpty(password) && string.IsNullOrEmpty(username))
                return Json(new { user = new { error = "Both fields cannot be empty!" } });
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            login_manager c = new login_manager();
            string sql = "select * from Gen_UserRegistration_M_Tbl u inner join Gen_BranchRegistration_M_Tbl b on u.Branch=b.Branch_Code inner join Hr_Employee_M_Tbl h on u.Employee = h.Emp_Id  WHERE(u.User_Name = @USER_ID and h.Emp_Designation='AGENT') or (u.User_Name = @USER_ID and h.Emp_Designation='89')";
            SqlCommand comm = new SqlCommand(sql, connection);
            DataSet dSet = new DataSet();
            comm.Parameters.AddWithValue("@USER_ID", username);
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = comm;
            da.Fill(dSet);
            DataTable dTable = dSet.Tables[0];

            if (dTable.Rows.Count == 0)
                return Json(new { user = new { error = "Sorry, invalid username!" } });
            if (dTable.Rows[0]["Is_Locked"].ToString() == "1")
                return Json(new { user = new { error = "Sorry, your account has been blocked!" } });
            if (dTable.Rows[0]["Status"].ToString() == "0")
                return Json(new { user = new { error = "Sorry, your account is not activated!" } });
            if (dTable.Rows.Count > 0)
            {
                string userid = dTable.Rows[0]["UserId"].ToString();
                user users = new user();
                //using (MD5 md5 = MD5.Create())
                //    hash = MD5Hash(password);
                if (password == dTable.Rows[0]["Password"].ToString())
                {
                    if (dTable.Rows[0]["Password_Wrong_Count"].ToString() != "0")
                    {
                        string inscnt = "UPDATE Gen_UserRegistration_M_Tbl SET Password_Wrong_Count=@count WHERE UserId=@id";
                        SqlCommand inc = new SqlCommand(inscnt, connection);
                        DataSet incset = new DataSet();
                        connection.Open();
                        inc.Parameters.AddWithValue("@id", userid);
                        inc.Parameters.AddWithValue("@count", 0);
                        inc.ExecuteNonQuery();
                        connection.Close();
                    }
                    users.USER_ID = dTable.Rows[0]["UserId"].ToString();
                    users.USER_NAME = dTable.Rows[0]["First_Name"].ToString();
                    users.BRANCH_ID = dTable.Rows[0]["Branch_Code"].ToString();
                    users.BRANCH_NAME = dTable.Rows[0]["Branch_Name"].ToString();
                    return Json(new { user = new { data = users } });
                }
                string msg = c.addWrongPasswordCount(username, "user");
                return Json(new { user = new { error = "Sorry, " + msg + "!" } });
            }
            return Json(new { user = new { error = "Invalid UserID!" } });
        }
        public class user
        {
            public string USER_ID;
            public string USER_NAME;
            public string BRANCH_ID;
            public string BRANCH_NAME;
        }
        public class need
        {
            public int wrngpswdcount;
            public string passwordWrongDate;
        }
        public class userLoginRequest
        {
            public string username { get; set; }
            public string password { get; set; }

        }
        public static string MD5Hash(string text)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(text));
            byte[] result = md5.Hash;
            StringBuilder strBuilder = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
                strBuilder.Append(result[i].ToString("x2"));
            return strBuilder.ToString();
        }
        //...........................................................Quickopening...................................................................................................

        //POST api/Account/Quickopening
        [Route("Quickopening")]
        [HttpPost]
        public object QuickopeningAction(QuickopeningRequest request)
        {

            string EMAIL_ID = request.EMAIL_ID;
            string MOBILE_NO = request.MOBILE_NO;
            string CORRES_PIN = request.CORRES_PIN;
            string CORRES_CITY = request.CORRES_CITY;
            string CORRES_DISTRICT = request.CORRES_DISTRICT;
            string CORRES_STATE = request.CORRES_STATE;
            string CORRES_COUNTRY = request.CORRES_COUNTRY;
            string CORRES_LANDMARK = request.CORRES_LANDMARK;
            string CORRES_BUILDING = request.CORRES_BUILDING;
            string CORRES_CAREOF = request.CORRES_CAREOF;
            string CORRES_STREET = request.CORRES_STREET;
            string GENDER = request.GENDER;
            string FIRSTNAME = request.FIRSTNAME;
            string MIDDLENAME = request.MIDDLENAME;
            string LASTNAME = request.LASTNAME;
            string IDENTITY_PROOF_DATA = request.IDENTITY_PROOF_DATA;
            string ADDRESS_PROOF_DATA = request.ADDRESS_PROOF_DATA;
            string SIGNATURE_DATA = request.SIGNATURE_DATA;
            string PHOTOGRAPH_DATA = request.PHOTOGRAPH_DATA;
            string BIOMETRIC_DATA = request.BIOMETRIC_DATA;
            string IS_DOB_SUBMITTED = request.IS_DOB_SUBMITTED;
            string IS_ADDR_PROOF_SUBMITTED = request.IS_ADDR_PROOF_SUBMITTED;
            string PHOTOGRAPH_SUBMITTED = request.PHOTOGRAPH_SUBMITTED;
            string TITLE = request.TITLE;
            string IS_ID_PROOF_SUBMITTED = request.IS_ID_PROOF_SUBMITTED;
            string SIGNATURE_SUBMITTED = request.SIGNATURE_SUBMITTED;
            string BIOMETRIC_SUBMITTED = request.BIOMETRIC_SUBMITTED;
            string BRANCH_CODE = request.BRANCH_CODE;
            string ACCOUNTTYPE = request.PRODUCT_CODE;
            string EMP_ID = request.EMP_ID;
            string AGENT = request.AGENT;
            string BRANCHNAME = request.BRANCHNAME;
            string CREATED_BY = request.CREATED_BY;
            string MACID = request.MACID;
            string Refid = "";
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            var dic = new Dictionary<string, object>();
            dic.Add("EMAIL", EMAIL_ID);
            dic.Add("MOBILE", MOBILE_NO);
            dic.Add("NAME", FIRSTNAME + MIDDLENAME + LASTNAME);
            dic.Add("DOB", "" /*DOB*/);
            dic.Add("ID_YES", /*IS_ID_PROOF_SUBMITTED*/"");
            dic.Add("ID_NO", ""/*IDENTITY_PROOF_NO*/);
            dic.Add("ID_ISSUE_DATE", "" /*IDENTITY_PROOF_ISSUE_DATE*/);
            dic.Add("ADDR_NO", "" /*ADDRESS_PROOF_NO*/);
            dic.Add("ADDR_ISSUE_DATE", "" /*ADDRESS_PROOF_ISSUE_DATE*/);
            dic.Add("BIRTH_NO", "" /*DOB_PROOF_NO*/);
            dic.Add("BIRTH_TYPE", "" /*DOB_PROOF*/);
            dic.Add("BIRTH_ISSUE_DATE", "" /*DOB_PROOF_ISSUE_DATE*/);
            dic.Add("ADDR_YES", ""/*IS_ADDR_PROOF_SUBMITTED*/);
            dic.Add("BIRTH_YES", "" /*IS_DOB_SUBMITTED*/);
            dic.Add("PERM_ADDR1", "" /*PERM_BUILDING*/);
            dic.Add("PERM_ADDR2", "" /*PERM_STREET*/);
            dic.Add("ADDR_TYPE", "" /*ADDRESS_PROOF*/);
            dic.Add("ID_TYPE", ""/*IDENTITY_PROOF*/);
            processManager pm = new processManager();
            login_manager lm = new login_manager();
            int Duplicate = lm.CheckDuplicate(dic);
            switch (Duplicate)
            {
                case 1:
                    return Json(new { status = "0", msg = "E-mail already exist!" });
                case 2:
                    return Json(new { status = "0", msg = "Mobile number already exist!" });
                case 3:
                    return Json(new { status = "0", msg = "Customer already exist!" });
                case 4:
                    return Json(new { status = "0", msg = "ID proof document duplication!" });
                case 5:
                    return Json(new { status = "0", msg = "Address proof document duplication!" });
                case 6:
                    return Json(new { status = "0", msg = "Birth proof Document duplication!" });
                default:
                    break;
            }
            /*pm.getprocessqrystring("NewCustomer");*/
            string sql = "INSERT INTO customer_master(AGENT_ID,CREATED_BY,CREATED_DATE,CUSTOMER_NAME,BRANCHNAME,MACID,BRANCH_CODE,EMP_ID,FIRSTNAME, MIDDLENAME, LASTNAME, GENDER, EMAIL_ID, MOBILE_NO,/*CONTACT_NO,*/ CORRES_CAREOF,CORRES_LANDMARK,CORRES_COUNTRY,CORRES_STATE,CORRES_DISTRICT,CORRES_CITY,CORRES_PIN,CBS_STATUS,ACCOUNTTYPE,TITLE,DEL_FLAG)  VALUES (@AGENT_ID,@CREATED_BY,@CREATED_DATE,@CUSTOMER_NAME,@BRANCHNAME,@MACID,@BRANCH_CODE,@EMP_ID,@FIRSTNAME, @MIDDLENAME, @LASTNAME, @GENDER, @EMAIL_ID, @MOBILE_NO,/*CONTACT_NO,*/ @CORRES_CAREOF,@CORRES_LANDMARK,@CORRES_COUNTRY,@CORRES_STATE,@CORRES_DISTRICT,@CORRES_CITY,@CORRES_PIN,@CBS_STATUS,@ACCOUNTTYPE,@TITLE,@DEL_FLAG)";
            SqlCommand comm = new SqlCommand(sql, connection);
            connection.Open();
            comm.Parameters.AddWithValue("@AGENT_ID", AGENT);
            comm.Parameters.AddWithValue("@MOBILE_NO", MOBILE_NO);
            comm.Parameters.AddWithValue("@CUSTOMER_NAME", FIRSTNAME);
            comm.Parameters.AddWithValue("@FIRSTNAME", FIRSTNAME);
            comm.Parameters.AddWithValue("@MIDDLENAME", MIDDLENAME);
            comm.Parameters.AddWithValue("@LASTNAME", LASTNAME);
            comm.Parameters.AddWithValue("@GENDER", GENDER);
            comm.Parameters.AddWithValue("@EMAIL_ID", EMAIL_ID);
            comm.Parameters.AddWithValue("@CORRES_CAREOF", CORRES_CAREOF);
            comm.Parameters.AddWithValue("@CORRES_LANDMARK", CORRES_LANDMARK);
            comm.Parameters.AddWithValue("@CORRES_COUNTRY", CORRES_COUNTRY);
            comm.Parameters.AddWithValue("@CORRES_STATE", CORRES_STATE);
            comm.Parameters.AddWithValue("@CORRES_DISTRICT", CORRES_DISTRICT);
            comm.Parameters.AddWithValue("@CORRES_CITY", CORRES_CITY);
            comm.Parameters.AddWithValue("@CORRES_PIN", CORRES_PIN);
            comm.Parameters.AddWithValue("@CBS_STATUS", "PENDING");
            comm.Parameters.AddWithValue("@EMP_ID", EMP_ID);
            comm.Parameters.AddWithValue("@BRANCH_CODE", BRANCH_CODE);
            comm.Parameters.AddWithValue("@ACCOUNTTYPE", ACCOUNTTYPE);
            comm.Parameters.AddWithValue("@TITLE", TITLE);
            comm.Parameters.AddWithValue("@BRANCHNAME", BRANCHNAME);
            comm.Parameters.AddWithValue("@MACID", MACID);
            comm.Parameters.AddWithValue("@CREATED_BY", AGENT);
            comm.Parameters.AddWithValue("@CREATED_DATE", DateTime.Now);
            comm.Parameters.AddWithValue("@DEL_FLAG", 0);

            if (comm.ExecuteNonQuery() > 0)
            {
                string sql2 = "Select top 1 ID,FIRSTNAME,MIDDLENAME,LASTNAME,CBS_STATUS from customer_master order by ID desc";
                SqlCommand comd = new SqlCommand(sql2, connection);
                comd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = comd;
                da.Fill(ds);
                DataTable dTable = ds.Tables[0];
                Refid = "REFC000" + dTable.Rows[0]["ID"].ToString();
                string name = dTable.Rows[0]["FIRSTNAME"].ToString() + " " + dTable.Rows[0]["MIDDLENAME"].ToString() + " " + dTable.Rows[0]["LASTNAME"].ToString();
                string status = dTable.Rows[0]["CBS_STATUS"].ToString();
                string sql1 = "update customer_master set REFNO=@refno where ID=@id";
                SqlCommand com = new SqlCommand(sql1, connection);
                com.Parameters.AddWithValue("@refno", Refid);
                com.Parameters.AddWithValue("@id", dTable.Rows[0]["ID"].ToString());
                com.ExecuteNonQuery();
                string sql3 = "INSERT INTO documents(REF_NO,PROOF_OF_IDENTITY_DATA,PROOF_OF_ADDRESS_DATA,SIGNATURE_DATA,PHOTOGRAPH_DATA,FINGER_PRINT_DATA,IS_ACTIVE,ID_FORMAT,ADDR_FORMAT,DOB_FORMAT,SIGN_FORMAT,PHOTO_FORMAT,FINGER_PRINT_FORMAT) VALUES(@REF_NO,@PROOF_OF_IDENTITY_DATA,@PROOF_OF_ADDRESS_DATA,@SIGNATURE_DATA,@PHOTOGRAPH_DATA,@FINGER_PRINT_DATA,@IS_ACTIVE,@ID_FORMAT,@ADDR_FORMAT,@DOB_FORMAT,@SIGN_FORMAT,@PHOTO_FORMAT,@FINGER_PRINT_FORMAT)";
                SqlCommand comm1 = new SqlCommand(sql3, connection);
                comm1.Parameters.AddWithValue("@REF_NO", Refid);
                comm1.Parameters.AddWithValue("@PROOF_OF_IDENTITY_DATA", IDENTITY_PROOF_DATA);
                comm1.Parameters.AddWithValue("@PROOF_OF_ADDRESS_DATA", ADDRESS_PROOF_DATA);
                comm1.Parameters.AddWithValue("@SIGNATURE_DATA", SIGNATURE_DATA);
                comm1.Parameters.AddWithValue("@PHOTOGRAPH_DATA", PHOTOGRAPH_DATA);
                comm1.Parameters.AddWithValue("@FINGER_PRINT_DATA", BIOMETRIC_DATA);
                comm1.Parameters.AddWithValue("@IS_ACTIVE", 0);
                comm1.Parameters.AddWithValue("@ID_FORMAT", "");
                comm1.Parameters.AddWithValue("@ADDR_FORMAT", "");
                comm1.Parameters.AddWithValue("@DOB_FORMAT", "");
                comm1.Parameters.AddWithValue("@SIGN_FORMAT", "");
                comm1.Parameters.AddWithValue("@PHOTO_FORMAT", "");
                comm1.Parameters.AddWithValue("@FINGER_PRINT_FORMAT", "");
                comm1.ExecuteNonQuery();
                connection.Close();
                var dic1 = new Dictionary<string, string>();
                dic1.Add("REF_ID", Refid);
                dic1.Add("ACC_REF_ID", "");
                dic1.Add("NAME", name);
                dic1.Add("ACC_STATUS", status);
                return Json(new { account_info = new { data = dic1 } });
            }
            return Json(new { account_info = new { error = "Failed to create account, try again!" } });
        }
        public class QuickopeningRequest
        {
            public string EMAIL_ID { get; set; }
            public string MOBILE_NO { get; set; }
            public string CORRES_PIN { get; set; }
            public string CORRES_CITY { get; set; }
            public string CORRES_DISTRICT { get; set; }
            public string CORRES_STATE { get; set; }
            public string CORRES_COUNTRY { get; set; }
            public string CORRES_LANDMARK { get; set; }
            public string CORRES_BUILDING { get; set; }
            public string CORRES_CAREOF { get; set; }
            public string GENDER { get; set; }
            public string FIRSTNAME { get; set; }
            public string MIDDLENAME { get; set; }
            public string LASTNAME { get; set; }
            public string IDENTITY_PROOF_DATA { get; set; }
            public string ADDRESS_PROOF_DATA { get; set; }
            public string SIGNATURE_DATA { get; set; }
            public string PHOTOGRAPH_DATA { get; set; }
            public string BIOMETRIC_DATA { get; set; }
            public string IS_DOB_SUBMITTED { get; set; }
            public string IS_ADDR_PROOF_SUBMITTED { get; set; }
            public string PHOTOGRAPH_SUBMITTED { get; set; }
            public string TITLE { get; set; }
            public string IS_ID_PROOF_SUBMITTED { get; set; }
            public string SIGNATURE_SUBMITTED { get; set; }
            public string BIOMETRIC_SUBMITTED { get; set; }
            public string BRANCH_CODE { get; set; }
            public string PRODUCT_CODE { get; set; }
            public string EMP_ID { get; set; }
            public string AGENT { get; set; }
            public string BRANCHNAME { get; set; }
            public string CREATED_BY { get; set; }
            public string MACID { get; set; }
            public string CORRES_STREET { get; set; }
        }

        [Route("CustomerManager_Api")]
        [HttpPost]
        public object IPDetailsManager(CustomerManager obj)
        {
            Return_message retrn_obj = new Return_message();
            try
            {
                DataSet ds = new DataSet();
                ds = obj.CustomerManagerManager();
                if (ds.Tables.Count == 0)
                    return Json(new { data = retrn_obj.datareturn("No records found!", ".", "N") });
                return Json(new { data = ds });
            }
            catch (Exception _ex)
            {
                return Json(new { data = retrn_obj.datareturn("Some error occurred!", "401", "N") });
            }
        }

        // =============================================================================================================== //

        [Route("GetRefCodes_Api")]
        [HttpPost]
        public object GetFerCodes(RefCodeRequest obj)
        {
            Return_message retrn_obj = new Return_message();
            try
            {
                DataSet ds = new DataSet();
                CustomerManager _cm = new CustomerManager();

                ds = _cm.GetDropDownValues(obj.Flag);
                if (ds.Tables.Count == 0)
                    return Json(new { data = retrn_obj.datareturn("No records found!", ".", "N") });
                return Json(new { data = ds });
            }
            catch (Exception _ex)
            {
                return Json(new { data = retrn_obj.datareturn("Some error occurred!", "401", "N") });
            }
        }

        public class RefCodeRequest
        {
            public string Flag { get; set; }
        }


        [Route("OnlineGoldLoan_Api")]
        [HttpPost]
        public object OnlineGoldLoan(OnlineGoldLoanManagerClass obj)
        {
            Return_message retrn_obj = new Return_message();
            try
            {
                DataSet ds = new DataSet();
                ds = obj.OnlineGoldLoanManager();
                if (ds.Tables.Count == 0)
                    return Json(new { data = retrn_obj.datareturn("No records found!", ".", "N") });
                return Json(new { data = ds });
            }
            catch (Exception _ex)
            {
                return Json(new { data = retrn_obj.datareturn("Some error occurred!", "401", "N") });
            }
        }

        // =============================================================================================================== //

        // POST api/Account/OTPGenerate copy
        [Route("OTPCreation")]
        [HttpPost]
        public object OTPGenerateAction_New(New_OTPGenerateRequest request)
        {
            if (request.Flag == "SEND")
            {
                processManager pm = new processManager();
                SqlDataAdapter da = new SqlDataAdapter();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();

                Random rnd = new Random();
                int num = rnd.Next(111111, 999999);
                DateTime startTime = DateTime.Now;
                DateTime endTime = DateTime.Now.AddMinutes(10);
                DataSet dSet = new DataSet();
                DataSet dset = new DataSet();
                DataSet Dset = new DataSet();
                DataSet Dset1 = new DataSet();
                //string sql1 = "select ac.*,cm.Cust_Name,ca.Add_Mobile from Gen_GlobalAccNo_M_Tbl ac inner join Cust_Master_M_Tbl cm on ac.Cust_Id=cm.Cust_Id inner join Cust_Address_M_Tbl ca on ac.Cust_Id=ca.Cust_Id WHERE ac.Global_Acc_No=@account_no";
                //SqlCommand comm1 = new SqlCommand(sql1, connection);
                //comm1.Parameters.AddWithValue("@account_no", account_no);
                //da.SelectCommand = comm1;
                //da.Fill(dset);
                //DataTable dTable = dset.Tables[0];
                connection.Open();
                string sql = "INSERT INTO OTP_Tbl([GlobalAccNo],[OTP],[Making_Time],[Expiry_Time],[Mobile_No],[Particular],[Status]) VALUES (@account_no,@num,@startTime,@endTime,@mobile,@particular,@status);SELECT SCOPE_IDENTITY();";
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@account_no", 0);
                comm.Parameters.AddWithValue("@num", num);
                comm.Parameters.AddWithValue("@startTime", startTime);
                comm.Parameters.AddWithValue("@endTime", endTime);
                comm.Parameters.AddWithValue("@particular", "LogIn_OTP");
                comm.Parameters.AddWithValue("@mobile", request.MobileNo);
                comm.Parameters.AddWithValue("@status", 1);
                int i = int.Parse(comm.ExecuteScalar().ToString());
                string name = "Customer";
                string number = request.MobileNo;
                string sql2 = "select * from OTP_Tbl where Id=@otpid";
                SqlCommand comm2 = new SqlCommand(sql2, connection);
                comm2.Parameters.AddWithValue("@otpid", i.ToString());
                da.SelectCommand = comm2;
                da.Fill(dSet);
                DataTable dTable3 = dSet.Tables[0];
                if (i < 0)
                    return Json(new { otp = new { error = "Sorry, try again!" } });
                string sql3 = /*pm.getprocessqrystring("OTPdata");*/"select * from OTP_Tbl where Id=@otpid";
                SqlCommand comm3 = new SqlCommand(sql3, connection);
                comm3.Parameters.AddWithValue("@otpid", dTable3.Rows[0]["ID"].ToString());
                da.SelectCommand = comm3;
                da.Fill(Dset1);
                DataTable dTable2 = Dset1.Tables[0];
                string otpval = dTable2.Rows[0]["OTP"].ToString();
                SMS c = new SMS();
                if (number.Length == 10)
                    c.sendSMS("OTP", otpval, name, number);
                else
                    return Json(new { otp = new { Msg = "Not a valid phone number exist for OTP checking!", status = "N" } });

                return Json(new { otp = new { data = 1, otp_id = dTable3.Rows[0]["ID"].ToString(), status = "Y" } });
            }
            else if (request.Flag == "CHECK")
            {
                SMS c = new SMS();
                if (c.OTPCheck(request.OTP, request.OTP_ID, "0"))
                {
                    return Json(new { otp = new { Msg = "Valid OTP !", status = "Y" } });
                }
                return Json(new { otp = new { Msg = "Invalid OTP !", status = "N" } });
            }
            else
            {
                return Json(new { otp = new { Msg = "Invalid Request !", status = "N" } });
            }
        }

        public class New_OTPGenerateRequest
        {
            public string MobileNo { get; set; }
            public string Flag { get; set; }
            public string OTP_ID { get; set; }
            public string OTP { get; set; }
        }
        //.....................................ATHIRA  CustomerVisits Start...................................
        [Route("CustomerVisits")]
        [HttpPost]
        public object SaveCustomerVisits(CustomerVisits customerVisits)
        {
            try
            {
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                connection.Open();

                string query = "INSERT INTO CustomerVisits (AgentCode, Cust_Name, DateOfVisit, Cust_Place, Cust_Phone, Cust_Location) " +
                    "VALUES (@AgentCode, @Cust_Name, @DateOfVisit, @Cust_Place, @Cust_Phone, @Cust_Location)";

                SqlCommand comm = new SqlCommand(query, connection);
                comm.Parameters.AddWithValue("@AgentCode", customerVisits.AgentCode);
                comm.Parameters.AddWithValue("@Cust_Name", customerVisits.Cust_Name);
                comm.Parameters.AddWithValue("@DateOfVisit", DateTime.Now); // Assuming current date
                comm.Parameters.AddWithValue("@Cust_Place", customerVisits.Cust_Place);
                comm.Parameters.AddWithValue("@Cust_Phone", customerVisits.Cust_Phone);
                comm.Parameters.AddWithValue("@Cust_Location", customerVisits.Cust_Location);

                int rowsAffected = comm.ExecuteNonQuery();

                connection.Close();

                // Check if any rows were affected
                if (rowsAffected > 0)
                {
                    // Return a success message
                    return "Data Inserted Successfully.";
                }
                else
                {
                    // Return a failure message
                    return "Failed to insert data.";
                }
            }
            catch (Exception ex)
            {
                // Return error message if an exception occurs
                return "Error: " + ex.Message;
            }
        }
        public class CustomerVisits
        {
            public string AgentCode { get; set; }
            public string Cust_Name { get; set; }
            public string Cust_Phone { get; set; }
            public string Cust_Place { get; set; }
            public string Cust_Location { get; set; }
            public DateTime DateOfVisit { get; set; }

        }
        [Route("FetchCustomerVisits")]
        [HttpPost]
        public object FetchCustomerDetails(FetchCustomerVisits fetch)
        {
            try
            {
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                connection.Open();

                string query = "SELECT * FROM CustomerVisits WHERE AgentCode=@AgentCode AND DateOfVisit BETWEEN @FromDate AND @ToDate";
                SqlCommand comm = new SqlCommand(query, connection);
                comm.Parameters.AddWithValue("@AgentCode", fetch.AgentCode); // Add AgentCode parameter
                comm.Parameters.AddWithValue("@FromDate", fetch.FromDate);
                comm.Parameters.AddWithValue("@ToDate", fetch.ToDate);
                // Execute the query and fetch the result
                SqlDataReader reader = comm.ExecuteReader();

                List<CustomerVisits> customerVisitsList = new List<CustomerVisits>();

                while (reader.Read())
                {
                    CustomerVisits customerVisit = new CustomerVisits();
                    customerVisit.AgentCode = reader["AgentCode"].ToString(); // Assuming there is an AgentCode column in the database
                    customerVisit.Cust_Name = reader["Cust_Name"].ToString();
                    customerVisit.DateOfVisit = (DateTime)reader["DateOfVisit"];
                    customerVisit.Cust_Place = reader["Cust_Place"].ToString();
                    customerVisit.Cust_Phone = reader["Cust_Phone"].ToString();
                    customerVisit.Cust_Location = reader["Cust_Location"].ToString();

                    customerVisitsList.Add(customerVisit);
                }

                connection.Close();

                // Return the list of fetched customer visits
                return customerVisitsList;
            }
            catch (Exception ex)
            {
                // Return error message if an exception occurs
                return "Error: " + ex.Message;
            }
        }
        public class FetchCustomerVisits
        {
            public string AgentCode { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }

        }
        [Route("TotalCustVisit")]
        [HttpPost]
        public object TotalCustVisitCount(TotalCustVisit totalvisit)
        {
            try
            {
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                connection.Open();
                string str1 = "select count(*) from CustomerVisits WHERE AgentCode=@AgentCode";
                SqlCommand comm = new SqlCommand(str1, connection);
                comm.Parameters.AddWithValue("@AgentCode", totalvisit.AgentCode);
                int totalVisits = (int)comm.ExecuteScalar();
                connection.Close();
                return totalVisits;


            }
            catch (Exception ex)
            {
                // Return error message if an exception occurs
                return "Error: " + ex.Message;
            }
        }
        public class TotalCustVisit
        {
            public string AgentCode { get; set; }
        }
        [Route("TotalCustomers")]
        [HttpPost]
        public object TotalCustomer(TotalCustVisit TotalCustomer)
        {
            try
            {
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                connection.Open();
                string str1 = "select COUNT(DISTINCT Cust_Name)  from CustomerVisits WHERE AgentCode=@AgentCode";
                SqlCommand comm = new SqlCommand(str1, connection);
                comm.Parameters.AddWithValue("@AgentCode", TotalCustomer.AgentCode);
                int TotalCustomers = (int)comm.ExecuteScalar();
                connection.Close();
                return TotalCustomers;


            }
            catch (Exception ex)
            {
                // Return error message if an exception occurs
                return "Error: " + ex.Message;
            }
        }

        //.....................................FOR GPAY Transfer start.............................

        [Route("GpayTransferAccountFetch")]
        [HttpPost]
        public object GpayTransferAccountFetch(TransferAccountFetch TransferAccount)
        {
            try
            {
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                connection.Open();

                string query = "SELECT Global_AccNo,Gl_Display_Name FROM Inv_Master_M_Tbl WHERE Br_Code=@Br_Code AND Status='Y'";
                SqlCommand comm = new SqlCommand(query, connection);
                comm.Parameters.AddWithValue("@Br_Code", TransferAccount.Br_Code); // Add AgentCode parameter
                SqlDataReader reader = comm.ExecuteReader();
                List<fetchofficeaccounts> OfficeAccountList = new List<fetchofficeaccounts>();
                while (reader.Read())
                {
                    fetchofficeaccounts officeaccount = new fetchofficeaccounts();
                    officeaccount.AccNo = reader["Global_AccNo"].ToString(); // Assuming there is an AgentCode column in the database
                    officeaccount.AccountName = reader["Gl_Display_Name"].ToString();
                    OfficeAccountList.Add(officeaccount);
                }

                connection.Close();

                // Return the list of fetched customer visits
                return OfficeAccountList;
            }
            catch (Exception ex)
            {
                // Return error message if an exception occurs
                return "Error: " + ex.Message;
            }
        }
        public class TransferAccountFetch
        {
            public string Br_Code { get; set; }
        }
        public class fetchofficeaccounts
        {
            public string AccNo { get; set; }
            public string AccountName { get; set; }
        }

        //.....................................FOR GPAY Transfer End...............................
        // ................................Adsspay Integration start.........................................


        [Route("getCustomerlist")]
        [HttpPost]
        public object getCustomerlistAction(getCustomerlistRequest request)
        {
            string agent_id = request.agent_id;
            string sqlfinal = "";

            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            connection.Open();
            string agentCodeQuery = "SELECT AgentCode FROM Agent_Onboard WHERE AgentName = (SELECT First_Name FROM Gen_UserRegistration_M_Tbl WHERE UserId = @custid)";
            SqlCommand agentCodeCommand = new SqlCommand(agentCodeQuery, connection);
            agentCodeCommand.Parameters.AddWithValue("@custid", agent_id);
            string agentCode = agentCodeCommand.ExecuteScalar()?.ToString();

            DataSet dSet = new DataSet();
            SqlDataAdapter Da = new SqlDataAdapter();
            sqlfinal = @"select DISTINCT u.Cust_Id as CUST_ID,u.Ref_Id AS REFNO,a.Cust_Name as CUSTOMER_NAME,u.Global_Acc_No as ACID,(SELECT TOP 1 ca.Add_Mobile
                           FROM Cust_Address_M_Tbl ca
                           WHERE ca.Cust_Id = u.Cust_Id
                           ORDER BY ca.Add_AddsTypeId) AS MOBILE_NO from Gen_GlobalAccNo_M_Tbl u 
            inner join Cust_Master_M_Tbl a on u.Cust_Id = a.Cust_Id 
            left join Gen_SchemeMaster_P_Tbl b on u.Sch_Code= b.Sch_Code 
            left join Gen_RefCode_M_Tbl r on r.Code = b.Sch_Type 
            left join Gen_RefCode_M_Tbl s on s.Code = b.Sch_Category 
            left join Cust_Address_M_Tbl c on a.Cust_Id = c.Cust_Id 
            left join Gen_BranchRegistration_M_Tbl g on u.Br_Code=g.Branch_Code 
            LEFT JOIN Dep_Master_M_Tbl dm ON dm.Cust_Id = u.Cust_Id

            left join Gen_UserRegistration_M_Tbl q on u.Agent=q.UserId where u.Authorised='Y' AND dm.AgentIncentive =@agentCode and b.Sch_Category in(" + ConfigurationManager.AppSettings["DepositType"] + ")";


            SqlCommand comm = new SqlCommand(sqlfinal, connection);

            comm.Parameters.AddWithValue("@agentCode", agentCode);
            Da.SelectCommand = comm;
            Da.Fill(dSet);
            DataTable DTable = dSet.Tables[0];
            System.Diagnostics.Debug.WriteLine(dSet.Tables[0].Rows.Count);
            if (dSet.Tables[0].Rows.Count <= 0)
                return Json(new { customer_list = new { error = "No results found!" } });
            List<Customerlist> Customerlist = new List<Customerlist>();
            for (int i = 0; i < dSet.Tables[0].Rows.Count; i++)
            {
                Customerlist list = new Customerlist();

                list.CUST_ID = DTable.Rows[i]["CUST_ID"].ToString();
                list.REFNO = DTable.Rows[i]["REFNO"].ToString();
                list.CUST_NAME = DTable.Rows[i]["CUSTOMER_NAME"].ToString();
                list.ACC_NO = DTable.Rows[i]["ACID"].ToString();
                list.MOBILE = DTable.Rows[i]["MOBILE_NO"].ToString();
                Customerlist.Add(list);
            }
            return Json(new { customer_list = new { data = Customerlist } });

        }
        public class getCustomerlistRequest
        {

            public string agent_id { get; set; }


        }


        [Route("Getagentdetails")]
        [HttpGet]
        public object GetagentdetailsAction()
        {
            string sqlfinal = "";

            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            connection.Open();

            DataSet dSet = new DataSet();
            SqlDataAdapter Da = new SqlDataAdapter();
            sqlfinal = @"SELECT UserId, First_Name 
             FROM Gen_UserRegistration_M_Tbl 
             WHERE Status = 'Y' 
             AND User_Role = 'AGNT' order by UserId asc";

            SqlCommand comm = new SqlCommand(sqlfinal, connection);

            Da.SelectCommand = comm;
            Da.Fill(dSet);
            DataTable DTable = dSet.Tables[0];
            System.Diagnostics.Debug.WriteLine(dSet.Tables[0].Rows.Count);
            if (dSet.Tables[0].Rows.Count <= 0)
                return Json(new { Agentlist = new { error = "No results found!" } });
            List<Agentlist> Agentlist = new List<Agentlist>();
            for (int i = 0; i < dSet.Tables[0].Rows.Count; i++)
            {
                Agentlist list = new Agentlist();

                list.Agent_ID = DTable.Rows[i]["UserId"].ToString();
                list.Agent_NAME = DTable.Rows[i]["First_Name"].ToString();
                Agentlist.Add(list);
            }
            return Json(new { Agentlist = new { data = Agentlist } });
        }

        public class Agentlist
        {

            public string Agent_ID;
            public string Agent_NAME;
        }
          //********************Sebin******************************//
        [Route("BranchList")]
[HttpGet]
public object BranchListFunction()
{
    ConnectionClass cc = new ConnectionClass();
    SqlConnection connection = cc.getConnection();

    try
    {
        connection.Open();

        string sql = @"
            SELECT
                Branch_Code,
                Branch_Name,
                Address
            FROM Gen_BranchRegistration_M_Tbl
            ORDER BY Branch_Code";

        SqlDataAdapter da = new SqlDataAdapter(sql, connection);

        DataTable dt = new DataTable();
        da.Fill(dt);

        if (dt.Rows.Count == 0)
        {
            return Json(new { BranchList = new { error = "No results found!" } });
        }

        List<BranchList> branchList = new List<BranchList>();

        foreach (DataRow row in dt.Rows)
        {
            branchList.Add(new BranchList
            {
                Branch_Code = row["Branch_Code"].ToString(),
                Branch_Name = row["Branch_Name"].ToString(),
                Address = row["Address"].ToString()
            });
        }

        return Json(new { BranchList = new { data = branchList } });
    }
    catch (Exception ex)
    {
        return Json(new { BranchList = new { error = ex.Message } });
    }
    finally
    {
        if (connection.State == ConnectionState.Open)
            connection.Close();
    }
}
        public class BranchList
{
    public string Branch_Code { get; set; }
    public string Branch_Name { get; set; }
    public string Address { get; set; }
}
        //********************Sebin******************************//
       
        [Route("RDLoanAgentlist")]
[HttpGet]
   public object RDLoanAgentlistFunction()
{
    ConnectionClass cc = new ConnectionClass();
    SqlConnection connection = cc.getConnection();

    try
    {
        connection.Open();

        string sql = @"
            SELECT
                Emp_Id,
                Brcode,
                Emp_Fname,
                Emp_Lname
            FROM Hr_Employee_M_Tbl
            WHERE Emp_Designation = 'AGENT'
              AND Emp_Status = 'Y'
            ORDER BY Emp_Id ASC";

        SqlDataAdapter da = new SqlDataAdapter(sql, connection);

        DataTable dt = new DataTable();
        da.Fill(dt);

        if (dt.Rows.Count == 0)
        {
            return Json(new { Agentlist = new { error = "No results found!" } });
        }

        List<RDLoanAgentlist> agentList = new List<RDLoanAgentlist>();

        foreach (DataRow row in dt.Rows)
        {
            agentList.Add(new RDLoanAgentlist
            {
                Agent_ID = row["Emp_Id"].ToString(),
                Agent_NAME = row["Emp_Fname"].ToString(),            
                BRANCH_CODE = row["Brcode"].ToString()
            });
        }

        return Json(new { Agentlist = new { data = agentList } });
    }
    finally
    {
        if (connection.State == ConnectionState.Open)
            connection.Close();
    }
}

        public class RDLoanAgentlist
{
    public string Agent_ID { get; set; }
    public string Agent_NAME { get; set; }
    public string BRANCH_CODE { get; set; }
}
    
        //......................................end.......................................................

        [Route("GetDuesList")]
        [HttpGet]
        public IHttpActionResult GetDuesList(string accNo, string asOnDate)
        {
            List<DuesList> duesList = new List<DuesList>();

            try
            {
                using (SqlConnection connection = new ConnectionClass().getConnection())
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("GetCustomerduelist_Adsspay", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        command.Parameters.AddWithValue("@AccNo", accNo);
                        command.Parameters.AddWithValue("@AsOnDate", asOnDate);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataSet dSet = new DataSet();
                            adapter.Fill(dSet);

                            if (dSet.Tables.Count == 0 || dSet.Tables[0].Rows.Count == 0)
                            {
                                return Json(new { DuesList = new { error = "No results found!" } });
                            }

                            foreach (DataRow row in dSet.Tables[0].Rows)
                            {
                                duesList.Add(new DuesList
                                {
                                    AccNo = row["accno"].ToString(),
                                    OpenDate = row["opendate"].ToString(),
                                    InstallAmt = Convert.ToDecimal(row["installamt"]),
                                    DueMonth = row["DueMonth"].ToString(),
                                    DueAmount = Convert.ToDecimal(row["DueAmount"])


                                    // PaymentAmt = row["paymentamt"] != DBNull.Value ? Convert.ToDecimal(row["paymentamt"]) : 0
                                });
                            }
                        }
                    }
                }

                return Json(new { DuesList = new { data = duesList } });
            }
            catch (Exception ex)
            {
                return Json(new { error = "An error occurred while retrieving data.", details = ex.Message });
            }
        }
        public class DuesList
        {
            public string AccNo { get; set; }
            public string OpenDate { get; set; }
            public decimal InstallAmt { get; set; }
            public string DueMonth { get; set; }
            public decimal DueAmount { get; set; }
            //public decimal PaymentAmt { get; set; }

          
        }
        public class DuesList1
        {
            public string AccNo { get; set; }
            public string OpenDate { get; set; }
            public decimal InstallAmt { get; set; }
            public string DueMonth { get; set; }
            public decimal DueAmount { get; set; }
            //public decimal PaymentAmt { get; set; }

            public string CustId { get; set; }
            public string Name { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
        }
        [Route("GetDuesListunderAgent")]
        [HttpGet]
        public IHttpActionResult GetDuesListunderAgent(string agent_id)
        {
            List<DuesList1> duesList1 = new List<DuesList1>();

            try
            {
                using (SqlConnection connection = new ConnectionClass().getConnection())
                {
                    connection.Open();

                    // Get AgentCode based on agent_id
                    string agentCodeQuery = "SELECT AgentCode FROM Agent_Onboard WHERE AgentName = (SELECT First_Name FROM Gen_UserRegistration_M_Tbl WHERE UserId = @custid)";
                    SqlCommand agentCodeCommand = new SqlCommand(agentCodeQuery, connection);
                    agentCodeCommand.Parameters.AddWithValue("@custid", agent_id);
                    string agentCode = agentCodeCommand.ExecuteScalar()?.ToString();

                    if (string.IsNullOrEmpty(agentCode))
                    {
                        return Json(new { error = "Agent not found!" });
                    }

                    // Call stored procedure
                    using (SqlCommand command = new SqlCommand("Getduelistunderagent_Adsspay", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Pass AgentCode as a parameter
                        command.Parameters.AddWithValue("@AgentCode", agentCode);
                        command.Parameters.AddWithValue("@AsOnDate", DateTime.Today);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataSet dSet = new DataSet();
                            adapter.Fill(dSet);

                            if (dSet.Tables.Count == 0 || dSet.Tables[0].Rows.Count == 0)
                            {
                                return Json(new { DuesList = new { error = "No results found!" } });
                            }

                            foreach (DataRow row in dSet.Tables[0].Rows)
                            {
                                duesList1.Add(new DuesList1
                                {
                                    AccNo = row["accno"].ToString(),
                                    OpenDate = row["opendate"].ToString(),
                                    InstallAmt = Convert.ToDecimal(row["installamt"]),
                                    DueMonth = row["DueMonth"].ToString(),
                                    DueAmount = Convert.ToDecimal(row["DueAmount"]),

                                    CustId = row["Cust_Id"].ToString(),
                                    Name = row["Cust_Name"].ToString(),
                                    Phone = row["Add_Mobile"].ToString(),
                                    Email = row["Add_Email"].ToString()
                                });
                            }
                        }
                    }
                }

                return Json(new { DuesList1 = new { data = duesList1 } });
            }
            catch (Exception ex)
            {
                return Json(new { error = "An error occurred while retrieving data.", details = ex.Message });
            }
        }


        //........................................................RDCL.............................................................

        //[Route("RdclGetagentdetails")]
        //[HttpGet]
        //public object RdclGetagentdetailsAction()
        //{
        //    string sqlfinal = "";

        //    ConnectionClass cc = new ConnectionClass();
        //    SqlConnection connection = cc.getConnection();
        //    connection.Open();

        //    DataSet dSet = new DataSet();
        //    SqlDataAdapter Da = new SqlDataAdapter();

        //    sqlfinal = @"SELECT [Emp_Id],[Emp_Fname],Brcode from Hr_Employee_M_Tbl where Emp_Status = 'Y' order by Emp_Id asc";

        //    SqlCommand comm = new SqlCommand(sqlfinal, connection);

        //    Da.SelectCommand = comm;
        //    Da.Fill(dSet);
        //    DataTable DTable = dSet.Tables[0];
        //    System.Diagnostics.Debug.WriteLine(dSet.Tables[0].Rows.Count);
        //    if (dSet.Tables[0].Rows.Count <= 0)
        //        return Json(new { RdclAgentlist = new { error = "No results found!" } });
        //    List<RdclAgentlist> RdclAgentlist = new List<RdclAgentlist>();
        //    for (int i = 0; i < dSet.Tables[0].Rows.Count; i++)
        //    {
        //        RdclAgentlist list = new RdclAgentlist();

        //        list.RdclAgent_ID = DTable.Rows[i]["Emp_Id"].ToString();
        //        list.RdclAgent_NAME = DTable.Rows[i]["Emp_Fname"].ToString();
        //        list.RdclAgent_Branch = DTable.Rows[i]["Brcode"].ToString();
        //        RdclAgentlist.Add(list);
        //    }
        //    return Json(new { Agentlist = new { data = RdclAgentlist } });
        //}

        //public class RdclAgentlist
        //{

        //    public string RdclAgent_ID;
        //    public string RdclAgent_NAME;
        //    public string RdclAgent_Branch;
        //}
        [Route("RdclGetagentdetails")]
        [HttpGet]
        public object RdclGetagentdetailsAction()
        {
            string procName = "QR_RdclGetagentdetails"; 
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            connection.Open();

            DataSet dSet = new DataSet();
            SqlDataAdapter Da = new SqlDataAdapter();

            SqlCommand comm = new SqlCommand(procName, connection);
            comm.CommandType = CommandType.StoredProcedure;

            // 👉 If your procedure has parameters, you can add them like below:
            // comm.Parameters.AddWithValue("@ParamName", value);

            Da.SelectCommand = comm;
            Da.Fill(dSet);
            connection.Close();

            if (dSet.Tables.Count == 0 || dSet.Tables[0].Rows.Count <= 0)
                return Json(new { RdclAgentlist = new { error = "No results found!" } });

            DataTable DTable = dSet.Tables[0];
            List<RdclAgentlist> RdclAgentlist = new List<RdclAgentlist>();

            for (int i = 0; i < DTable.Rows.Count; i++)
            {
                RdclAgentlist list = new RdclAgentlist
                {
                    RdclAgent_ID = DTable.Rows[i]["Emp_Id"].ToString(),
                    RdclAgent_NAME = DTable.Rows[i]["Emp_Fname"].ToString(),
                    RdclAgent_Branch = DTable.Rows[i]["Brcode"].ToString()
                };
                RdclAgentlist.Add(list);
            }

            return Json(new { Agentlist = new { data = RdclAgentlist } });
        }

        public class RdclAgentlist
        {
            public string RdclAgent_ID;
            public string RdclAgent_NAME;
            public string RdclAgent_Branch;
        }
        //[Route("getRdclCustomerunderAgentList")]
        //[HttpPost]
        //public object getRdclCustomerunderAgentList(getRdclCustList request)
        //{
        //    string agent_id = request.agent_id;
        //    string branch_id = request.branch_id;

        //    string sql = "SELECT r.Cust_Id, c.Cust_Name, r.RDCL_GlobalAccNo, g.Sch_Name, g.Sch_Code " +
        //                 "FROM RDCL_Master_M_Tbl r " +
        //                 "INNER JOIN Gen_SchemeMaster_P_Tbl g ON r.Sch_Code = g.Sch_Code " +
        //                 "INNER JOIN Cust_Master_M_Tbl c ON r.Cust_Id = c.Cust_Id " +
        //                 "WHERE g.Sch_Type = 'RDCL_T' AND r.Authorised = 'Y' ";

        //    // Decide condition
        //    if (!string.IsNullOrEmpty(branch_id))
        //    {
        //        sql += "AND r.Br_Code = @branch_id ";
        //    }
        //    else if (!string.IsNullOrEmpty(agent_id))
        //    {
        //        sql += "AND r.RDCL_CollectionAgent = @agent_id ";
        //    }

        //    ConnectionClass cc = new ConnectionClass();
        //    SqlConnection connection = cc.getConnection();
        //    SqlCommand cmd = new SqlCommand(sql, connection);

        //    // Add parameters safely
        //    if (!string.IsNullOrEmpty(branch_id))
        //    {
        //        cmd.Parameters.AddWithValue("@branch_id", branch_id);
        //    }
        //    else if (!string.IsNullOrEmpty(agent_id))
        //    {
        //        cmd.Parameters.AddWithValue("@agent_id", agent_id);
        //    }

        //    // Execute query
        //    SqlDataAdapter da = new SqlDataAdapter(cmd);
        //    DataSet dSet = new DataSet();
        //    da.Fill(dSet);
        //    DataTable DTable = dSet.Tables[0];
        //    System.Diagnostics.Debug.WriteLine(dSet.Tables[0].Rows.Count);
        //    if (dSet.Tables[0].Rows.Count <= 0)
        //        return Json(new { CustomerList = new { error = "No results found!" } });

        //    return Json(new { CustomerList = new { data = DTable } });
        //}

        //public class getRdclCustList
        //{
        //    public string agent_id { get; set; }
        //    public string branch_id { get; set; }


        //}
        [Route("getRdclCustomerunderAgentList")]
        [HttpPost]
        public object getRdclCustomerunderAgentList(getRdclCustList request)
        {
            string agent_id = request.agent_id;
            string branch_id = request.branch_id;
            int pageNumber = request.PageNumber;
            int pageSize = request.PageSize ;
            string custname = request.cust_name;
            string procName = "Get_RDCL_Customer_Under_Agent"; 
            ConnectionClass cc = new ConnectionClass();
            SqlConnection connection = cc.getConnection();
            SqlCommand cmd = new SqlCommand(procName, connection);
            cmd.CommandType = CommandType.StoredProcedure;

            // Add parameters (can pass null if empty)
            cmd.Parameters.AddWithValue("@agent_id", string.IsNullOrEmpty(agent_id) ? (object)DBNull.Value : agent_id);
            cmd.Parameters.AddWithValue("@branch_id", string.IsNullOrEmpty(branch_id) ? (object)DBNull.Value : branch_id);
            cmd.Parameters.AddWithValue("@cust_name", string.IsNullOrEmpty(custname) ? (object)DBNull.Value : custname);

            cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
            cmd.Parameters.AddWithValue("@PageSize", pageSize);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet dSet = new DataSet();
            da.Fill(dSet);

            //if (dSet.Tables.Count == 0 || dSet.Tables[0].Rows.Count <= 0)
            //    return Json(new { CustomerList = new { error = "No results found!" } });

            //DataTable DTable = dSet.Tables[0];

            //return Json(new { CustomerList = new { data = DTable } });
            if (dSet.Tables.Count < 2 || dSet.Tables[1].Rows.Count == 0)
            {
                return Json(new
                {
                    CustomerList = new
                    {
                        error = "No results found!",
                        TotalCount = 0
                    }
                });
            }

            // Extract total count
            int totalCount = Convert.ToInt32(dSet.Tables[0].Rows[0]["TotalCount"]);
            DataTable DTable = dSet.Tables[1];

            return Json(new
            {
                CustomerList = new
                {
                    data = DTable,
                    TotalCount = totalCount
                }
            });
        }

        public class getRdclCustList
        {
            public string agent_id { get; set; }
            public string branch_id { get; set; }
            public int PageNumber { get; set; }
            public int PageSize { get; set; }

            public string cust_name { get; set; }
        }

        [Route("GetRdclDuesListunderAgent")]
        [HttpGet]
        //public IHttpActionResult GetRdclDuesListunderAgent(string agent_id)
        public IHttpActionResult GetRdclDuesList(string agent_id = null, string br_code = null, string acc_no = null, int PageNumber=0,int PageSize=0, string CustName=null)

        {
            List<RDCLDuesList1> RDCLDuesList = new List<RDCLDuesList1>();

            try
            {
                using (SqlConnection connection = new ConnectionClass().getConnection())
                {
                    connection.Open();

                    // Call stored procedure
                    using (SqlCommand command = new SqlCommand("Get_RDCL_DueList_ByDate", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Pass AgentCode as a parameter
                        command.Parameters.AddWithValue("@AsOfDate", DateTime.Today);

                        // Pass others, allow null
                        command.Parameters.AddWithValue("@AgentId", string.IsNullOrEmpty(agent_id) ? (object)DBNull.Value : agent_id);
                        command.Parameters.AddWithValue("@BrCode", string.IsNullOrEmpty(br_code) ? (object)DBNull.Value : br_code);
                        command.Parameters.AddWithValue("@AccountNo", string.IsNullOrEmpty(acc_no) ? (object)DBNull.Value : acc_no);
                        command.Parameters.AddWithValue("@CustName", string.IsNullOrEmpty(CustName) ? (object)DBNull.Value : CustName);
                        command.Parameters.AddWithValue("@PageNumber", PageNumber);
                        command.Parameters.AddWithValue("@PageSize", PageSize);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataSet dSet = new DataSet();
                            adapter.Fill(dSet);

                            if (dSet.Tables.Count == 0 || dSet.Tables[0].Rows.Count == 0)
                            {
                                return Json(new { RDCLDuesList1 = new { error = "No results found!" } });
                            }

                            foreach (DataRow row in dSet.Tables[0].Rows)
                            {
                                RDCLDuesList.Add(new RDCLDuesList1
                                {
                                    AccNo = row["RDCL_GlobalAccNo"].ToString(),
                                    OpenDate = Convert.ToDateTime(row["RDCL_OpeningDate"]).ToString("yyyy-MM-dd"),
                                    InstallAmt = Convert.ToDecimal(row["ExpectedAmount"]),
                                    PaidAmount = row["PaidAmount"].ToString(),
                                    DueAmount = Convert.ToDecimal(row["DueAmount"]),

                                    TotalInstallment = row["ExpectedInstallments"].ToString(),
                                    PaidInstallments = row["PaidInstallments"].ToString(),
                                    DueInstallments = row["DueInstallments"].ToString(),
                                    Cust_Id= row["Cust_Id"].ToString(),
                                    Br_Code = row["Br_Code"].ToString(),
                                    Total_Count = row["TotalCount"].ToString(),
                                    Name = row["Cust_Name"].ToString()
                                   
                                });
                            }
                        }
                    }
                }

                return Json(new { RDCLDuesList1 = new { data = RDCLDuesList } });
            }
            catch (Exception ex)
            {
                return Json(new { error = "An error occurred while retrieving data.", details = ex.Message });
            }
        }
        public class RDCLDuesList1
        {
            public string AccNo { get; set; }
            public string OpenDate { get; set; }
            public decimal InstallAmt { get; set; }
            public string PaidAmount { get; set; }
            public decimal DueAmount { get; set; }
            //public decimal PaymentAmt { get; set; }

            public string TotalInstallment { get; set; }
            public string Name { get; set; }
            public string PaidInstallments { get; set; }
            public string DueInstallments { get; set; }

            public string Cust_Id { get; set; }
            public string Br_Code { get; set; }

            public string Total_Count{ get; set; }
        }

        [Route("RDCLTransaction")]
        public object RDCLTransaction(RDCLTransactionRequest request)
        {
            string acno = request.account_no;
            string deposit_amount = request.deposit_amount;
            string bank_account_no = request.bank_account_no;
            string TranType = request.TranType;
            if (TranType== "Transfer")
            {
                bank_account_no = "00001028";
            }
            if (deposit_amount == "")
                return Json(new { receipt = new { error = new { status = "N", msg = "Enter Deposit Amount!" } } });
            int dep = Convert.ToInt32(deposit_amount);
            string ReturnMessage;
            string ReturnID;
            string ReturnStatus;
            double tempamt = 0;
            double.TryParse(deposit_amount, out tempamt);
            int pbal = 0;
            int ibal = 0;
            int pibal = 0;
            string Time;
            string Date;
            string ac;
            string AccNo;
            string trans;

            string maskedAccNo = "";
            string TranID = "";
            string name = "";
            string mobile = "";
            string maskedMobile = "";
            string oldBalance = "";
            float currentBalance = 0;
            string depositDate = "";
           
            if (acno != "")
            {
                processManager pm = new processManager();
                ConnectionClass cc = new ConnectionClass();
                SqlConnection connection = cc.getConnection();
                string sql = "select r.*,g.*,cm.Cust_Name,  ca.Add_Mobile FROM RDCL_Master_M_Tbl r INNER JOIN Gen_SchemeMaster_P_Tbl g ON r.Sch_Code = g.Sch_Code INNER JOIN Cust_Master_M_Tbl cm ON r.Cust_Id = cm.Cust_Id INNER JOIN Cust_Address_M_Tbl ca ON r.Cust_Id = ca.Cust_Id WHERE g.Sch_Type = 'RDCL_T' AND r.RDCL_GlobalAccNo =@acno";
                SqlCommand comm = new SqlCommand(sql, connection);
                comm.Parameters.AddWithValue("@acno", acno);
                DataSet dSet = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = comm;
                da.Fill(dSet);
                if (dSet.Tables[0].Rows.Count <= 0)
                    return Json(new { receipt = new { error = new { status = "N", msg = "Account Number Does Not Exist!" } } });
                DataTable dtbl = dSet.Tables[0];
                DataTable gltable = new DataTable();
                try
                {
                    SqlCommand cmm = new SqlCommand();
                    cmm = new SqlCommand("Gen_TranAccountNo_Select_Sp", connection);
                    cmm.Parameters.AddWithValue("@Scheme", dtbl.Rows[0]["Sch_Code"].ToString());
                    cmm.Parameters.AddWithValue("@AccNo", acno);
                    cmm.Parameters.AddWithValue("@Subtrantype", "Cr");
                    cmm.Parameters.AddWithValue("@Type", dtbl.Rows[0]["RDCL_CollectionType"].ToString());
                    cmm.Parameters.AddWithValue("@Flag", "Glcode_App");

                    SqlDataAdapter sdr = new SqlDataAdapter();
                    sdr.SelectCommand = cmm;
                    sdr.SelectCommand.CommandType = CommandType.StoredProcedure;
                    sdr.Fill(gltable);

                }
                catch (Exception ex)
                {
                    throw ex;
                }

                DataSet dSet1 = null;
                try
                {
                    ConnectionClass cc1 = new ConnectionClass();

                    sql = "select isnull(sum(cash+Transfer),0) AS particulars,(SELECT ISNULL(SUM(InstallmentAmount), 0) FROM Gen_Scheme_RDCL_P_Tbl WHERE Sch_Code =(select Sch_Code from RDCL_Master_M_Tbl where RDCL_GlobalAccNo=@acno)) AS Balance from Gen_Tran_T_Tbl gt where gt.Acc_No=@acno and gt.Gl_Code=(select Acc_Code from RDCL_Master_M_Tbl where RDCL_GlobalAccNo=@acno) and gt.Authorised='Y'";

                    SqlCommand comm1 = new SqlCommand(sql, connection);
                    comm1.Parameters.AddWithValue("@acno", acno);

                    dSet1 = new DataSet();
                    SqlDataAdapter da2 = new SqlDataAdapter();
                    da2.SelectCommand = comm1;
                    da2.Fill(dSet1);
                    if (dSet1.Tables[0].Rows.Count <= 0)
                        return Json(new { Status = 0, error = "Account Number Does Not Exist!" });
                    DataTable dTable1 = dSet1.Tables[0];
               


                    string sql1 = "select p.Sch_PrincipleAcc  from Gen_SchemeMaster_P_Tbl p inner join RDCL_Master_M_Tbl m on p.Sch_Code=m.Sch_Code where m.RDCL_GlobalAccNo=@acno";
                    SqlCommand sqc = new SqlCommand(sql1, connection);
                    sqc.Parameters.AddWithValue("@acno", acno);
                    DataSet dst = new DataSet();
                    SqlDataAdapter da1 = new SqlDataAdapter();
                    da1.SelectCommand = sqc;
                    da1.Fill(dst);
                    DataTable dt4 = dst.Tables[0];
                    string Principal = dt4.Rows[0]["Sch_PrincipleAcc"].ToString();
                    
                    for (int i = (dTable1.Rows.Count - 1); i >= 0; i--)
                    {

                        for (int k = (gltable.Rows.Count - 1); k >= 0; k--)
                        {
                            string glcode = gltable.Rows[k]["Glcode"].ToString();

                            if (glcode == Principal)
                            {
                                gltable.Rows[k]["Cash"] = tempamt;

                            }

                        }
                    }
                    decimal principle = Convert.ToDecimal(dSet1.Tables[0].Rows[0]["particulars"]);
                    decimal Balance = Convert.ToDecimal(dSet1.Tables[0].Rows[0]["Balance"]);
                    int pcr = (int)(principle + Convert.ToDecimal(tempamt));
                    pbal = (int)(Balance - Convert.ToDecimal(pcr));

                }

                catch
                {
                }
                DataTable dat = new DataTable();
                dat.Columns.Add("Particular");
                dat.Rows.Add("");

                dat.Columns.Add("Current Receipt");
                dat.Rows[0]["Particular"] = "Principal Amount";
                dat.Rows[0]["Current Receipt"] = tempamt;
                if (WebConfigurationManager.AppSettings["EnableSuspTrans"].ToString() == "Yes")
                {
                    //--------
                    string VrNo = "", Temp_VrNo = "";
                    string getVno = "select  (select [Next_AccNo]  from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='VoucherNo') as 'Vrno',(select [Next_AccNo]  from Gen_NextNo_M_Tbl where Br_Code=@Brcode and NextType_Code='TempVoucherNo') as 'TempVrNo'";
                    SqlCommand Vcm = new SqlCommand(getVno, connection);
                    Vcm.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                    DataSet V_dst = new DataSet();
                    SqlDataAdapter dat_V = new SqlDataAdapter();
                    dat_V.SelectCommand = Vcm;
                    dat_V.Fill(V_dst);
                    DataTable VrNoTbl = V_dst.Tables[0];
                    if (VrNoTbl.Rows.Count > 0)
                    {
                        VrNo = VrNoTbl.Rows[0]["Vrno"].ToString();
                        Temp_VrNo = VrNoTbl.Rows[0]["TempVrNo"].ToString();
                    }
                    //-----------------
                    string GLCODE = "";
                    for (int n = 0; gltable.Rows.Count > n; n++)
                    {
                        float cash = float.Parse(gltable.Rows[n]["Cash"].ToString());
                        if (cash > 0)
                            GLCODE = gltable.Rows[n]["Glcode"].ToString();
                    }
                    //------------------------
                    trans = "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acno, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcode,@Glcode,@vrno,@particular,@trfunction,@efdate,@transubtype,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)"; // "INSERT INTO acc_transactions (TRAN_ID,TRAN_DATE,ACID,TRAN_AMT,TRAN_TYPE,TRAN_SUB_TYPE,TRAN_PARTICULAr,BALANCE,ENTRY_USER_ID,ENTRY_DATE,BR_CODE,SOL_ID,ACC_TYPE,ACNO,TRN_MODE,ACC_NAME,DEL_FLG) VALUES (@tranid,@trandate,@acid,@amount,@trantype,@transubtype,@particular,@balance,@agentid,@entrydate, @brcode,@solid,@acctype,@acno,@trnmode,@name,@S)";                                                                                                                                                                                                                                                                   //string trans = pm.getprocessqrystring("transaction");
                    trans = trans + " ; " + "INSERT INTO Gen_Tran_T_Tbl (Is_AgentTrans,Transfer,Tran_No,Acc_No, Tr_Date, Agent_Code, Cash, Transacted_Date,Balance,Br_Code,Tran_Type,Sch_Code,Gl_Code,Vr_No,Narration,Tran_Function,Effective_Date,Sub_TranType,Temp_vr_no,Origin_br_code,Maker_Id,Is_IB,Making_Time,Authorised,Editable) VALUES(@Is_AgentTrans,@Transfer,@tranid,@acnoTr, @trandate, @agentid, @amount, @entrydate,@balance,@brcode,@trantype,@schcodeTr,@GlcodeTr,@vrno,@particular,@trfunction,@efdate,@transubtypeTr,@tvrno,@obrcode,@mid,@isib,@mtime,@authr,@edit)";

                    SqlCommand com_T = new SqlCommand(trans, connection);

                    string acnoTr = "", GlcodeTr = "", schcodeTr = "", agent_id = request.Agent_Id;
                    string TranNo = "", TranNo_T = "";
                    if (agent_id != "" && agent_id != "NULL")
                    {
                        string usr = "select y.Acc_Agent,gl.Gl_Code,gl.Sch_Code from Gen_UserRegistration_M_Tbl x inner join Hr_Employee_M_Tbl y on x.Employee=y.Emp_Id inner join GeneralAccount_Master_M_Tbl gl on gl.GlobalAccNo=y.Acc_Agent where UserId=@usr";
                        SqlCommand cm = new SqlCommand(usr, connection);
                        cm.Parameters.AddWithValue("@usr", agent_id);
                        DataSet T_dst = new DataSet();
                        SqlDataAdapter dat_T = new SqlDataAdapter();
                        dat_T.SelectCommand = cm;
                        dat_T.Fill(T_dst);
                        DataTable agentname = T_dst.Tables[0];
                        if (agentname.Rows.Count > 0)
                        {
                            acnoTr = agentname.Rows[0]["Acc_Agent"].ToString();
                            GlcodeTr = agentname.Rows[0]["Gl_Code"].ToString();
                            schcodeTr = agentname.Rows[0]["Sch_Code"].ToString();
                        }
                    }

                    TranNo = "RDCL" + "-" + ComManagerClass.getRandomNo() + "-" + dtbl.Rows[0]["Br_Code"].ToString() + "-" + dtbl.Rows[0]["Sch_Code"].ToString();
                    //TranNo_T = "LONM" + "-" + ComManagerClass.getRandomNo() + "-" + dtbl.Rows[0]["Br_Code"].ToString() + "-" + schcodeTr;

                    com_T.Parameters.AddWithValue("@Is_AgentTrans", "Y");
                    com_T.Parameters.AddWithValue("@Transfer", deposit_amount);
                    com_T.Parameters.AddWithValue("@tranid", TranNo);
                    com_T.Parameters.AddWithValue("@tranid_T", "");
                    com_T.Parameters.AddWithValue("@acno", acno);
                    com_T.Parameters.AddWithValue("@trandate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@agentid", agent_id);
                    com_T.Parameters.AddWithValue("@amount", deposit_amount);
                    com_T.Parameters.AddWithValue("@entrydate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@balance", pbal);
                    com_T.Parameters.AddWithValue("@brcode", dtbl.Rows[0]["Br_Code"].ToString());
                    com_T.Parameters.AddWithValue("@trantype", "T");
                    com_T.Parameters.AddWithValue("@schcode", dtbl.Rows[0]["Sch_Code"].ToString());
                    com_T.Parameters.AddWithValue("@Glcode", GLCODE); //?
                    com_T.Parameters.AddWithValue("@vrno", VrNo); //?
                    com_T.Parameters.AddWithValue("@particular", "");
                    com_T.Parameters.AddWithValue("@trfunction", "RDCL");
                    com_T.Parameters.AddWithValue("@efdate", DateTime.Now);
                    com_T.Parameters.AddWithValue("@transubtype", "Cr"); // Cr Dr
                    com_T.Parameters.AddWithValue("@tvrno", Temp_VrNo); //?
                    com_T.Parameters.AddWithValue("@obrcode", dtbl.Rows[0]["Br_Code"].ToString());
                    com_T.Parameters.AddWithValue("@mid", agent_id);
                    com_T.Parameters.AddWithValue("@isib", "N");
                    com_T.Parameters.AddWithValue("@mtime", DateTime.Now);
                    com_T.Parameters.AddWithValue("@authr", "Y");
                    com_T.Parameters.AddWithValue("@edit", "Y");

                    com_T.Parameters.AddWithValue("@acnoTr", acnoTr);
                    com_T.Parameters.AddWithValue("@schcodeTr", schcodeTr);
                    com_T.Parameters.AddWithValue("@GlcodeTr", GlcodeTr);
                    com_T.Parameters.AddWithValue("@transubtypeTr", "Dr");

                    int i = com_T.ExecuteNonQuery();
                    connection.Close();
                    if (i > 0)
                    {
                        string update_vr = "UPDATE Gen_NextNo_M_Tbl SET Next_AccNo=(@Voucherno+1) where NextType_Code='VoucherNo' and Br_Code=@Brcode";
                        update_vr = update_vr + " ; " + " UPDATE Gen_NextNo_M_Tbl SET Next_AccNo = (@Tempvrno + 1) where NextType_Code = 'TempVoucherNo' and Br_Code = @Brcode";
                        SqlCommand com_update_vr = new SqlCommand(update_vr, connection);
                        com_update_vr.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                        com_update_vr.Parameters.AddWithValue("@Voucherno", VrNo);
                        com_update_vr.Parameters.AddWithValue("@Tempvrno", Temp_VrNo);
                        com_update_vr.ExecuteNonQuery();
                    }
                    Date = DateTime.Now.ToString("dd-MM-yyyy");
                    Time = DateTime.Now.ToString("hh:mm:ss");
                    ac = "xxxx" + acno;
                    AccNo = "xxxx" + ac.Substring((ac.Length - 4), 4);

                }


                if (TranType == "Transfer")
                {
                    try
                    {
                        string drGlCode = "";
                        string crGlCode = "";
                        string drSchCode = "";
                        string crSchCode = "";
                        if (dtbl.Rows.Count > 0)
                        {
                            crSchCode = dtbl.Rows[0]["Sch_Code"].ToString();
                        }

                        //// Extract Cr (Credit) Scheme Code (Second Row if available)
                        //if (dtbl.Rows.Count > 1)
                        //{
                        //    crSchCode = dtbl.Rows[1]["Sch_Code"].ToString(); // Assuming Credit entry exists in the second row
                        //}
                        string scheme = "SELECT Sch_Code FROM Inv_Master_M_Tbl WHERE Global_AccNo = @BankAccNo";
                        SqlCommand cm = new SqlCommand(scheme, connection);
                        cm.Parameters.AddWithValue("@BankAccNo", request.bank_account_no);

                        SqlDataAdapter dat_T = new SqlDataAdapter(cm);
                        DataSet T_dst = new DataSet();
                        dat_T.Fill(T_dst);

                        string sch_code = string.Empty; // Default value

                        if (T_dst.Tables.Count > 0 && T_dst.Tables[0].Rows.Count > 0)
                        {
                            drSchCode = T_dst.Tables[0].Rows[0]["Sch_Code"].ToString();
                        }

                        // Now you have the Sch_Code in sch_code variable


                        // Initialize Amount Table
                        DataTable AmountTable = new DataTable();
                        AmountTable.Columns.Add("Sl_No", typeof(int));
                        AmountTable.Columns.Add("SubTranType", typeof(string));
                        AmountTable.Columns.Add("SubTranTypeCode", typeof(string));
                        AmountTable.Columns.Add("Acc_No", typeof(string));
                        AmountTable.Columns.Add("Scheme", typeof(string));
                        AmountTable.Columns.Add("Particulars", typeof(string));
                        AmountTable.Columns.Add("Instrument_Type", typeof(string));
                        AmountTable.Columns.Add("Instrument_TypeCode", typeof(string));
                        AmountTable.Columns.Add("Instrument_No", typeof(string));
                        AmountTable.Columns.Add("InstrumentDate", typeof(DateTime));
                        AmountTable.Columns.Add("Amount", typeof(float));
                        AmountTable.Columns.Add("Share_No", typeof(int));
                        AmountTable.Rows.Add(1, "Payment/Debit", "Dr", bank_account_no, dtbl.Rows[0]["Sch_Code"].ToString(), "", "Voucher", "VOU", "", DateTime.Today, (float)Convert.ToDecimal(deposit_amount), 0);
                        AmountTable.Rows.Add(2, "Receipt/Credit", "Cr", acno, dtbl.Rows[0]["Sch_Code"].ToString(), "", "Voucher", "VOU", "", DateTime.Today, (float)Convert.ToDecimal(deposit_amount), 0);

                        //string getGLDetails = "SELECT a.GL_Code, a.GL_Name FROM Gen_GLHeadMaster_M_Tbl a " +
                        //                      "INNER JOIN Inv_Master_M_Tbl b ON a.GL_Code = b.Gl_Code " +
                        //                      "WHERE b.Global_AccNo = @BankAccNo";


                        string getGLDetails = "SELECT a.GL_Code, a.GL_Name FROM Gen_GLHeadMaster_M_Tbl a " +
                                             "INNER JOIN GeneralAccount_Master_M_Tbl b ON a.GL_Code = b.Gl_Code " +
                                             "WHERE b.GlobalAccNo = @BankAccNo";

                        SqlCommand glCmd = new SqlCommand(getGLDetails, connection);
                        glCmd.Parameters.AddWithValue("@BankAccNo", bank_account_no);
                        DataSet glDataSet = new DataSet();
                        SqlDataAdapter glAdapter = new SqlDataAdapter(glCmd);
                        glAdapter.Fill(glDataSet);

                        DataTable GlSlnoTable = new DataTable();
                        GlSlnoTable.Columns.Add("Sl_No", typeof(int));
                        GlSlnoTable.Columns.Add("Gl_Code", typeof(string));
                        GlSlnoTable.Columns.Add("Gl_Name", typeof(string));
                        GlSlnoTable.Columns.Add("SubTranType", typeof(string));
                        GlSlnoTable.Columns.Add("Cash", typeof(float));
                        GlSlnoTable.Columns.Add("Transfer", typeof(float));

                        // Add Debit Entry (Dr) from Query Results
                        if (glDataSet.Tables.Count > 0 && glDataSet.Tables[0].Rows.Count > 0)
                        {
                            DataRow drEntry = glDataSet.Tables[0].Rows[0];
                            drGlCode = drEntry["GL_Code"].ToString(); // Store Dr GL Code
                            GlSlnoTable.Rows.Add(1, drEntry["GL_Code"].ToString(), drEntry["GL_Name"].ToString(), "Dr", 0, deposit_amount);
                        }

                        // Construct Credit Entries (Cr) from gltable
                        for (int n = 0; n < gltable.Rows.Count; n++)
                        {
                            float cash = float.Parse(gltable.Rows[n]["Cash"].ToString());
                            string type = gltable.Rows[n]["CreditDebit"].ToString(); // Assuming this column exists

                            if (cash > 0 && type.Equals("Cr", StringComparison.OrdinalIgnoreCase))
                            {
                                crGlCode = gltable.Rows[n]["Glcode"].ToString();
                                GlSlnoTable.Rows.Add(2, gltable.Rows[n]["Glcode"].ToString(), gltable.Rows[n]["DisplayName"].ToString(), "Cr", 0, deposit_amount);
                            }
                        }
                        SqlCommand cmd = new SqlCommand("Gen_PrepaidCard_Sp", connection);

                        cmd.Parameters.AddWithValue("@Flag", "FUND_TRANSFER");
                        cmd.Parameters.AddWithValue("@Card_CorpCode", "");
                        cmd.Parameters.AddWithValue("@AccNo", "");
                        cmd.Parameters.AddWithValue("@DemandDate", "");
                        cmd.Parameters.AddWithValue("@CustId", "");
                        cmd.Parameters.AddWithValue("@MobNo", "");
                        cmd.Parameters.AddWithValue("@KitID", "");
                        //cmd.Parameters.AddWithValue("@CardRefNo", "");
                        cmd.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                        cmd.Parameters.AddWithValue("@PageNo", "");
                        cmd.Parameters.AddWithValue("@NoOfRows", "");
                        cmd.Parameters.AddWithValue("@Amount", deposit_amount);
                        cmd.Parameters.AddWithValue("@AccNoDr", bank_account_no);
                        cmd.Parameters.AddWithValue("@AccNoCr", acno);
                        cmd.Parameters.AddWithValue("@SubTranType", "Cr");

                        cmd.Parameters.AddWithValue("@DrGlCode", drGlCode);
                        cmd.Parameters.AddWithValue("@CrGlCode", crGlCode);
                        cmd.Parameters.AddWithValue("@DrSchcode", drSchCode);
                        cmd.Parameters.AddWithValue("@CrSchcode", crSchCode);

                        cmd.Parameters.AddWithValue("@MakerId", dtbl.Rows[0]["MakerID"].ToString());
                        cmd.Parameters.AddWithValue("@Makingtime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@CheckerId", dtbl.Rows[0]["CheckerID"].ToString());
                        cmd.Parameters.AddWithValue("@Checkingtime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Agentcode", request.Agent_Id);
                        string agent_id = request.Agent_Id;
                        // string agent_id = request.Agent_Id;
                        if (!string.IsNullOrEmpty(agent_id) && agent_id != "NULL")
                        {
                            using (SqlCommand cmAgent = new SqlCommand("SELECT First_Name FROM Gen_UserRegistration_M_Tbl WHERE UserId=@usr", connection))
                            {
                                cmAgent.Parameters.AddWithValue("@usr", agent_id);
                                using (SqlDataAdapter dat1 = new SqlDataAdapter(cmAgent))
                                {
                                    DataTable agentname = new DataTable();
                                    dat1.Fill(agentname);
                                    if (agentname.Rows.Count > 0)
                                    {
                                        cmd.Parameters.AddWithValue("@Narration", "Agent Transaction - " + agentname.Rows[0]["First_Name"].ToString());
                                    }
                                    else
                                    {
                                        cmd.Parameters.AddWithValue("@Narration", "Agent Transaction");
                                    }
                                }
                            }
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Narration", "Agent Transaction");
                        }
                        cmd.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();
                        connection.Open();
                        string getTranIdSql = @"SELECT Tran_No
                            FROM Gen_Tran_T_Tbl 
                           where Authorised='Y' and Acc_No = @AccNo  order by Sl_No desc";

                        SqlCommand cmdGetTranId = new SqlCommand(getTranIdSql, connection);
                        cmdGetTranId.Parameters.AddWithValue("@AccNo", acno);
                        cmdGetTranId.Parameters.AddWithValue("@Amount", deposit_amount);

                        object tranNoObj = cmdGetTranId.ExecuteScalar();
                        TranID = tranNoObj != null ? tranNoObj.ToString() : "";
                        connection.Close();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }


                else
                {
                    try
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd = new SqlCommand("Gen_Tran_Manager_Sp", connection);
                        cmd.Parameters.AddWithValue("@Accno", acno);
                        cmd.Parameters.AddWithValue("@Cash", deposit_amount);
                        cmd.Parameters.AddWithValue("@Brcode", dtbl.Rows[0]["Br_Code"].ToString());
                        cmd.Parameters.AddWithValue("@Schcode", dtbl.Rows[0]["Sch_Code"].ToString());
                        cmd.Parameters.AddWithValue("@Balance", pbal);
                        cmd.Parameters.AddWithValue("@Trdate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Transacteddate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Effectivedate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@TranType", "C");
                        cmd.Parameters.AddWithValue("@SubTranType", "Cr");
                        cmd.Parameters.AddWithValue("@IntUpto", DateTime.Now);
                        cmd.Parameters.AddWithValue("@TranFunction", "RDCL");
                        cmd.Parameters.AddWithValue("@IsAgentTrans", "Y");
                        cmd.Parameters.AddWithValue("@Agentcode", request.Agent_Id); 
                        cmd.Parameters.AddWithValue("@Editable", "Y");
                        cmd.Parameters.AddWithValue("@Authorised", "Y");
                        cmd.Parameters.AddWithValue("@MakerId", dtbl.Rows[0]["MakerID"].ToString());
                        cmd.Parameters.AddWithValue("@Makingtime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@CheckerId", dtbl.Rows[0]["CheckerID"].ToString());
                        cmd.Parameters.AddWithValue("@Checkingtime", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Amount", deposit_amount);
                        cmd.Parameters.AddWithValue("@GlTable", gltable);
                        cmd.Parameters.AddWithValue("@flag", "INSERT");
                        cmd.Parameters.AddWithValue("@IntBal", ibal);
                        cmd.Parameters.AddWithValue("@PenalIntBal", pibal);

                        Date = DateTime.Now.ToString("dd-MM-yyyy");
                        Time = DateTime.Now.ToString("hh:mm:ss");
                        ac = "xxxx" + acno;
                        AccNo = "xxxx" + ac.Substring((ac.Length - 4), 4);

                        SqlParameter returnParameter = cmd.Parameters.Add("@ReturnID", SqlDbType.NVarChar, 50);
                        returnParameter.Direction = ParameterDirection.Output;
                        SqlParameter returnParameter1 = cmd.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 100);
                        returnParameter1.Direction = ParameterDirection.Output;
                        SqlParameter returnParameter2 = cmd.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 2);
                        returnParameter2.Direction = ParameterDirection.Output;
                        cmd.CommandType = CommandType.StoredProcedure;
                        connection.Open();
                        cmd.ExecuteNonQuery();

                        ReturnMessage = returnParameter1.Value == null ? "" : (string)returnParameter1.Value;
                        ReturnID = returnParameter.Value == null ? "" : (string)returnParameter.Value;
                        ReturnStatus = returnParameter2.Value == null ? "" : (string)returnParameter2.Value;
                        connection.Close();
                        connection.Open();
                        string getTranIdSql = @"SELECT Tran_No
                            FROM Gen_Tran_T_Tbl 
                           where Authorised='Y' and Acc_No = @AccNo  order by Sl_No desc";

                        SqlCommand cmdGetTranId = new SqlCommand(getTranIdSql, connection);
                        cmdGetTranId.Parameters.AddWithValue("@AccNo", acno);
                        cmdGetTranId.Parameters.AddWithValue("@Amount", deposit_amount);

                        object tranNoObj = cmdGetTranId.ExecuteScalar();
                        TranID = tranNoObj != null ? tranNoObj.ToString() : "";

                        connection.Close();
                    }

                    catch (Exception ex)
                    {

                        throw ex;
                    }
                }
                maskedAccNo = "xxxx" + acno.Substring(acno.Length - 4, 4);
                //TranID = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ReturnID;
                name = dtbl.Rows[0]["Cust_Name"].ToString();
                mobile = dtbl.Rows[0]["Add_Mobile"].ToString();
                maskedMobile = "xxxxxx" + mobile.Substring(mobile.Length - 3, 3);
                oldBalance = pbal.ToString();
                currentBalance = Convert.ToSingle(pbal) + Convert.ToSingle(deposit_amount);
                depositDate = DateTime.Now.ToString("dd-MM-yyyy hh:mm tt");

                if (dtbl.Rows[0]["RDCL_Status"].ToString() == "C")
                {
                    return Json(new { receipt = new { Closed = new { status = "N", msg = "Loan Already Closed" } } });
                }
                else
                {
                    // return Json(new { receipt = new { data = new { status = "Y", msg = "Success" } } });
                    return Json(new
                    {
                        status = 1,
                        receipt = new
                        {
                            ACC_NO = maskedAccNo,
                            TRAN_ID = TranID,
                            NAME = name,
                            MOBILE = maskedMobile,
                            OLD_BALANCE = oldBalance,
                            DEPOSIT_AMOUNT = deposit_amount,
                            CURRENT_BALANCE = currentBalance,
                            DEPOSIT_DATE = depositDate
                        }
                    });

                }
            }
            return Json(new { receipt = new { error = new { status = "N", msg = "Account number cannot be empty!" } } });
        }

        public class RDCLTransactionRequest
        {
            public string account_no { get; set; }
            public string deposit_amount { get; set; }
            public string Agent_Id { get; set; }
            public string bank_account_no { get; set; }
            public string TranType { get; set; }

        }


        [Route("getRDCustomerunderAgentList")]
        [HttpPost]
        public IHttpActionResult getRDCustomerunderAgentList(getRDCustList request)
        {
            // 🔴 Null check
            if (request == null)
            {
                return BadRequest("Request body is required");
            }

            // 🔴 Validation
            if (string.IsNullOrWhiteSpace(request.agent_id) 
                //||
                //string.IsNullOrWhiteSpace(request.branch_id) ||
                //request.PageNumber <= 0 ||
                //request.PageSize <= 0
                )
            {
                return BadRequest("Invalid parameters");
            }

            string procName = "Get_RD_Customer_Under_Agent";

            try
            {
                ConnectionClass cc = new ConnectionClass();

                using (SqlConnection connection = cc.getConnection())
                using (SqlCommand cmd = new SqlCommand(procName, connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Parameters
                    cmd.Parameters.Add("@agent_id", SqlDbType.VarChar)
                        .Value = request.agent_id;

                    cmd.Parameters.Add("@branch_id", SqlDbType.VarChar)
                        .Value = request.branch_id;

                    cmd.Parameters.Add("@cust_name", SqlDbType.VarChar)
                        .Value = string.IsNullOrEmpty(request.cust_name)
                            ? (object)DBNull.Value
                            : request.cust_name;

                    cmd.Parameters.Add("@PageNumber", SqlDbType.Int)
                        .Value = request.PageNumber;

                    cmd.Parameters.Add("@PageSize", SqlDbType.Int)
                        .Value = request.PageSize;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet dSet = new DataSet();
                    da.Fill(dSet);

                    // 🔴 No results
                    if (dSet.Tables.Count < 2 || dSet.Tables[1].Rows.Count == 0)
                    {
                        return Ok(new
                        {
                            CustomerList = new
                            {
                                error = "No results found!",
                                TotalCount = 0
                            }
                        });
                    }

                    int totalCount = Convert.ToInt32(dSet.Tables[0].Rows[0]["TotalCount"]);
                    DataTable dataTable = dSet.Tables[1];

                    // ✅ Success
                    return Ok(new
                    {
                        CustomerList = new
                        {
                            data = dataTable,
                            TotalCount = totalCount
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        public class getRDCustList
        {
            public string agent_id { get; set; }
            public string branch_id { get; set; }
            public int PageNumber { get; set; }
            public int PageSize { get; set; }

            public string cust_name { get; set; }
        }

        [Route("GetRDDuesListunderAgent")]
        [HttpGet]
        //public IHttpActionResult GetRDDuesListunderAgent(string agent_id)
        public IHttpActionResult GetRDDuesList(string agent_id = null, string br_code = null, string acc_no = null, int PageNumber = 0, int PageSize = 0, string CustName = null)

        {
            List<RDDuesList1> RDDuesList = new List<RDDuesList1>();

            try
            {
                using (SqlConnection connection = new ConnectionClass().getConnection())
                {
                    connection.Open();

                    // Call stored procedure
                    using (SqlCommand command = new SqlCommand("Get_RD_DueList_ByDate", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Pass AgentCode as a parameter
                        command.Parameters.AddWithValue("@AsOfDate", DateTime.Today);

                        // Pass others, allow null
                        command.Parameters.AddWithValue("@AgentId", string.IsNullOrEmpty(agent_id) ? (object)DBNull.Value : agent_id);
                        command.Parameters.AddWithValue("@BrCode", string.IsNullOrEmpty(br_code) ? (object)DBNull.Value : br_code);
                        command.Parameters.AddWithValue("@AccountNo", string.IsNullOrEmpty(acc_no) ? (object)DBNull.Value : acc_no);
                        command.Parameters.AddWithValue("@CustName", string.IsNullOrEmpty(CustName) ? (object)DBNull.Value : CustName);
                        command.Parameters.AddWithValue("@PageNumber", PageNumber);
                        command.Parameters.AddWithValue("@PageSize", PageSize);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataSet dSet = new DataSet();
                            adapter.Fill(dSet);

                            if (dSet.Tables.Count == 0 || dSet.Tables[0].Rows.Count == 0)
                            {
                                return Json(new { RDDuesList1 = new { error = "No results found!" } });
                            }

                            foreach (DataRow row in dSet.Tables[0].Rows)
                            {
                                RDDuesList.Add(new RDDuesList1
                                {
                                    AccNo = row["DEP_GlobalAccNo"].ToString(),
                                    OpenDate = Convert.ToDateTime(row["Dep_DepDate"]).ToString("yyyy-MM-dd"),
                                    InstallAmt = Convert.ToDecimal(row["ExpectedAmount"]),
                                    PaidAmount = row["PaidAmount"].ToString(),
                                    DueAmount = Convert.ToDecimal(row["DueAmount"]),

                                    TotalInstallment = row["ExpectedInstallments"].ToString(),
                                    PaidInstallments = row["PaidInstallments"].ToString(),
                                    DueInstallments = row["DueInstallments"].ToString(),
                                    Cust_Id = row["Cust_Id"].ToString(),
                                    Br_Code = row["Br_Code"].ToString(),
                                    Total_Count = row["TotalCount"].ToString(),
                                    Name = row["Cust_Name"].ToString()

                                });
                            }
                        }
                    }
                }

                return Json(new { RDDuesList1 = new { data = RDDuesList } });
            }
            catch (Exception ex)
            {
                return Json(new { error = "An error occurred while retrieving data.", details = ex.Message });
            }
        }
  
        public class RDDuesList1
        {
            public string AccNo { get; set; }
            public string OpenDate { get; set; }
            public decimal InstallAmt { get; set; }
            public string PaidAmount { get; set; }
            public decimal DueAmount { get; set; }
            //public decimal PaymentAmt { get; set; }

            public string TotalInstallment { get; set; }
            public string Name { get; set; }
            public string PaidInstallments { get; set; }
            public string DueInstallments { get; set; }

            public string Cust_Id { get; set; }
            public string Br_Code { get; set; }

            public string Total_Count { get; set; }
        }


        //.........................................................................................................................


    }

}

//............................................................... Athira End..........................................................................................................


