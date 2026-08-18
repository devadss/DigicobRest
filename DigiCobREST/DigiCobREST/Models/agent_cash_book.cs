namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class agent_cash_book
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string AGENT_ID { get; set; }

        [StringLength(255)]
        public string TRAN_ID { get; set; }

        public double? AMOUNT { get; set; }

        [StringLength(255)]
        public string PURTICULAR { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? TRAN_DATE { get; set; }

        public double? BALANCE { get; set; }

        [StringLength(255)]
        public string ENTRY_BY { get; set; }

        [StringLength(255)]
        public string VERIFIED_BY { get; set; }

        [StringLength(255)]
        public string REMARKS { get; set; }
    }
}
