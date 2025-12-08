using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_User_ADStaging")]
    public class User_ADStaging
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ADStagingId { get; set; }
        public Guid GUID { get; set; }
        public string UserName { get; set; }
        public Nullable<long> Facility { get; set; }
        public string MailId { get; set; }
        public string EmployeeId { get; set; }
        public string MobileNumber { get; set; }
        public Nullable<DateTime> DOB { get; set; }
        public string Department { get; set; }
        public string PrimaryDesignation { get; set; }
        public string Gender { get; set; }
        public string Status { get; set; }
        public Nullable<DateTime> InactiveDate { get; set; }
        public string ADUserLogonName { get; set; }
        public DateTime? DateTime { get; set; }
        public string ErrorMessage { get; set; }
        public Nullable<long> NoOfRecords { get; set; }
        public Nullable<long> NoOfErrorRecords { get; set; }
        public Nullable<bool> NewRecordFlag { get; set; }
        public Nullable<bool> UpdateRecordFlag { get; set; }
        public Nullable<DateTime> DOH { get; set; }
        public Nullable<bool> ErrorFlag { get; set; }
    }
}
