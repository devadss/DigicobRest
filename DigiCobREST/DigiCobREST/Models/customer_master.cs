namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class customer_master
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string REFNO { get; set; }

        [StringLength(255)]
        public string CATEGORY { get; set; }

        [StringLength(255)]
        public string DEVICE_TYPE { get; set; }

        [StringLength(255)]
        public string DEVICE_NO { get; set; }

        [StringLength(255)]
        public string ACCOUNT_NO { get; set; }

        [StringLength(255)]
        public string STAN_NO { get; set; }

        [StringLength(255)]
        public string LINKED_AC_NOS { get; set; }

        [StringLength(255)]
        public string CUST_ID { get; set; }

        [StringLength(255)]
        public string PROOF_OF_IDENTITY { get; set; }

        [StringLength(255)]
        public string PROOF_OF_ADDRESS { get; set; }

        [StringLength(255)]
        public string DOB_PROOF { get; set; }

        [StringLength(255)]
        public string TITLE { get; set; }

        [StringLength(255)]
        public string FIRSTNAME { get; set; }

        [StringLength(255)]
        public string MIDDLENAME { get; set; }

        [StringLength(255)]
        public string LASTNAME { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DOB { get; set; }

        [StringLength(255)]
        public string CUSTOMER_NAME { get; set; }

        [StringLength(255)]
        public string GENDER { get; set; }

        [StringLength(255)]
        public string OCCUPATION { get; set; }

        [StringLength(255)]
        public string REMARKS { get; set; }

        [StringLength(255)]
        public string CONSTITUTION { get; set; }

        [StringLength(255)]
        public string OPERATIVE_ACCT_NO { get; set; }

        [StringLength(255)]
        public string CORRES_ADDRESS1 { get; set; }

        [StringLength(255)]
        public string CORRES_ADDRESS2 { get; set; }

        [StringLength(255)]
        public string CORRES_ADDRESS3 { get; set; }

        [StringLength(255)]
        public string CORRES_LANDMARK { get; set; }

        [StringLength(255)]
        public string CORRES_DISTRICT { get; set; }

        [StringLength(255)]
        public string CORRES_STATE { get; set; }

        [StringLength(255)]
        public string CORRES_PIN { get; set; }

        [StringLength(255)]
        public string CORRES_CITY { get; set; }

        [StringLength(255)]
        public string CORRES_CAREOF { get; set; }

        [StringLength(255)]
        public string CORRES_SAME_AS_PERM { get; set; }

        [StringLength(255)]
        public string PERM_ADDRESS1 { get; set; }

        [StringLength(255)]
        public string PERM_ADDRESS2 { get; set; }

        [StringLength(255)]
        public string PERM_ADDRESS3 { get; set; }

        [StringLength(255)]
        public string PERM_LANDMARK { get; set; }

        [StringLength(255)]
        public string PERM_DISTRICT { get; set; }

        [StringLength(255)]
        public string PERM_STATE { get; set; }

        [StringLength(255)]
        public string PERM_PIN { get; set; }

        [StringLength(255)]
        public string PERM_CITY { get; set; }

        [StringLength(255)]
        public string PERM_CAREOF { get; set; }

        [StringLength(255)]
        public string EMAIL_ID { get; set; }

        [StringLength(20)]
        public string MOBILE_NO { get; set; }

        public int? STD_CODE { get; set; }

        public int? LANDLINE_NO { get; set; }

        [StringLength(255)]
        public string IDENTITY_PROOF_NO { get; set; }

        [StringLength(255)]
        public string IDENTITY_PROOF_ISSUED_BY { get; set; }

        [Column(TypeName = "date")]
        public DateTime? IDENTITY_PROOF_ISSUE_DATE { get; set; }

        public short? IDENTITY_PROOF_SUBMITTED { get; set; }

        [StringLength(255)]
        public string ADDRESS_PROOF_NO { get; set; }

        [StringLength(255)]
        public string ADDRESS_PROOF_ISSUED_BY { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ADDRESS_PROOF_ISSUE_DATE { get; set; }

        public short? ADDRESS_PROOF_SUBMITTED { get; set; }

        [StringLength(255)]
        public string DOB_PROOF_NO { get; set; }

        [StringLength(255)]
        public string DOB_PROOF_ISSUED_BY { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DOB_PROOF_ISSUE_DATE { get; set; }

        public short? DOB_PROOF_SUBMITTED { get; set; }

        [StringLength(255)]
        public string MULTIPLE_PHOTOS { get; set; }

        [StringLength(255)]
        public string PRODUCT_CODE { get; set; }

        [StringLength(255)]
        public string MODE_OPERATION { get; set; }

        [StringLength(255)]
        public string BRANCH_CODE { get; set; }

        [StringLength(255)]
        public string AGENT_ID { get; set; }

        [StringLength(255)]
        public string CBS_REF_NO { get; set; }

        [StringLength(255)]
        public string CBS_STATUS { get; set; }

        [StringLength(255)]
        public string APP_NO { get; set; }

        [StringLength(255)]
        public string CREATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CREATED_DATE { get; set; }

        [StringLength(255)]
        public string UPDATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? UPDATED_DATE { get; set; }

        [StringLength(255)]
        public string CUSTOMERNAME { get; set; }

        [StringLength(255)]
        public string ACCOUNTTYPE { get; set; }

        [StringLength(255)]
        public string NAME { get; set; }

        [StringLength(255)]
        public string PRODUCTCODEDESCRIPTION { get; set; }

        [StringLength(255)]
        public string MODE_OPERATION_DESCRIPTION { get; set; }

        [StringLength(255)]
        public string CONSTITUTION_DESCRIPTION { get; set; }

        [StringLength(255)]
        public string GENDERTEXT { get; set; }

        [StringLength(255)]
        public string BRANCHNAME { get; set; }

        [StringLength(255)]
        public string CUSTOMERTYPE { get; set; }

        [StringLength(255)]
        public string MACID { get; set; }

        [StringLength(255)]
        public string REQUESTID { get; set; }

        [StringLength(255)]
        public string EDIT_PERM_ADDRESS_DETAILS { get; set; }

        [StringLength(255)]
        public string EDIT_CORRES_ADDRESS_DETAILS { get; set; }

        [StringLength(255)]
        public string EDIT_DOB { get; set; }

        [StringLength(255)]
        public string EDT_EMAIL { get; set; }

        [StringLength(255)]
        public string EDIT_MOBILE { get; set; }

        [StringLength(50)]
        public string USER_NAME { get; set; }

        [StringLength(255)]
        public string PASSWORD { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? LAST_LOGIN_TIME { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? PASSWORD_EXPIRY_DATE { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? PASSWORD_CHANGE_DATE { get; set; }

        public short? IS_LOCKED { get; set; }

        public short? DEL_FLAG { get; set; }

        [StringLength(50)]
        public string IMEI_NUMBER { get; set; }

        public int? PASSWORD_WRONG_COUNT { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? PASSWORD_WRONG_DATE { get; set; }

        public short? APP_USAGE_APPROVED { get; set; }

        public short? STATUS { get; set; }

        [StringLength(255)]
        public string SENDER_ID { get; set; }

        public short? WALLET_APPROVED { get; set; }

        [StringLength(255)]
        public string PRIMARY_ACC_NO { get; set; }

        [StringLength(255)]
        public string VERIFIED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? VERIFIED_DATE { get; set; }

        [StringLength(255)]
        public string NOMINEE_NAME { get; set; }

        [StringLength(255)]
        public string NOMINEE_ADDRESS { get; set; }

        [StringLength(255)]
        public string NOMINEE_RELATION { get; set; }

        public double? OP_BAL { get; set; }

        [StringLength(225)]
        public string INTRO_NAME { get; set; }

        [StringLength(225)]
        public string INTRO_TYPE { get; set; }

        [StringLength(225)]
        public string INTRO_ADDR { get; set; }

        [StringLength(225)]
        public string INTRO_REFDETAIL { get; set; }

        [StringLength(225)]
        public string INTRO_MOBILE_NO { get; set; }

        [StringLength(225)]
        public string INTRO_CONTACT_NO { get; set; }

        [StringLength(225)]
        public string MOTHERS_NAME { get; set; }

        [StringLength(225)]
        public string AADHAR { get; set; }

        [StringLength(225)]
        public string PANNO { get; set; }

        [StringLength(225)]
        public string NATIONALITY { get; set; }

        [StringLength(225)]
        public string RELIGION { get; set; }

        [StringLength(225)]
        public string CASTE { get; set; }

        [StringLength(225)]
        public string MARITAL_STATUS { get; set; }

        [StringLength(225)]
        public string CONTACT_NO { get; set; }

        [StringLength(225)]
        public string CORRES_COUNTRY { get; set; }

        [StringLength(225)]
        public string PERM_COUNTRY { get; set; }

        [StringLength(225)]
        public string EMP_ID { get; set; }
    }
}
