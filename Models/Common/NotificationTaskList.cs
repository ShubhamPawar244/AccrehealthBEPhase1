using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models.Common
{
    [Table("tbl_NotificationTaskList")]
    public class NotificationTaskList
    {
        [Key]
        public int MailTaskId { get; set; } 

        public int MenuId { get; set; }

        [MaxLength(300)]
        public string MailTask { get; set; } 

        public int ModuleId { get; set; } 

        [MaxLength(20)]
        public string MailType { get; set; } 

        public bool IsDelete { get; set; } 
    }


}
