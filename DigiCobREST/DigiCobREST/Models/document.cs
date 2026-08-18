namespace DigiCobREST.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class document
    {
        public int ID { get; set; }

        [StringLength(255)]
        public string REF_NO                    { get; set; }

        public string PROOF_OF_IDENTITY_DATA    { get; set; }

        public string PROOF_OF_ADDRESS_DATA     { get; set; }
            
        public string DOB_PROOF_DATA { get; set; }

        public string SIGNATURE_DATA { get; set; }

        public string PHOTOGRAPH_DATA { get; set; }

        public string FINGER_PRINT_DATA { get; set; }

        public short? IS_ACTIVE { get; set; }

        [StringLength(30)]
        public string ID_FORMAT { get; set; }

        [StringLength(30)]
        public string ADDR_FORMAT { get; set; }

        [StringLength(30)]
        public string DOB_FORMAT { get; set; }

        [StringLength(30)]
        public string SIGN_FORMAT { get; set; }

        [StringLength(30)]
        public string PHOTO_FORMAT { get; set; }

        [StringLength(30)]
        public string FINGER_PRINT_FORMAT { get; set; }
    }
}
