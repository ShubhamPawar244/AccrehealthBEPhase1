using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_CustomDashboard")]   
    public class CustomDashboards
    {
        [Key]
        public long CustomDashboardId { get; set; }
        public string DashboardName { get; set; }
        public long FacilityId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }

    }

    public class CustomDashboardParams
    {
        public long CustomDashboardId { get; set; }
        public string DashboardName { get; set; }
        public long FacilityId { get; set; }
        public long HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public List<CustomDashboardDetails> CustomDashboardDetails { get; set; }

    }
    public class CustomDashboardFilterParams
    {
        public long CustomDashboardId { get; set; }
        public string DashboardName { get; set; }
        public int FacilityId { get; set; }
        public string DepartmentId { get; set; }
        public int Year { get; set; }
        public int IncidentDetailID { get; set; }
        public long HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }

    }
}
