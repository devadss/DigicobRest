using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DigiCobREST.API_Support_Class
{
    public class CustomerManager
    {
        DataSet _dummy = new DataSet();

        SqlConnection conn = ConnectionClass.getConnection();

        public string Cust_Id { get; set; }
        public string Br_Code { get; set; }
        public string Cust_Type_Code { get; set; }
        public string Cust_Catg_Code { get; set; }
        public string Cust_NameTitle { get; set; }
        public string Cust_Name { get; set; }
        public DateTime? Cust_Dob { get; set; }
        public int Cust_Age { get; set; }
        public string Cust_RelTyp_Code { get; set; }
        public string Cust_RelNm { get; set; }
        public string Cust_Gender { get; set; }
        public string Cust_GuardianName { get; set; }
        public string Cust_GuardianId { get; set; }
        public string Cust_GuardianRelation_Code { get; set; }
        public string Cust_Minor { get; set; }
        public string Cust_Education_Code { get; set; }
        public string Cust_BloodGroup { get; set; }
        public string Cust_Occupation_Code { get; set; }
        public string Cust_MaritalStatus { get; set; }
        public string Cust_IntroCustName { get; set; }
        public string Cust_IntroCustId { get; set; }
        public string Cust_Religion_Code { get; set; }
        public string Cust_Caste_Code { get; set; }
        public string Cust_Staff { get; set; }
        public string Cust_StaffId { get; set; }
        public string Cust_Disability_Code { get; set; }
        public string Cust_IncomeRange_Code { get; set; }
        public int Cust_NoOfDependents { get; set; }
        public string Cust_AadharNo { get; set; }
        public string Cust_Nationality_Code { get; set; }
        public string Cust_Currency_Code { get; set; }
        public string Cust_IdentificationMark { get; set; }
        public string Cust_Remarks { get; set; }
        public string MakerID { get; set; }
        public string CheckerID { get; set; }
        public DateTime? Making_Time { get; set; }
        public DateTime? Checking_Time { get; set; }
        public string ReturnMessage { get; set; }
        public string ReturnID { get; set; }
        public string ReturnStatus { get; set; }
        public string ReturnName { get; set; }
        public string Flag { get; set; }

        public string FromProfile { get; set; }

        public string Cust_Image { get; set; }
        public string Cust_Sign { get; set; }
        //-----------------------------------------------//Address details
        public string Add_TypeId { get; set; }
        public string Add_Address { get; set; }
        public string Add_LocationCode { get; set; }
        public string Add_Postoffice { get; set; }
        public string Add_Pincode { get; set; }
        public string Add_Phone { get; set; }
        public string Add_FamilyName { get; set; }
        public string Add_Mobile { get; set; }
        public string Add_Fax { get; set; }
        public string Add_Email { get; set; }
        public string Add_WebAdds { get; set; }

        public DataTable AddsTable { get; set; }

        //-----------------------------------------------//Identification
        public string Cid_Type { get; set; }
        public string Cid_No { get; set; }
        public string Cid_Authority { get; set; }
        public string Cid_Details { get; set; }
        public DateTime? Cid_IssueDate { get; set; }
        public DateTime? Cid_ExpiryDate { get; set; }

        public DataTable IdTable { get; set; }
        public DataTable AddIdTable { get; set; }
        //-----------------------------------------------//Auth Operators
        public string Cust_Oper_Id { get; set; }
        public string Cust_Oper_Name { get; set; }
        public string Cust_Designation { get; set; }
        public DateTime? Cust_AdmDate { get; set; }
        public DateTime? Cust_RetrmDate { get; set; }

        public string Authorised { get; set; }


        public DataTable AuthOperTable { get; set; }

        public DataTable FingerPrintTable { get; set; }

        public DataSet CustomerManagerManager()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("CustomerCreation_Manager_Sp", conn);

                cmd.Parameters.AddWithValue("@Brcode", Br_Code);
                cmd.Parameters.AddWithValue("@Custtypecode", Cust_Type_Code);
                cmd.Parameters.AddWithValue("@Custcatcode", Cust_Catg_Code);
                cmd.Parameters.AddWithValue("@Custnametitle", Cust_NameTitle);
                cmd.Parameters.AddWithValue("@Custname", Cust_Name);
                cmd.Parameters.AddWithValue("@Custdob", Cust_Dob);
                cmd.Parameters.AddWithValue("@Custage", Cust_Age);
                cmd.Parameters.AddWithValue("@Custreltypecode", Cust_RelTyp_Code);
                cmd.Parameters.AddWithValue("@Custrelno", Cust_RelNm);
                cmd.Parameters.AddWithValue("@Custgender", Cust_Gender);
                cmd.Parameters.AddWithValue("@Custguardianname", Cust_GuardianName);
                cmd.Parameters.AddWithValue("@Custguardianid", Cust_GuardianId);
                cmd.Parameters.AddWithValue("@Custguarelcode", Cust_GuardianRelation_Code);
                cmd.Parameters.AddWithValue("@Custminor", Cust_Minor);
                cmd.Parameters.AddWithValue("@Custeducode", Cust_Education_Code);
                cmd.Parameters.AddWithValue("@Custbg", Cust_BloodGroup);
                cmd.Parameters.AddWithValue("@Custoccpcode", Cust_Occupation_Code);
                cmd.Parameters.AddWithValue("@Custmaritalstatus", Cust_MaritalStatus);
                cmd.Parameters.AddWithValue("@Introcustname", Cust_IntroCustName);
                cmd.Parameters.AddWithValue("@Introcustid", Cust_IntroCustId);
                cmd.Parameters.AddWithValue("@Religioncode", Cust_Religion_Code);
                cmd.Parameters.AddWithValue("@Castecode", Cust_Caste_Code);
                cmd.Parameters.AddWithValue("@Custstaff", Cust_Staff);
                cmd.Parameters.AddWithValue("@Custstaffid", Cust_StaffId);
                cmd.Parameters.AddWithValue("@CustDisabilitycode", Cust_Disability_Code);
                cmd.Parameters.AddWithValue("@CustIncomerangecode", Cust_IncomeRange_Code);
                cmd.Parameters.AddWithValue("@CustNoOfdependents", Cust_NoOfDependents);
                cmd.Parameters.AddWithValue("@AadharNo", Cust_AadharNo);
                cmd.Parameters.AddWithValue("@Nationalitycode", Cust_Nationality_Code);
                cmd.Parameters.AddWithValue("@Currencycode", Cust_Currency_Code);
                cmd.Parameters.AddWithValue("@IdentificationMark", Cust_IdentificationMark);
                cmd.Parameters.AddWithValue("@Remarks", Cust_Remarks);
                cmd.Parameters.AddWithValue("@MakerID", MakerID);
                cmd.Parameters.AddWithValue("@CheckerID", CheckerID);
                cmd.Parameters.AddWithValue("@MakingTime", Making_Time);
                cmd.Parameters.AddWithValue("@CheckingTime", Checking_Time);
                cmd.Parameters.AddWithValue("@AddsTable", AddsTable);
                cmd.Parameters.AddWithValue("@FingerprintTable", FingerPrintTable);

                // Create a HashSet to track unique IdProofType values
                HashSet<string> uniqueIdProofTypes = new HashSet<string>();

                // Filter IdTable to contain only unique IdProofType values
               /// DataTable filteredIdTable = IdTable.Clone(); // Clone the structure of IdTable

                //foreach (DataRow row in IdTable.Rows)
                //{
                //    string idProofType = row["IdProofType"].ToString();
                //    string idNumber = row["IdNumber"].ToString();

                //    // Check if the IdNumber already exists in Cust_IDMaster_M_Tbl
                //    using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Cust_Identity_M_Tbl WHERE Cid_No = @IdNumber", conn))
                //    {
                //        checkCmd.Parameters.AddWithValue("@IdNumber", idNumber);

                //        conn.Open();
                //        int count = (int)checkCmd.ExecuteScalar();
                //        conn.Close();

                //        if (count >= 1)
                //        {
                //            // IdNumber already exists, return a message
                //            DataTable dt = new DataTable();
                //            dt.Clear();
                //            dt.Columns.Add("ReturnMessage");
                //            dt.Columns.Add("ReturnID");
                //            dt.Columns.Add("ReturnStatus");
                //            dt.Columns.Add("ReturnName");
                //            DataRow _dr = dt.NewRow();
                //            _dr["ReturnMessage"] = $"ID proof with IdNumber {idNumber} already exists.";
                //            _dr["ReturnID"] = string.Empty;
                //            _dr["ReturnStatus"] = "EXIST";
                //            _dr["ReturnName"] = Cust_Name;
                //            dt.Rows.Add(_dr);
                //            DataSet ds = new DataSet();
                //            ds.Tables.Add(dt);
                //            return ds;
                //        }
                //    }

                //    // Insert only if this IdProofType is not already in the HashSet
                //    if (!uniqueIdProofTypes.Contains(idProofType))
                //    {
                //        // Add IdProofType to HashSet to track it
                //        uniqueIdProofTypes.Add(idProofType);

                //        // Add the row to the filtered table
                //        filteredIdTable.ImportRow(row);
                //    }
                //}

                // Now filteredIdTable contains only unique IdProofType rows
              //  cmd.Parameters.AddWithValue("@IdTable", filteredIdTable);
                cmd.Parameters.AddWithValue("@IdTable", IdTable);
                cmd.Parameters.AddWithValue("@ImgSign", Cust_Sign);
                cmd.Parameters.AddWithValue("@CustImg", Cust_Image);
                cmd.Parameters.AddWithValue("@AuthOperTable", AuthOperTable);
                cmd.Parameters.AddWithValue("@FromProfile", FromProfile);
                cmd.Parameters.AddWithValue("@flag", Flag);
                cmd.Parameters.AddWithValue("@Customerid", Cust_Id);
                cmd.Parameters.AddWithValue("@Authorised", Authorised);

                //return_parameteres==================================================================================return_parameteres//
                SqlParameter returnParameter = cmd.Parameters.Add("@ReturnID", SqlDbType.NVarChar, 10);
                returnParameter.Direction = ParameterDirection.Output;
                SqlParameter returnParameter1 = cmd.Parameters.Add("@ReturnMessage", SqlDbType.NVarChar, 100);
                returnParameter1.Direction = ParameterDirection.Output;
                SqlParameter returnParameter2 = cmd.Parameters.Add("@ReturnStatus", SqlDbType.NVarChar, 2);
                returnParameter2.Direction = ParameterDirection.Output;
                SqlParameter returnParameter3 = cmd.Parameters.Add("@ReturnName", SqlDbType.NVarChar, 50);
                returnParameter3.Direction = ParameterDirection.Output;
                //return_parameteres==================================================================================return_parameteres//

                cmd.CommandType = CommandType.StoredProcedure;
                if (Flag == "INSERT" || Flag == "DELETE" || Flag == "UPDATE")
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    DataTable dt = new DataTable();
                    dt.Clear();
                    dt.Columns.Add("ReturnMessage");
                    dt.Columns.Add("ReturnID");
                    dt.Columns.Add("ReturnStatus");
                    dt.Columns.Add("ReturnName");
                    DataRow _dr = dt.NewRow();
                    _dr["ReturnMessage"] = (string)returnParameter1.Value;
                    _dr["ReturnID"] = (string)returnParameter.Value;
                    _dr["ReturnStatus"] = (string)returnParameter2.Value;
                    _dr["ReturnName"] = (string)returnParameter3.Value;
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
                throw _ex;
                return _dummy;
            }
        }


        public DataSet GetDropDownValues(string M_Flag)
        {
            try
            {
                DataSet dt = new DataSet();

                SqlCommand cmd = new SqlCommand("Mobileappdropdownvalues__Sp", conn);
                cmd.Parameters.AddWithValue("@Flag", M_Flag);

                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(dt);
                return dt;
            }
            catch (Exception _ex)
            {
                return _dummy;
            }
        }

    }
}