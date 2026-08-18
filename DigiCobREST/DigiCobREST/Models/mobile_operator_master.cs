namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class mobile_operator_master
    {
        public int ID { get; set; }

        public int? OPR_ID { get; set; }

        [StringLength(255)]
        public string OPR_NAME { get; set; }

        [StringLength(255)]
        public string TYPE { get; set; }
    }
}
