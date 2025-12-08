using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_PasswordPolicy")]
    public class PasswordPolicy
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PasswordPolicyId {  get; set; } 
        public int? MinLength { get; set; }
        public int? MinLowerAlphabets { get; set; }
        public int? MinUpperAlphabets { get; set; }
        public int? MinDigits { get; set; }
        public int? PasswordExpiryDays { get; set; }
        public int? WrongPasswordAttempt { get; set; }
        public bool? IsMailTwoFactor { get; set; }
        public long? CreatedBy { get; set; } // Nullable bigint

        public DateTime? CreatedDate { get; set; } // Nullable datetime

        public long? ModifiedBy { get; set; } // Nullable bigint

        public DateTime? ModifiedDate { get; set; } // Nullable datetime

        public bool? IsDelete { get; set; } // Nullable bit (boolean)

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public long FacilityId { get; set; }

        public PasswordPolicy Clone()
        {
            return (PasswordPolicy)this.MemberwiseClone();
        }
    }
}
