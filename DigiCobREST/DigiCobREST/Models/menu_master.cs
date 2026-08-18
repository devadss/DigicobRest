namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class menu_master
    {
        [Key]
        public int MENUID { get; set; }

        public int? PARENTID { get; set; }

        public int? MENUORDER { get; set; }

        [StringLength(255)]
        public string MENUSTRING { get; set; }

        [StringLength(255)]
        public string MENUIMAGE { get; set; }

        [StringLength(50)]
        public string USER_ROLE { get; set; }

        public int? ENABLED { get; set; }

        [StringLength(255)]
        public string TOOLTIP { get; set; }

        [StringLength(255)]
        public string LINKPAGE { get; set; }

        [StringLength(255)]
        public string MENU_LINK_ID { get; set; }
    }
}
