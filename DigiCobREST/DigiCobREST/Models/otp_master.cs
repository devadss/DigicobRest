namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class otp_master
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string ACID { get; set; }

        public int? OTP { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CREATED_TIME { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? EXPIRY_TIME { get; set; }

        [StringLength(255)]
        public string MOBILE_NO { get; set; }

        [StringLength(255)]
        public string PURTICULAR { get; set; }

        public short? STATUS { get; set; }
    }
}
