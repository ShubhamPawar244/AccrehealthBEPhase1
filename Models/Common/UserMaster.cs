using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.MainMaster;

namespace WebAPI.Models.Common
{
    [Table("tbl_MM_User")]
    public class UserMaster
    {
        [Key]
        //public long userId { get; set; }
        //public string UserName { get; set; }
        //public string password { get; set; }
        //public int DefaultFacilityId { get; set; }
        //public string MailId { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; }
        public Nullable<long> DefaultFacilityId { get; set; }
        public string EmployeeID { get; set; }
        public string MobileNumber { get; set; }
        public string MailId { get; set; }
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
        public Nullable<long> ReportingTo { get; set; }
        public string EmpSignature { get; set; }
        public Nullable<DateTime> InActiveDate { get; set; }            
        public Nullable<DateTime> LastLoginDateTime { get; set; }
        public Nullable<bool> IsUserLocked { get; set; }
        public string ADUserLogonName { get; set; }
        public Nullable<bool> IsCreatedByDataSync { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public bool IsDelete { get; set; }
        public string ScreenName { get; set; }        
        public string FormData { get; set; }
        public Nullable<bool> IsShowPendingHomeDashboard { get; set; }
        public Nullable<bool> IsPasswordExpired { get; set; }


        // Non-mapped property
        [NotMapped]
        public List<FormMetaData> FormBuilderData { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }
        
        [NotMapped]
        public int ModuleId { get; set; }
        
        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public int LoginUserId { get; set; }


        [NotMapped]
        public string DepartmentName { get; set; }

        [NotMapped]
        public string PrimaryDesignation { get; set; }

        [NotMapped]
        public string SecondaryDesignation { get; set; }

        [NotMapped]
        public string StaffCategoryName { get; set; }

        [NotMapped]
        public string EmployeeType { get; set; }

        [NotMapped]
        public string EditedByName { get; set; }
       
        [NotMapped]
        public Nullable<bool> IsAccreAdmin { get; set; }
        public UserMaster Clone()
        {
            return (UserMaster)this.MemberwiseClone();
        }

    }

    public class StaffListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }

        //Given below staff list specific params, it is optional
        public string FacilityId { get; set; }
        public int SearchStaffId { get; set; }
        public int EmploymentTypeId { get; set; }
        public int DepartmentId { get; set; }
        public string EmployeeId { get; set; }
        public int DesignationId { get; set; }
        public int StaffCategoryId { get; set; }
        public string ActiveStatus { get; set; }
        public string ADUserLogonName { get; set; }
        public string Keyword { get; set; }
    }

    public class SearchStaffListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public string Keyword { get; set; }
    }

    public class UserUnlockList
    {
        public long UserId { get; set; }

        public int ModuleId { get; set; }

        public int MenuId { get; set; }

        public int LoginUserId { get; set; }

    }
    public class UserAuthResult
    {
        public UserMaster AuthUser { get; set; }
        public GroupConfig GroupConfig { get; set; }
        public string ResetLink { get; set; }

        public string Message { get; set; }

        public int StatusCode { get; set; }
    }

    public class FormMetaData
    { 
        public string id { get; set; }
        public string name { get; set; }
        public string custom_name { get; set; }
        public object value { get; set; }
    }

    public class UserMailOTP
    {
        public string EmployeeId { get; set; }
        public string OTP { get; set; }
    }
}
