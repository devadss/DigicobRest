namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class religion_master
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string ID_RELIGION { get; set; }

        [StringLength(255)]
        public string RELNAME { get; set; }

        [StringLength(255)]
        public string RELMINORITY { get; set; }

        [StringLength(255)]
        public string RELDESCRIPTION { get; set; }

        [StringLength(255)]
        public string CREATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CREATEDDATE { get; set; }

        public short? STATUS { get; set; }
    }
}
