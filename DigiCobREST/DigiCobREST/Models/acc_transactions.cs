namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class acc_transactions
    {
        public int ID { get; set; }

        [StringLength(50)]
        public string TRAN_ID { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? TRAN_DATE { get; set; }

        [StringLength(255)]
        public string PART_TRAN_SRL_NUM { get; set; }

        [StringLength(255)]
        public string DEL_FLG { get; set; }

        public int TXN_CODE { get; set; }

        [StringLength(255)]
        public string TXN_REJ_CODE { get; set; }

        [StringLength(255)]
        public string TRAN_TYPE { get; set; }

        [StringLength(255)]
        public string TRAN_SUB_TYPE { get; set; }

        [StringLength(255)]
        public string PART_TRAN_TYPE { get; set; }

        [StringLength(255)]
        public string GL_SUB_HEAD_CODE { get; set; }

        [StringLength(255)]
        public string ACID { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime VALUE_DATE { get; set; }

        public string TRAN_AMT { get; set; }

        [StringLength(255)]
        public string TRAN_PARTICULAR { get; set; }

        public double BALANCE { get; set; }

        [StringLength(255)]
        public string ENTRY_USER_ID { get; set; }

        [StringLength(255)]
        public string VFD_USER_ID { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime ENTRY_DATE { get; set; }

        [StringLength(255)]
        public string VFD_DATE { get; set; }

        [StringLength(255)]
        public string REF_NUM { get; set; }

        [StringLength(255)]
        public string INSTRMNT_TYPE { get; set; }

        [StringLength(255)]
        public string INSTRMNT_DATE { get; set; }

        [StringLength(255)]
        public string INSTRMNT_NUM { get; set; }

        [StringLength(255)]
        public string INSTRMNT_ALPHA { get; set; }

        [StringLength(255)]
        public string TRAN_RMKS { get; set; }

        [StringLength(255)]
        public string CUST_ID { get; set; }

        [StringLength(255)]
        public string BR_CODE { get; set; }

        [StringLength(255)]
        public string TRAN_CRNCY_CODE { get; set; }

        [StringLength(255)]
        public string SOL_ID { get; set; }

        [StringLength(255)]
        public string BANK_CODE { get; set; }

        [StringLength(255)]
        public string ACC_TYPE { get; set; }

        [StringLength(255)]
        public string ACNO { get; set; }

        [StringLength(255)]
        public string TXN_ORIGIN { get; set; }

        [StringLength(255)]
        public string INTFLAG { get; set; }

        [StringLength(255)]
        public string ORG_TRAN_ID { get; set; }

        [StringLength(255)]
        public string WLT_TRAN_ID { get; set; }

        [StringLength(255)]
        public string REMARKS { get; set; }

        [StringLength(255)]
        public string VOUCHER_NO { get; set; }

        [StringLength(255)]
        public string BR_VOUCHER_NO { get; set; }

        [StringLength(5)]
        public string TRN_MODE { get; set; }

        [StringLength(255)]
        public string CHQ_DD_NO { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime CHQ_DD_DATE { get; set; }

        [StringLength(255)]
        public string ACC_NAME { get; set; }
    }
}
