using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Incident_VisitorInvolved")]
    public class IncidentVisitorInvolved
    {
        [Key]
        public long VisitorInvolvedId { get; set; }
        public long? IncidentId { get; set; }
        public int? RowNo { get; set; }
        public string VisitorName { get; set; }
        public int? VisitorAge { get; set; }
        public string VisitorGender { get; set; }
        public int? DepartmentId { get; set; }
        public string ReasonforVisit { get; set; }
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
