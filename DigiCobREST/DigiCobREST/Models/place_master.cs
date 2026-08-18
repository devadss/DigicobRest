namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class place_master
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string ID_PLACE { get; set; }

        [StringLength(255)]
        public string PLANAME { get; set; }

        [StringLength(255)]
        public string POST_ID { get; set; }

        [StringLength(255)]
        public string CREATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CREATEDDATE { get; set; }

        public short? STATUS { get; set; }
    }
}
