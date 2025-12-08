using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_MailCredentials")]
    public class MM_MailCredentials
    {
        [Key]
        public int MailCredentialId { get; set; }
        public Nullable<long> FacilityId { get; set; }
        public Nullable<int> ModuleId { get; set; }
        public string MailId { get; set; }
        public string Password { get; set; }
        public string MailHeader { get; set; }
        public Nullable<bool> IsDelete { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public string ScreenName { get; set; }

        [NotMapped]
        public int MCModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        public MM_MailCredentials Clone()
        {
            return (MM_MailCredentials)this.MemberwiseClone();
        }
    }
}
