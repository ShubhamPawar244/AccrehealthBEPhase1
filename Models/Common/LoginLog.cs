using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_MM_UserLoginLog")]
    public class LoginLog
    {
        [Key]
        public long LoginId {get;set;}
        public long UserId {get;set;}
        public string IpAddress { get; set; }
        public DateTime LoginDateTime { get;set;}
    }
}
