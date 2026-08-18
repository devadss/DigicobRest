namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class cast_master
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string ID_CASTE { get; set; }

        [StringLength(255)]
        public string CASNAME { get; set; }

        [StringLength(255)]
        public string CASTETYPE { get; set; }

        [StringLength(255)]
        public string FK_RELIGION { get; set; }

        [StringLength(255)]
        public string CREATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CREATEDDATE { get; set; }

        public short? STATUS { get; set; }
    }
}
