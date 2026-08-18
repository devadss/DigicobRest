namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class digicob_settings
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string SETTINGS_ID { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? ADDED_DATE { get; set; }

        [StringLength(255)]
        public string MODE { get; set; }
    }
}
