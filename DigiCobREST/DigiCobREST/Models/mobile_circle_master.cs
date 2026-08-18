namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class mobile_circle_master
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string CIR_ID { get; set; }

        [StringLength(255)]
        public string CIR_NAME { get; set; }
    }
}
