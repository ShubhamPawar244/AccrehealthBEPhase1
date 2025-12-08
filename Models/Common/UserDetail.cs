using System;
using System.Collections.Generic;
using WebAPI.Models.MainMaster;

namespace WebAPI.Models.Common
{
    public class UserDetail
    {

        public long UserId { get; set; }
        public string EmployeeID { get; set; }
        public string UserName { get; set; }
        public string UserImage { get; set; }
        public Nullable<long> DefaultFacilityId { get; set; }
        public string CompanyCode { get; set; }
        public List<FacilityList> ApplicableFacilities { get; set; }
        public List<RoleList> ApplicableRoles { get; set; }
        public int StaffCategoryId { get; set; }
        public string StaffCategoryName { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int? DesignationId { get; set; }
        public string DesignationName { get; set; }

    }




    public class UserDetailReset
    {
        public long UserId { get; set; }
        public string EmployeeID { get; set; }
        public string UserName { get; set; }
        public string UserImage { get; set; }
        public Nullable<long> DefaultFacilityId { get; set; }       
    }



    public class FacilityList
    {
        public long FacilityId { get; set; }
        public string FacilityCode { get; set; }
        public string FacilityName { get; set; }
        public string CompanyName { get; set; }
        public string CompanyCode { get; set; }
        public string RegionCode { get; set; }
        public bool? IsActive { get; set; }
    }
    public class RoleList
    {
        public int RoleId { get; set; }
        public string ApplicationRole { get; set; }
    }
}
