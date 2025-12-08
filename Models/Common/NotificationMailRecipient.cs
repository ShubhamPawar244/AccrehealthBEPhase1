using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models.Common
{
    [Table("tbl_NotificationMailRecipient")]
    public class NotificationMailRecipient
    {
        [Key]
        public long MailRecipientId { get; set; } 
        public int? MailTaskId { get; set; }
        [MaxLength(50)]
        public string UserType { get; set; }
        [MaxLength(10)]
        public string SenderType { get; set; }
        public int? RoleId { get; set; }
       
        [MaxLength(80)]
        public string DesignationName { get; set; }
        public int? DesignationId { get; set; }
        public long? DesignationFacilityId { get; set; }
       // public long? StaffFacilityId { get; set; }
        public long? UserId { get; set; }
        public bool? IsDelete { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public NotificationMailRecipient Clone()
        {
            return (NotificationMailRecipient)this.MemberwiseClone();
        }
    }

    public class MailSendUsersList
    {
        public string UserName { get; set; }
        public string MailId { get; set; }
        public string SenderType { get; set; }
        public long UserId { get; set; }
    }
}
