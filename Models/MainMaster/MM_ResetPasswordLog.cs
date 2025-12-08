using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_mm_resetPasswordLinkLog")]
    public class MM_ResetPasswordLog
    {
        [Key]
        public long Autoid { get; set; }

        public string EmployeeId { get; set; }

        public long? FacilityId { get; set; }

        public string ResetURLLink { get; set; }

        public DateTime? LinkExpiryDate { get; set; }

        public bool? IsPasswordReset { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
