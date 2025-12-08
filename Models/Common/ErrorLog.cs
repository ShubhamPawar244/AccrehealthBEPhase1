using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Common
{
    [Table("tbl_ErrorLog")]
    public class ErrorLog
    {
        public long Id { get; set; }
        public Nullable<int> ModuleId { get; set; }
        public Nullable<int> MenuId { get; set; }
        public string Action { get; set; }
        public string ErrorMessage { get; set; }
        public string StackTrace { get; set; }
        public Nullable<long> Username { get; set; }
        public Nullable<DateTime> LoggedAt { get; set; }
    }
}
