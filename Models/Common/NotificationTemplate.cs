using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models.Common
{
    [Table("tbl_NotificationTemplate")]
    public class NotificationTemplate
    {
        [Key]
        public int TemplateId { get; set; }
        public int MailTaskId { get; set; }
        [MaxLength(500)]
        public string MailSubject { get; set; }
        public string DefaultTemplate { get; set; }
        public string CustomTemplate { get; set; }
        public bool IsDelete { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
       
        [ForeignKey("MailTaskId")]
        public NotificationTaskList NotificationTaskList { get; set; }
        
        [NotMapped]
        public int PageMenuId { get; set; }
        
        [NotMapped]
        public int LoginUserId { get; set; }
       
        [NotMapped]
        public int ModuleId { get; set; }
        
        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public List<NotificationMailRecipient> notificationMailRecipient { get; set; }
        public NotificationTemplate Clone()
        {
            return (NotificationTemplate)this.MemberwiseClone();
        }
    }

    public class NotificationListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }

        //Given below notification list specific params, it is optional
        public int MailTaskId { get; set; }
        public int PageMenuId { get; set; }

    }

}
