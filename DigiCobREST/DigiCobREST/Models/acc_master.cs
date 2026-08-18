namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class acc_master
    {
        [StringLength(20)]
        public string ACID { get; set; }

        [StringLength(255)]
        public string ENTITY_CRE_FLG { get; set; }

        [StringLength(255)]
        public string DEL_FLG { get; set; }

        [StringLength(6)]
        public string SOL_ID { get; set; }

        [StringLength(15)]
        public string ACNO { get; set; }

        [StringLength(255)]
        public string FORACID { get; set; }

        [StringLength(255)]
        public string ACCT_NAME { get; set; }

        [StringLength(255)]
        public string ACCT_SHORT_NAME { get; set; }

        [StringLength(20)]
        public string CUST_ID { get; set; }

        [StringLength(255)]
        public string EMP_ID { get; set; }

        [StringLength(255)]
        public string GL_SUB_HEAD_CODE { get; set; }

        [StringLength(255)]
        public string FREZ_REASON_CODE { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? ACCT_OPN_DATE { get; set; }

        [StringLength(255)]
        public string ACCT_CLS_FLG { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? ACCT_CLS_DATE { get; set; }

        public double? CLR_BAL_AMT { get; set; }

        [StringLength(255)]
        public string LEDG_NUM { get; set; }

        [StringLength(255)]
        public string DRWNG_POWER { get; set; }

        [StringLength(1)]
        public string CHQ_ALWD_FLG { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? LAST_TRAN_DATE { get; set; }

        [StringLength(255)]
        public string MODE_OF_OPER_CODE { get; set; }

        [StringLength(255)]
        public string SERV_CHRG_COLL_FLG { get; set; }

        [StringLength(255)]
        public string ACCT_TURNOVER_DET_FLG { get; set; }

        [StringLength(255)]
        public string NOM_AVAILABLE_FLG { get; set; }

        [StringLength(255)]
        public string ACCT_LOCN_CODE { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? LAST_ANY_TRAN_DATE { get; set; }

        [StringLength(255)]
        public string MICR_CHQ_CHRG_COLL_FLG { get; set; }

        [StringLength(255)]
        public string NOTIONAL_RATE { get; set; }

        [StringLength(255)]
        public string NOTIONAL_RATE_CODE { get; set; }

        [StringLength(255)]
        public string CRNCY_CODE { get; set; }

        [StringLength(255)]
        public string LIEN_AMT { get; set; }

        public int? ACCT_CLASSIFICATION { get; set; }

        [StringLength(255)]
        public string ACCT_MGR_USER_ID { get; set; }

        [StringLength(255)]
        public string ACCT_MGR_VERIFY_ID { get; set; }

        [StringLength(255)]
        public string OPERATIVE_ACID { get; set; }

        [StringLength(255)]
        public string PHONE_NUM { get; set; }

        [StringLength(255)]
        public string ACCT_CREATION_MODE { get; set; }

        [StringLength(255)]
        public string ACCT_STATUS { get; set; }

        [StringLength(255)]
        public string PROD_CODE { get; set; }

        [StringLength(255)]
        public string INT_CODE { get; set; }

        [StringLength(255)]
        public string FREZ_CODE { get; set; }

        [StringLength(255)]
        public string ACC_TYPE { get; set; }

        [StringLength(255)]
        public string UN_CLR_BAL_AMT { get; set; }

        [StringLength(255)]
        public string SANCTION_DATE { get; set; }

        [StringLength(255)]
        public string SANCTION_LEVEL_CODE { get; set; }

        [StringLength(255)]
        public string SANCTION_AUTH_CODE { get; set; }

        [StringLength(255)]
        public string SANCTION_REF_NUM { get; set; }

        [StringLength(255)]
        public string DESCRP_AUTH_CODE { get; set; }

        [StringLength(255)]
        public string DESCRP_LEVEL_CODE { get; set; }

        [StringLength(255)]
        public string SECTOR_CODE { get; set; }

        [StringLength(255)]
        public string PRIORITY_FLAG { get; set; }

        [StringLength(255)]
        public string PRIORITY_CODE { get; set; }

        [StringLength(255)]
        public string HEALTH_CODE { get; set; }

        [StringLength(255)]
        public string DESC_SECTOR { get; set; }

        [StringLength(255)]
        public string SUB_SECTOR_CODE { get; set; }

        [StringLength(255)]
        public string DESC_PRIORITY { get; set; }

        [StringLength(255)]
        public string NATURE_OF_ADV { get; set; }

        [StringLength(255)]
        public string INDUSTRY_CODE { get; set; }

        [StringLength(255)]
        public string ACTIVITY_CODE { get; set; }

        [StringLength(255)]
        public string DESC_NATURE { get; set; }

        [StringLength(255)]
        public string DESC_HEALTH { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? STATUS_CHG_DT { get; set; }

        [StringLength(255)]
        public string OPEN_MAKER_ID { get; set; }

        [StringLength(255)]
        public string OPEN_CHECKER_ID { get; set; }

        [StringLength(255)]
        public string ACTIVITY_DESC { get; set; }

        [StringLength(255)]
        public string MIN_TRANDT { get; set; }

        [StringLength(255)]
        public string MAX_TRANDT { get; set; }

        [StringLength(20)]
        public string CUST_REF_ID { get; set; }

        [StringLength(255)]
        public string CREATED_BY { get; set; }

        [StringLength(255)]
        public string VERIFIED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? VERIFIED_DATE { get; set; }

        public double? ACC_OP_BAL { get; set; }

        public double? ACC_CUR_BAL { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? ACC_DEP_DATE { get; set; }

        public int ID { get; set; }
    }
}
