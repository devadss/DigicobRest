namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("test")]
    public partial class test
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string IP_ACCESSED { get; set; }

        [StringLength(255)]
        public string TIME_ACCESSED { get; set; }

        [StringLength(255)]
        public string REF_ID { get; set; }

        [StringLength(255)]
        public string REMARKS { get; set; }
    }
}
