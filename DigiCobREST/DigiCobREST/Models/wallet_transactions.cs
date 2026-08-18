namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class wallet_transactions
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string TRANS_ID { get; set; }

        [StringLength(255)]
        public string TRANS_FOR { get; set; }

        public double? TRANS_AMT { get; set; }

        public double? BALANCE { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? TRANS_DATE { get; set; }

        [StringLength(255)]
        public string WALLET_ID { get; set; }

        [StringLength(255)]
        public string CUST_ID { get; set; }

        [StringLength(255)]
        public string WLT_TRANS_ID { get; set; }

        public short? STATUS { get; set; }

        [StringLength(255)]
        public string REMARKS { get; set; }

        [StringLength(255)]
        public string MODE { get; set; }

        [StringLength(255)]
        public string ADDL_CHARGE { get; set; }
    }
}
