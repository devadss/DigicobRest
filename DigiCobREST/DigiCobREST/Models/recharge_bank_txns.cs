namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class recharge_bank_txns
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string TXN_ID { get; set; }

        [StringLength(255)]
        public string WLT_TXN_ID { get; set; }

        [StringLength(255)]
        public string TYPE { get; set; }

        [StringLength(255)]
        public string PURTICULAR { get; set; }

        public double? AMOUNT { get; set; }

        public double? SRV_CHARGES { get; set; }

        [StringLength(255)]
        public string CUST_ID { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? TXN_DATE { get; set; }

        [StringLength(10)]
        public string STATUS { get; set; }

        [StringLength(20)]
        public string MOB_ACC_NO { get; set; }

        [StringLength(255)]
        public string BANK_REF_ID { get; set; }
    }
}
