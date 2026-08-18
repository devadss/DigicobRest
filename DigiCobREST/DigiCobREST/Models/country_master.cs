namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class country_master
    {
        public int ID { get; set; }

        [StringLength(10)]
        public string COUNTRY_ID { get; set; }

        [StringLength(15)]
        public string COUNTRY_CODE { get; set; }

        [StringLength(100)]
        public string COUNTRY_NAME { get; set; }

        [StringLength(10)]
        public string CONTINENT_ID { get; set; }

        public short? STATUS { get; set; }

        [StringLength(30)]
        public string CREATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CREATED_DATE { get; set; }

        [StringLength(30)]
        public string UPDATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? UPDATED_DATE { get; set; }

        [Required]
        [StringLength(20)]
        public string ISO_CODE { get; set; }
    }
}
