namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class category_master
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string CAT_CODE { get; set; }

        [StringLength(255)]
        public string CAT_NAME { get; set; }

        [StringLength(255)]
        public string CREATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CREATED_DATE { get; set; }

        public short? STATUS { get; set; }
    }
}
