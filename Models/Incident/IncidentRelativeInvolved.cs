using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Incident_RelativeInvolved")]
    public class IncidentRelativeInvolved
    {
        [Key]
        public long RelativeInvolvedId { get; set; }
        public long IncidentId { get; set; }
        public int RowNo { get; set; }
        public string PatientId { get; set; }
        public string PatientName { get; set; }
        public string RelativeName { get; set; }
        public int? RelativeAge { get; set; }
        public string RelativeGender { get; set; }
        public int? DepartmentId { get; set; }
        public string RoomNo { get; set; }
        public string Relationship { get; set; }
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
