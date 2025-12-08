using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_User")]
    public class StaffMaster
    {
        [Key]
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string password { get; set; }
        public int DefaultFacilityId { get; set; }
        public string MailId { get; set; }
        public string EmployeeID { get; set; }
        public string MobileNumber { get; set; }
        public Nullable<DateTime> Dob { get; set; }
        public Nullable<int> Age { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public Nullable<int> DesignationId { get; set; }
        public string Gender { get; set; }
        public string Password { get; set; }
        public Nullable<bool> IsPhysician { get; set; }
        public Nullable<int> EmploymentTypeId { get; set; }
        public Nullable<int> PhysicianLevelId { get; set; }
        public Nullable<int> StaffCategoryId { get; set; }
        public Nullable<int> EmployeeSubTypeId { get; set; }
        public string UserImage { get; set; }
        public Nullable<DateTime> Doh { get; set; }
        public string ActiveStatus { get; set; }
        public string DepartmentHod { get; set; }
        public string DepartmentIncharge { get; set; }
        public string SecondaryDesignationID { get; set; }
        public string EmpSignature { get; set; }
        public string ADUserLogonName { get; set; }
        public Nullable<int> ReportingTo { get; set; }
        public Nullable<DateTime> InActiveDate { get; set; }
        public Nullable<DateTime> LastLoginDateTime { get; set; }
        public Nullable<bool> IsUserLocked { get; set; }
        public Nullable<bool> IsCreatedByDataSync { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public bool IsDelete { get; set; }

    }

    public class PasswordMaster
    {
        public long UserId { get; set; }
        public string password { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public long FacilityId { get; set; }
        public PasswordMaster Clone()
        {
            return (PasswordMaster)this.MemberwiseClone();
        }
    }

    public class MergeUserSave
    {
        public long FromUserId { get; set; }
        public long ToUserId { get; set; }
        public string Remarks { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long LoginUserId { get; set; }
        public long FacilityId { get; set; }
    }
}
