namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class area_master
    {
        public int ID { get; set; }

        [StringLength(20)]
        public string ID_AREA { get; set; }

        [StringLength(255)]
        public string AREA_NAME { get; set; }

        [StringLength(255)]
        public string AREA_TYPE { get; set; }

        [StringLength(255)]
        public string DISTRICT_ID { get; set; }

        [StringLength(255)]
        public string CREATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CREATED_DATE { get; set; }

        public short? STATUS { get; set; }
    }
}
