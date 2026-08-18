namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class user_master
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string USER_ID { get; set; }

        [StringLength(255)]
        public string USER_CODE { get; set; }

        [StringLength(255)]
        public string USER_TITLE { get; set; }

        [StringLength(255)]
        public string USER_FIRST_NAME { get; set; }

        [StringLength(255)]
        public string USER_MIDDLE_NAME { get; set; }

        [StringLength(255)]
        public string USER_LAST_NAME { get; set; }

        [StringLength(255)]
        public string USER_INITIALS { get; set; }

        [StringLength(255)]
        public string USER_NAME { get; set; }

        [StringLength(255)]
        public string EMAIL_ID { get; set; }

        [StringLength(255)]
        public string PASSWORD { get; set; }

        [StringLength(255)]
        public string MOBILE_NO { get; set; }

        [StringLength(255)]
        public string CONTACT_NO { get; set; }

        [StringLength(10)]
        public string USER_SEX { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DOB { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DOJ { get; set; }

        [StringLength(255)]
        public string USER_CLASS { get; set; }

        [StringLength(255)]
        public string USER_GRADE { get; set; }

        [StringLength(255)]
        public string USER_DESIGNATION { get; set; }

        [StringLength(255)]
        public string USER_DEPARTMENT { get; set; }

        [StringLength(255)]
        public string REGION { get; set; }

        [StringLength(255)]
        public string BRANCH_CODE { get; set; }

        [StringLength(255)]
        public string FK_USERGROUP { get; set; }

        public short? STATUS { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? PASSWORD_EXPIRY_DATE { get; set; }

        [StringLength(255)]
        public string PASSWORD_CHANGE_DATE { get; set; }

        public short? IS_LOCKED { get; set; }

        public short? DEL_FLAG { get; set; }

        [StringLength(255)]
        public string IMEI_NUMBER { get; set; }

        public int? PASSWORD_WRONG_COUNT { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? PASSWORD_WRONG_DATE { get; set; }

        [StringLength(10)]
        public string USER_ROLE { get; set; }
    }
}
