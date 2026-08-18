namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class master
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string CODE { get; set; }

        [StringLength(255)]
        public string BANK_MASTER_CODE { get; set; }

        [StringLength(255)]
        public string SHORT_NAME { get; set; }

        [StringLength(255)]
        public string MASTER_NAME { get; set; }

        [StringLength(255)]
        public string CATEGORY { get; set; }

        [StringLength(255)]
        public string CREATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CREATED_DATE { get; set; }

        public short? STATUS { get; set; }
    }
}
