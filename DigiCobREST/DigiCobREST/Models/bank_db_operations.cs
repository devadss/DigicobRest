namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class bank_db_operations
    {
        public int ID { get; set; }

        [StringLength(50)]
        public string OPR_CODE { get; set; }

        [StringLength(255)]
        public string OPR_NAME { get; set; }

        [StringLength(255)]
        public string BANK_TABLE_NAME { get; set; }

        public short? DEL_STATUS { get; set; }

        public short? STATUS { get; set; }

        [StringLength(255)]
        public string CREATED_BY { get; set; }
    }
}
