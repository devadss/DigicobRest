namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class bank_field_mapping_master
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string CATEGORY { get; set; }

        [StringLength(255)]
        public string BANK_FIELD { get; set; }

        [StringLength(255)]
        public string APP_TABLE { get; set; }

        [StringLength(255)]
        public string APP_FIELD { get; set; }

        [StringLength(255)]
        public string FUNCT_NAME { get; set; }

        [StringLength(255)]
        public string PARAM_A { get; set; }

        [StringLength(255)]
        public string PARAM_B { get; set; }

        [StringLength(255)]
        public string PARAM_C { get; set; }

        public short? DEL_STATUS { get; set; }

        public short? STATUS { get; set; }
    }
}
