using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models.Common
{
    [Table("tbl_NotificationTaskList_Variable")]
    public class NotificationTaskVariable
    {
        [Key]
        public long VariableFieldsId { get; set; }   
        public int MailTaskId { get; set; } 

        [MaxLength(100)]
        public string VariableName { get; set; }

        [MaxLength(1000)]
        public string ButtonLink { get; set; } 

        public int OrderNo { get; set; } 

        public bool IsDelete { get; set; } 
    }


}
