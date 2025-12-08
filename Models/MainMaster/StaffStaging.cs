using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_User_Staging")]
    public class StaffStaging
    {
        [Key]
        public long StagingId { get; set; }
        public Guid GUID { get; set; }
        public string StaffName { get; set; }                
        public Nullable<long>Facility { get; set; }
        public string MailId { get; set; }
        public string EmployeeId { get; set; }
        public string MobileNumber { get; set; }
        public Nullable<DateTime>DOB { get; set; }
        public Nullable<int> Age { get; set; }
        public Nullable<int> Department { get; set; }
        public Nullable<int>PrimaryDesignation { get; set; }
        public string Gender { get; set; }
        //public string Password { get; set; }
        public Nullable<int>EmploymentType { get; set; }
        public Nullable<int> StaffCategory { get; set; }
        public Nullable<long> ReportingTo { get; set; }
        public string SecondaryDesignation { get; set; }
        public Nullable<int> PhysicianLevel { get; set; }        
        public Nullable<int> EmployeeSubtype { get; set; }
        public string Status { get; set; }
        public Nullable<DateTime> InactiveDate { get; set; }
        public string DepartmentHOD { get; set; }
        public string DepartmentIncharge { get; set; }                
        public string ADUserLogonName { get; set; }
        public string FileName { get; set; }
        public DateTime DateTime { get; set; }
        public string ErrorMessage { get; set; }
        public Nullable<long>NoOfRecords { get; set; }
        public Nullable<long> NoOfErrorRecords { get; set; }
        public bool NewRecordFlag { get; set; }
        public bool UpdateRecordFlag { get; set; }
        public Nullable<DateTime> DOH { get; set; }
    }
}
