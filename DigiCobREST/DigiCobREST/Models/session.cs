namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class session
    {
        [Key]
        public string sess_id { get; set; }

        [Required]
        public byte[] sess_data { get; set; }

        public int sess_time { get; set; }

        public int sess_lifetime { get; set; }
    }
}
