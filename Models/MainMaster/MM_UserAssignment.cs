using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using WebAPI.Models.Common;

namespace WebAPI.Models.MainMaster
{
    [Table("tbl_MM_UserAssignment")]
    public class MM_UserAssignment
    {
        [Key]
        public long UserAssignmentId { get; set; }
        public Nullable<int> RoleId { get; set; }
        public Nullable<long> DefaultFacilityId { get; set; }
        public string AdditionalFacilityId { get; set; }
        public Nullable<long> UserId { get; set; }
        public Nullable<long> CreatedBy { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<long> ModifiedBy { get; set; }
        public Nullable<DateTime> ModifiedDate { get; set; }
        public Nullable<bool> IsDelete { get; set; }
        public string ScreenName { get; set; }

        [NotMapped]
        public string EmployeeID { get; set; }

         [NotMapped]
        public string DepartmentName { get; set; }

         [NotMapped]
        public string DesignationName { get; set; }
        
        
        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public string AssignedRoles { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }
        [NotMapped]
        public string UserName { get; set; }
        [NotMapped]
        public string CreatedUser { get; set; }
        [NotMapped]
        public string ModifiedUser { get; set; }
        
        [NotMapped]
        public string ActiveStatus { get; set; }
        [NotMapped]
        public int StaffCategoryId { get; set; }
         [NotMapped]
        public int DepartmentId { get; set; }
         [NotMapped]
        public int DesignationId { get; set; }
        
        [NotMapped]
        public string Facility { get; set; }
        [NotMapped]
        public string DefaultFacility { get; set; }
        [NotMapped]
        public string StaffCategoryName { get; set; }
        [NotMapped]
        public List<UserAssignFacility> Facilities { get; set; }

        [NotMapped]
        public string Roles { get; set; }

        public List<Role> RoleList { get; set; }
        public MM_UserAssignment Clone()
        {
            return (MM_UserAssignment)this.MemberwiseClone();
        }
    }

    public class Role
    {
        public int RoleId { get; set; }
        public string AdditionalFacilityId { get; set; }
        public int IsDelete { get; set; }
    }
    public class UserAssignFacility
    {
        [Key]
        public long FacilityId { get; set; }
        public string FacilityCode { get; set; }
        public string FacilityName { get; set; }
        public string CompanyName { get; set; }
    }
    public class UserAssignmentListParams
    {
        //Given below params are default which must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacility { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }

        //Given below staff list specific params, it is optional
        public string FacilityId { get; set; }
        public int SearchStaffId { get; set; }
        public string EmployeeId { get; set; }
        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }
        public int StaffCategoryId { get; set; }
        public string ActiveStatus { get; set; }
        public int ApplicationRole { get; set; }
    }
    public class UpdateUserAssignment
    {
        public int DefaultFacilityId { get; set; }
        public int UserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public int LoginUserId { get; set; }
        public List<RoleAssignment> RoleList { get; set; }
    }

    public class RoleAssignment
    {
        public int RoleId { get; set; }
        public string AdditionalFacilityId { get; set; }
        public bool IsDelete { get; set; }
    }

    public class DownloadData
    {
        //[Key]
        // public long UserAssignmentId { get; set; }
        public int SNo { get; set; }
        public String Facility { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeID { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string StaffCategory { get; set; }
        public string AssignedRoles { get; set; }
        public string Status { get; set; }
        public MM_UserAssignment Clone()
        {
            return (MM_UserAssignment)this.MemberwiseClone();
        }
    }

}
