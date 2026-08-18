namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class error_logs
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string ER_DESC { get; set; }

        [StringLength(255)]
        public string ER_NO { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? ER_GEN_DATE { get; set; }

        [StringLength(255)]
        public string ER_FUNC { get; set; }

        [StringLength(255)]
        public string ER_FILE { get; set; }

        [StringLength(255)]
        public string ER_TYPE { get; set; }
    }
}
