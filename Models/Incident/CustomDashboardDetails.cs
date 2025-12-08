using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_CustomDashboardDetails")]
    public class CustomDashboardDetails
    {
        [Key]
        public long CustomDashboardDetailId { get; set; }
        public long CustomDashboardId { get; set; }
        public string DepartmentId { get; set; }
        public long IncidentDetailId { get; set; }
        public int ChartType { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }
    }

    public class IncidentCustomDashboardDetails
    {
        public long HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long CustomDashboardDetailId { get; set; }
        public long CustomDashboardId { get; set; }
        public string DepartmentId { get; set; }
        public long IncidentDetailId { get; set; }
        public int ChartType { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsDelete { get; set; }
    }


}
