namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class customer_wallet
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string WALLET_ID { get; set; }

        [StringLength(255)]
        public string CUST_ID { get; set; }

        [StringLength(255)]
        public string SENDER_ID { get; set; }

        [StringLength(255)]
        public string MOBILE { get; set; }

        public double? BALANCE { get; set; }

        public short? STATUS { get; set; }

        public short? APPROVED { get; set; }

        [StringLength(255)]
        public string WALLET_PASSWORD { get; set; }

        public short? DEL_FLAG { get; set; }
    }
}
