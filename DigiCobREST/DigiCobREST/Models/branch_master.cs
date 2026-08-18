namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class branch_master
    {
        public int ID { get; set; }

        [StringLength(20)]
        public string BRANCH_ID { get; set; }

        [StringLength(255)]
        public string BRANCH_CODE { get; set; }

        [StringLength(255)]
        public string BRANCH_NAME { get; set; }

        [StringLength(255)]
        public string CBS_BRANCH_CODE { get; set; }

        [StringLength(255)]
        public string IFSC_CODE { get; set; }

        [StringLength(255)]
        public string ADDRESS_LINE1 { get; set; }

        [StringLength(255)]
        public string ADDRESS_LINE2 { get; set; }

        [StringLength(255)]
        public string ADDRESS_LINE3 { get; set; }

        [StringLength(255)]
        public string ADDRESS_LINE4 { get; set; }

        [StringLength(255)]
        public string PINCODE_ID { get; set; }

        [StringLength(255)]
        public string BRANCH_CONTACT { get; set; }

        [StringLength(255)]
        public string CITY_ID { get; set; }

        [StringLength(255)]
        public string STATE_ID { get; set; }

        [StringLength(255)]
        public string COUNTRY_ID { get; set; }

        [StringLength(255)]
        public string CREATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CREATED_DATE { get; set; }

        [StringLength(255)]
        public string UPDATED_BY { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? UPDATED_DATE { get; set; }

        [StringLength(255)]
        public string IBAN { get; set; }

        [StringLength(255)]
        public string MICR_CODE { get; set; }

        [StringLength(255)]
        public string BIC { get; set; }

        [StringLength(255)]
        public string BSR_CODE { get; set; }

        [StringLength(255)]
        public string BRANCH_MANAGER_NAME { get; set; }

        [StringLength(255)]
        public string CI_HOUSING_CODE { get; set; }

        [StringLength(255)]
        public string REGION_CODE { get; set; }

        [StringLength(255)]
        public string CATEGORY_CODE { get; set; }

        [StringLength(255)]
        public string CLEARING_AREA { get; set; }

        [StringLength(255)]
        public string UID_ISSUED_BY_FIU { get; set; }

        [StringLength(255)]
        public string BraShortName { get; set; }

        [StringLength(255)]
        public string BraBankTitle { get; set; }

        [StringLength(255)]
        public string BraCashBalance { get; set; }

        public short? STATUS { get; set; }
    }
}
