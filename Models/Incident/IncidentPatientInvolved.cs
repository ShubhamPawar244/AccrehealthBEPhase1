using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_Incident_PatientInvolved")]
    public class IncidentPatientInvolved
    {
        [Key]
        public long PatientInvolvedId { get; set; }
        public long IncidentId { get; set; }
        public int RowNo { get; set; }
        public string PatientId { get; set; }
        public string PatientName { get; set; }
        public int? Age { get; set; }
        public string Gender { get; set; }
        public int? DepartmentId { get; set; }
        public string RoomNo { get; set; }
        public long? PhysicianUserId { get; set; }
        public string Diagnosis { get; set; }
        public string VisitId { get; set; }
        public bool IsPhysicianNotified { get; set; }
        public long? NotifiedPhysicianUserId { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public string PatientDepartment { get; set; }

        [NotMapped]
        public string PhysicianName { get; set; }

        [NotMapped]
        public string PhysicianDepartment { get; set; }

        [NotMapped]
        public string PhysicianDesignation { get; set; }

        [NotMapped]
        public string NotifiedPhysicianName { get; set; }

        [NotMapped]
        public string NotifiedPhysicianDepartment { get; set; }

        [NotMapped]
        public string NotifiedPhysicianDesignation { get; set; }
    }

}
