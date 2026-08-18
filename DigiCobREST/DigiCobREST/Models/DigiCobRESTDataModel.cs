namespace DigiCobREST.Models
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class DigiCobRESTDataModel : DbContext
    {
        public DigiCobRESTDataModel()
            : base("name=DigiCobRESTDataModel")
        {
        }

        public virtual DbSet<agent_cash_book> agent_cash_book { get; set; }
        public virtual DbSet<bank_field_mapping_master> bank_field_mapping_master { get; set; }
        public virtual DbSet<branch_master> branch_master { get; set; }
        public virtual DbSet<cast_master> cast_master { get; set; }
        public virtual DbSet<category_master> category_master { get; set; }
        public virtual DbSet<country_master> country_master { get; set; }
        public virtual DbSet<customer_master> customer_master { get; set; }
        public virtual DbSet<customer_wallet> customer_wallet { get; set; }
        public virtual DbSet<digicob_settings> digicob_settings { get; set; }
        public virtual DbSet<district_master> district_master { get; set; }
        public virtual DbSet<document> documents { get; set; }
        public virtual DbSet<error_logs> error_logs { get; set; }
        public virtual DbSet<master> masters { get; set; }
        public virtual DbSet<menu_master> menu_master { get; set; }
        public virtual DbSet<mobile_circle_master> mobile_circle_master { get; set; }
        public virtual DbSet<mobile_operator_master> mobile_operator_master { get; set; }
        public virtual DbSet<otp_master> otp_master { get; set; }
        public virtual DbSet<place_master> place_master { get; set; }
        public virtual DbSet<recharge_bank_txns> recharge_bank_txns { get; set; }
        public virtual DbSet<religion_master> religion_master { get; set; }
        public virtual DbSet<session> sessions { get; set; }
        public virtual DbSet<state_master> state_master { get; set; }
        public virtual DbSet<test> tests { get; set; }
        public virtual DbSet<user_master> user_master { get; set; }
        public virtual DbSet<wallet_transactions> wallet_transactions { get; set; }
        public virtual DbSet<acc_master> acc_master { get; set; }
        public virtual DbSet<acc_transactions> acc_transactions { get; set; }
        public virtual DbSet<area_master> area_master { get; set; }
        public virtual DbSet<bank_db_operations> bank_db_operations { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<agent_cash_book>()
                .Property(e => e.AGENT_ID)
                .IsUnicode(false);

            modelBuilder.Entity<agent_cash_book>()
                .Property(e => e.TRAN_ID)
                .IsUnicode(false);

            modelBuilder.Entity<agent_cash_book>()
                .Property(e => e.PURTICULAR)
                .IsUnicode(false);

            modelBuilder.Entity<agent_cash_book>()
                .Property(e => e.TRAN_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<agent_cash_book>()
                .Property(e => e.ENTRY_BY)
                .IsUnicode(false);

            modelBuilder.Entity<agent_cash_book>()
                .Property(e => e.VERIFIED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<agent_cash_book>()
                .Property(e => e.REMARKS)
                .IsUnicode(false);

            modelBuilder.Entity<bank_field_mapping_master>()
                .Property(e => e.CATEGORY)
                .IsUnicode(false);

            modelBuilder.Entity<bank_field_mapping_master>()
                .Property(e => e.BANK_FIELD)
                .IsUnicode(false);

            modelBuilder.Entity<bank_field_mapping_master>()
                .Property(e => e.APP_TABLE)
                .IsUnicode(false);

            modelBuilder.Entity<bank_field_mapping_master>()
                .Property(e => e.APP_FIELD)
                .IsUnicode(false);

            modelBuilder.Entity<bank_field_mapping_master>()
                .Property(e => e.FUNCT_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<bank_field_mapping_master>()
                .Property(e => e.PARAM_A)
                .IsUnicode(false);

            modelBuilder.Entity<bank_field_mapping_master>()
                .Property(e => e.PARAM_B)
                .IsUnicode(false);

            modelBuilder.Entity<bank_field_mapping_master>()
                .Property(e => e.PARAM_C)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.BRANCH_ID)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.BRANCH_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.BRANCH_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.CBS_BRANCH_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.IFSC_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.ADDRESS_LINE1)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.ADDRESS_LINE2)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.ADDRESS_LINE3)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.ADDRESS_LINE4)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.PINCODE_ID)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.BRANCH_CONTACT)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.CITY_ID)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.STATE_ID)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.COUNTRY_ID)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.CREATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.UPDATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.UPDATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.IBAN)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.MICR_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.BIC)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.BSR_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.BRANCH_MANAGER_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.CI_HOUSING_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.REGION_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.CATEGORY_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.CLEARING_AREA)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.UID_ISSUED_BY_FIU)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.BraShortName)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.BraBankTitle)
                .IsUnicode(false);

            modelBuilder.Entity<branch_master>()
                .Property(e => e.BraCashBalance)
                .IsUnicode(false);

            modelBuilder.Entity<cast_master>()
                .Property(e => e.ID_CASTE)
                .IsUnicode(false);

            modelBuilder.Entity<cast_master>()
                .Property(e => e.CASNAME)
                .IsUnicode(false);

            modelBuilder.Entity<cast_master>()
                .Property(e => e.CASTETYPE)
                .IsUnicode(false);

            modelBuilder.Entity<cast_master>()
                .Property(e => e.FK_RELIGION)
                .IsUnicode(false);

            modelBuilder.Entity<cast_master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<cast_master>()
                .Property(e => e.CREATEDDATE)
                .HasPrecision(0);

            modelBuilder.Entity<category_master>()
                .Property(e => e.CAT_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<category_master>()
                .Property(e => e.CAT_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<category_master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<category_master>()
                .Property(e => e.CREATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<country_master>()
                .Property(e => e.COUNTRY_ID)
                .IsUnicode(false);

            modelBuilder.Entity<country_master>()
                .Property(e => e.COUNTRY_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<country_master>()
                .Property(e => e.COUNTRY_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<country_master>()
                .Property(e => e.CONTINENT_ID)
                .IsUnicode(false);

            modelBuilder.Entity<country_master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<country_master>()
                .Property(e => e.CREATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<country_master>()
                .Property(e => e.UPDATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<country_master>()
                .Property(e => e.UPDATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<country_master>()
                .Property(e => e.ISO_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.REFNO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CATEGORY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.DEVICE_TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.DEVICE_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.ACCOUNT_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.STAN_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.LINKED_AC_NOS)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CUST_ID)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PROOF_OF_IDENTITY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PROOF_OF_ADDRESS)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.DOB_PROOF)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.TITLE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.FIRSTNAME)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.MIDDLENAME)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.LASTNAME)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CUSTOMER_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.GENDER)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.OCCUPATION)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.REMARKS)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CONSTITUTION)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.OPERATIVE_ACCT_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CORRES_ADDRESS1)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CORRES_ADDRESS2)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CORRES_ADDRESS3)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CORRES_LANDMARK)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CORRES_DISTRICT)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CORRES_STATE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CORRES_PIN)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CORRES_CITY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CORRES_CAREOF)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CORRES_SAME_AS_PERM)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PERM_ADDRESS1)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PERM_ADDRESS2)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PERM_ADDRESS3)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PERM_LANDMARK)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PERM_DISTRICT)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PERM_STATE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PERM_PIN)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PERM_CITY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PERM_CAREOF)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.EMAIL_ID)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.MOBILE_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.IDENTITY_PROOF_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.IDENTITY_PROOF_ISSUED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.ADDRESS_PROOF_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.ADDRESS_PROOF_ISSUED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.DOB_PROOF_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.DOB_PROOF_ISSUED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.MULTIPLE_PHOTOS)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PRODUCT_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.MODE_OPERATION)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.BRANCH_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.AGENT_ID)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CBS_REF_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CBS_STATUS)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.APP_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CREATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.UPDATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.UPDATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CUSTOMERNAME)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.ACCOUNTTYPE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.NAME)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PRODUCTCODEDESCRIPTION)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.MODE_OPERATION_DESCRIPTION)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CONSTITUTION_DESCRIPTION)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.GENDERTEXT)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.BRANCHNAME)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CUSTOMERTYPE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.MACID)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.REQUESTID)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.EDIT_PERM_ADDRESS_DETAILS)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.EDIT_CORRES_ADDRESS_DETAILS)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.EDIT_DOB)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.EDT_EMAIL)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.EDIT_MOBILE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.USER_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PASSWORD)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.LAST_LOGIN_TIME)
                .HasPrecision(0);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PASSWORD_EXPIRY_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PASSWORD_CHANGE_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.IMEI_NUMBER)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PASSWORD_WRONG_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.SENDER_ID)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PRIMARY_ACC_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.VERIFIED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.VERIFIED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.NOMINEE_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.NOMINEE_ADDRESS)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.NOMINEE_RELATION)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.INTRO_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.INTRO_TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.INTRO_ADDR)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.INTRO_REFDETAIL)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.INTRO_MOBILE_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.INTRO_CONTACT_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.MOTHERS_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.AADHAR)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PANNO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.NATIONALITY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.RELIGION)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CASTE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.MARITAL_STATUS)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CONTACT_NO)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.CORRES_COUNTRY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.PERM_COUNTRY)
                .IsUnicode(false);

            modelBuilder.Entity<customer_master>()
                .Property(e => e.EMP_ID)
                .IsUnicode(false);

            modelBuilder.Entity<customer_wallet>()
                .Property(e => e.WALLET_ID)
                .IsUnicode(false);

            modelBuilder.Entity<customer_wallet>()
                .Property(e => e.CUST_ID)
                .IsUnicode(false);

            modelBuilder.Entity<customer_wallet>()
                .Property(e => e.SENDER_ID)
                .IsUnicode(false);

            modelBuilder.Entity<customer_wallet>()
                .Property(e => e.MOBILE)
                .IsUnicode(false);

            modelBuilder.Entity<customer_wallet>()
                .Property(e => e.WALLET_PASSWORD)
                .IsUnicode(false);

            modelBuilder.Entity<digicob_settings>()
                .Property(e => e.SETTINGS_ID)
                .IsUnicode(false);

            modelBuilder.Entity<digicob_settings>()
                .Property(e => e.ADDED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<digicob_settings>()
                .Property(e => e.MODE)
                .IsUnicode(false);

            modelBuilder.Entity<district_master>()
                .Property(e => e.DISTRICT_ID)
                .IsUnicode(false);

            modelBuilder.Entity<district_master>()
                .Property(e => e.DISTRICT_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<district_master>()
                .Property(e => e.DISTRICT_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<district_master>()
                .Property(e => e.STATE_ID)
                .IsUnicode(false);

            modelBuilder.Entity<district_master>()
                .Property(e => e.COUNTRY_ID)
                .IsUnicode(false);

            modelBuilder.Entity<district_master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<district_master>()
                .Property(e => e.CREATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<district_master>()
                .Property(e => e.UPDATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<district_master>()
                .Property(e => e.UPDATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<document>()
                .Property(e => e.REF_NO)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.PROOF_OF_IDENTITY_DATA)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.PROOF_OF_ADDRESS_DATA)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.DOB_PROOF_DATA)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.SIGNATURE_DATA)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.PHOTOGRAPH_DATA)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.FINGER_PRINT_DATA)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.ID_FORMAT)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.ADDR_FORMAT)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.DOB_FORMAT)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.SIGN_FORMAT)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.PHOTO_FORMAT)
                .IsUnicode(false);

            modelBuilder.Entity<document>()
                .Property(e => e.FINGER_PRINT_FORMAT)
                .IsUnicode(false);

            modelBuilder.Entity<error_logs>()
                .Property(e => e.ER_DESC)
                .IsUnicode(false);

            modelBuilder.Entity<error_logs>()
                .Property(e => e.ER_NO)
                .IsUnicode(false);

            modelBuilder.Entity<error_logs>()
                .Property(e => e.ER_GEN_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<error_logs>()
                .Property(e => e.ER_FUNC)
                .IsUnicode(false);

            modelBuilder.Entity<error_logs>()
                .Property(e => e.ER_FILE)
                .IsUnicode(false);

            modelBuilder.Entity<error_logs>()
                .Property(e => e.ER_TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<master>()
                .Property(e => e.CODE)
                .IsUnicode(false);

            modelBuilder.Entity<master>()
                .Property(e => e.BANK_MASTER_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<master>()
                .Property(e => e.SHORT_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<master>()
                .Property(e => e.MASTER_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<master>()
                .Property(e => e.CATEGORY)
                .IsUnicode(false);

            modelBuilder.Entity<master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<master>()
                .Property(e => e.CREATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<menu_master>()
                .Property(e => e.MENUSTRING)
                .IsUnicode(false);

            modelBuilder.Entity<menu_master>()
                .Property(e => e.MENUIMAGE)
                .IsUnicode(false);

            modelBuilder.Entity<menu_master>()
                .Property(e => e.USER_ROLE)
                .IsUnicode(false);

            modelBuilder.Entity<menu_master>()
                .Property(e => e.TOOLTIP)
                .IsUnicode(false);

            modelBuilder.Entity<menu_master>()
                .Property(e => e.LINKPAGE)
                .IsUnicode(false);

            modelBuilder.Entity<menu_master>()
                .Property(e => e.MENU_LINK_ID)
                .IsUnicode(false);

            modelBuilder.Entity<mobile_circle_master>()
                .Property(e => e.CIR_ID)
                .IsUnicode(false);

            modelBuilder.Entity<mobile_circle_master>()
                .Property(e => e.CIR_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<mobile_operator_master>()
                .Property(e => e.OPR_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<mobile_operator_master>()
                .Property(e => e.TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<otp_master>()
                .Property(e => e.ACID)
                .IsUnicode(false);

            modelBuilder.Entity<otp_master>()
                .Property(e => e.CREATED_TIME)
                .HasPrecision(0);

            modelBuilder.Entity<otp_master>()
                .Property(e => e.EXPIRY_TIME)
                .HasPrecision(0);

            modelBuilder.Entity<otp_master>()
                .Property(e => e.MOBILE_NO)
                .IsUnicode(false);

            modelBuilder.Entity<otp_master>()
                .Property(e => e.PURTICULAR)
                .IsUnicode(false);

            modelBuilder.Entity<place_master>()
                .Property(e => e.ID_PLACE)
                .IsUnicode(false);

            modelBuilder.Entity<place_master>()
                .Property(e => e.PLANAME)
                .IsUnicode(false);

            modelBuilder.Entity<place_master>()
                .Property(e => e.POST_ID)
                .IsUnicode(false);

            modelBuilder.Entity<place_master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<place_master>()
                .Property(e => e.CREATEDDATE)
                .HasPrecision(0);

            modelBuilder.Entity<recharge_bank_txns>()
                .Property(e => e.TXN_ID)
                .IsUnicode(false);

            modelBuilder.Entity<recharge_bank_txns>()
                .Property(e => e.WLT_TXN_ID)
                .IsUnicode(false);

            modelBuilder.Entity<recharge_bank_txns>()
                .Property(e => e.TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<recharge_bank_txns>()
                .Property(e => e.PURTICULAR)
                .IsUnicode(false);

            modelBuilder.Entity<recharge_bank_txns>()
                .Property(e => e.CUST_ID)
                .IsUnicode(false);

            modelBuilder.Entity<recharge_bank_txns>()
                .Property(e => e.TXN_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<recharge_bank_txns>()
                .Property(e => e.STATUS)
                .IsUnicode(false);

            modelBuilder.Entity<recharge_bank_txns>()
                .Property(e => e.MOB_ACC_NO)
                .IsUnicode(false);

            modelBuilder.Entity<recharge_bank_txns>()
                .Property(e => e.BANK_REF_ID)
                .IsUnicode(false);

            modelBuilder.Entity<religion_master>()
                .Property(e => e.ID_RELIGION)
                .IsUnicode(false);

            modelBuilder.Entity<religion_master>()
                .Property(e => e.RELNAME)
                .IsUnicode(false);

            modelBuilder.Entity<religion_master>()
                .Property(e => e.RELMINORITY)
                .IsUnicode(false);

            modelBuilder.Entity<religion_master>()
                .Property(e => e.RELDESCRIPTION)
                .IsUnicode(false);

            modelBuilder.Entity<religion_master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<religion_master>()
                .Property(e => e.CREATEDDATE)
                .HasPrecision(0);

            modelBuilder.Entity<session>()
                .Property(e => e.sess_id)
                .IsUnicode(false);

            modelBuilder.Entity<state_master>()
                .Property(e => e.STATE_ID)
                .IsUnicode(false);

            modelBuilder.Entity<state_master>()
                .Property(e => e.STATE_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<state_master>()
                .Property(e => e.STATE_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<state_master>()
                .Property(e => e.COUNTRY_ID)
                .IsUnicode(false);

            modelBuilder.Entity<state_master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<state_master>()
                .Property(e => e.CREATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<state_master>()
                .Property(e => e.UPDATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<state_master>()
                .Property(e => e.UPDATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<test>()
                .Property(e => e.IP_ACCESSED)
                .IsUnicode(false);

            modelBuilder.Entity<test>()
                .Property(e => e.TIME_ACCESSED)
                .IsUnicode(false);

            modelBuilder.Entity<test>()
                .Property(e => e.REF_ID)
                .IsUnicode(false);

            modelBuilder.Entity<test>()
                .Property(e => e.REMARKS)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_ID)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_TITLE)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_FIRST_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_MIDDLE_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_LAST_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_INITIALS)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.EMAIL_ID)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.PASSWORD)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.MOBILE_NO)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.CONTACT_NO)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_SEX)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_CLASS)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_GRADE)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_DESIGNATION)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_DEPARTMENT)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.REGION)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.BRANCH_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.FK_USERGROUP)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.PASSWORD_EXPIRY_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<user_master>()
                .Property(e => e.PASSWORD_CHANGE_DATE)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.IMEI_NUMBER)
                .IsUnicode(false);

            modelBuilder.Entity<user_master>()
                .Property(e => e.PASSWORD_WRONG_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<user_master>()
                .Property(e => e.USER_ROLE)
                .IsUnicode(false);

            modelBuilder.Entity<wallet_transactions>()
                .Property(e => e.TRANS_ID)
                .IsUnicode(false);

            modelBuilder.Entity<wallet_transactions>()
                .Property(e => e.TRANS_FOR)
                .IsUnicode(false);

            modelBuilder.Entity<wallet_transactions>()
                .Property(e => e.TRANS_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<wallet_transactions>()
                .Property(e => e.WALLET_ID)
                .IsUnicode(false);

            modelBuilder.Entity<wallet_transactions>()
                .Property(e => e.CUST_ID)
                .IsUnicode(false);

            modelBuilder.Entity<wallet_transactions>()
                .Property(e => e.WLT_TRANS_ID)
                .IsUnicode(false);

            modelBuilder.Entity<wallet_transactions>()
                .Property(e => e.REMARKS)
                .IsUnicode(false);

            modelBuilder.Entity<wallet_transactions>()
                .Property(e => e.MODE)
                .IsUnicode(false);

            modelBuilder.Entity<wallet_transactions>()
                .Property(e => e.ADDL_CHARGE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ENTITY_CRE_FLG)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.DEL_FLG)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.SOL_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACNO)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.FORACID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACCT_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACCT_SHORT_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.CUST_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.EMP_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.GL_SUB_HEAD_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.FREZ_REASON_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACCT_OPN_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACCT_CLS_FLG)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACCT_CLS_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.LEDG_NUM)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.DRWNG_POWER)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.CHQ_ALWD_FLG)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.LAST_TRAN_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.MODE_OF_OPER_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.SERV_CHRG_COLL_FLG)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACCT_TURNOVER_DET_FLG)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.NOM_AVAILABLE_FLG)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACCT_LOCN_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.LAST_ANY_TRAN_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.MICR_CHQ_CHRG_COLL_FLG)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.NOTIONAL_RATE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.NOTIONAL_RATE_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.CRNCY_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.LIEN_AMT)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACCT_MGR_USER_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACCT_MGR_VERIFY_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.OPERATIVE_ACID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.PHONE_NUM)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACCT_CREATION_MODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACCT_STATUS)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.PROD_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.INT_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.FREZ_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACC_TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.UN_CLR_BAL_AMT)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.SANCTION_DATE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.SANCTION_LEVEL_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.SANCTION_AUTH_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.SANCTION_REF_NUM)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.DESCRP_AUTH_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.DESCRP_LEVEL_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.SECTOR_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.PRIORITY_FLAG)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.PRIORITY_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.HEALTH_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.DESC_SECTOR)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.SUB_SECTOR_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.DESC_PRIORITY)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.NATURE_OF_ADV)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.INDUSTRY_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACTIVITY_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.DESC_NATURE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.DESC_HEALTH)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.STATUS_CHG_DT)
                .HasPrecision(0);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.OPEN_MAKER_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.OPEN_CHECKER_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACTIVITY_DESC)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.MIN_TRANDT)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.MAX_TRANDT)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.CUST_REF_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.VERIFIED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.VERIFIED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<acc_master>()
                .Property(e => e.ACC_DEP_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.TRAN_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.TRAN_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.PART_TRAN_SRL_NUM)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.DEL_FLG)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.TXN_REJ_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.TRAN_TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.TRAN_SUB_TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.PART_TRAN_TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.GL_SUB_HEAD_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.ACID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.VALUE_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.TRAN_PARTICULAR)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.ENTRY_USER_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.VFD_USER_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.ENTRY_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.VFD_DATE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.REF_NUM)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.INSTRMNT_TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.INSTRMNT_DATE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.INSTRMNT_NUM)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.INSTRMNT_ALPHA)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.TRAN_RMKS)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.CUST_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.BR_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.TRAN_CRNCY_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.SOL_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.BANK_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.ACC_TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.ACNO)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.TXN_ORIGIN)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.INTFLAG)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.ORG_TRAN_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.WLT_TRAN_ID)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.REMARKS)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.VOUCHER_NO)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.BR_VOUCHER_NO)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.TRN_MODE)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.CHQ_DD_NO)
                .IsUnicode(false);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.CHQ_DD_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<acc_transactions>()
                .Property(e => e.ACC_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<area_master>()
                .Property(e => e.ID_AREA)
                .IsUnicode(false);

            modelBuilder.Entity<area_master>()
                .Property(e => e.AREA_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<area_master>()
                .Property(e => e.AREA_TYPE)
                .IsUnicode(false);

            modelBuilder.Entity<area_master>()
                .Property(e => e.DISTRICT_ID)
                .IsUnicode(false);

            modelBuilder.Entity<area_master>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);

            modelBuilder.Entity<area_master>()
                .Property(e => e.CREATED_DATE)
                .HasPrecision(0);

            modelBuilder.Entity<bank_db_operations>()
                .Property(e => e.OPR_CODE)
                .IsUnicode(false);

            modelBuilder.Entity<bank_db_operations>()
                .Property(e => e.OPR_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<bank_db_operations>()
                .Property(e => e.BANK_TABLE_NAME)
                .IsUnicode(false);

            modelBuilder.Entity<bank_db_operations>()
                .Property(e => e.CREATED_BY)
                .IsUnicode(false);
        }
    }
}
