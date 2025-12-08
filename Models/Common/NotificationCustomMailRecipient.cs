using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_NotificationCustomMailRecipient")]
    public class NotificationCustomMailRecipient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long CustomMailRecpId { get; set; }
        public int? MailTaskId { get; set; }
        public string SenderType { get; set; }
        public string CustomRoles { get; set; }
        public bool? IsNotify { get; set; }
        public bool? IsDelete { get; set; }
    }

    public class NotificationCustomRoles
    { 
        public string SenderType { get; set; }
        public string CustomRoles { get; set; }
    }
}
