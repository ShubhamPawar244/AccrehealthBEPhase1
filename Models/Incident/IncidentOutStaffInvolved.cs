using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Incident_OutStaffInvolved")]
    public class IncidentOutStaffInvolved
    {
        [Key]
        public long OutStaffInvolvedId { get; set; }
        public long? IncidentId { get; set; }
        public int? RowNo { get; set; }
        public string OutStaffId { get; set; }
        public string OutStaffName { get; set; }
        public int? OutStaffAge { get; set; }
        public string OutStaffGender { get; set; }
        public int? DepartmentId { get; set; }
        public string CompanyName { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public string DepartmentName { get; set; }
    }
}
