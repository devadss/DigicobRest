namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class state_master
    {
        public int ID { get; set; }

        [StringLength(100)]
        public string STATE_ID { get; set; }

        [StringLength(3)]
        public string STATE_CODE { get; set; }

        [StringLength(50)]
        public string STATE_NAME { get; set; }

        [StringLength(10)]
        public string COUNTRY_ID { get; set; }

        public short? STATUS { get; set; }

        [StringLength(30)]
        public string CREATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CREATED_DATE { get; set; }

        [StringLength(30)]
        public string UPDATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? UPDATED_DATE { get; set; }
    }
}
