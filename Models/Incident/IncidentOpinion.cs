using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.MainMaster;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentOpinion")]
    public class IncidentOpinion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long OpinionId { get; set; }

        public string OpinionNo { get; set; }

        public long IncidentId { get; set; }

        public long FacilityId { get; set; }

        public long RequestedUserId { get; set; }

        public string RequestorType { get; set; }

        public DateTime RequestedDate { get; set; } // Changed from 'Date' to 'DateTime?'

        public string RequestorComments { get; set; }

        public long? OpinionUserId { get; set; }

        public DateTime? ResponseDate { get; set; }

        public string OpinionComments { get; set; }

        public bool IsDelete { get; set; }

        public string OpinionStatus { get; set; }

        [NotMapped]
        public string RespondentName { get; set; }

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
        public string InformationRequested { get; set; }

        [NotMapped]
        public DateTime? IncidentDate { get; set; } // Changed to nullable DateTime

        [NotMapped]
        public string IncidentNumber { get; set; }

        [NotMapped]
        public string IncidentDetail { get; set; }

        [NotMapped]
        public string RequestorName { get; set; }

        [NotMapped]
        public string ReplyStatus { get; set; }

        [NotMapped]
        public DateOnly Requesteddateupdate { get; set; }

        [NotMapped]

        public string Comments {  get; set; }

        [NotMapped]

        public string EmployeeID { get; set; }

        [NotMapped]

        public string EmployeeName { get; set; }

        [NotMapped]

        public string Response { get; set; }

        [NotMapped]

        public string SubmittedBy { get; set; }

        [NotMapped]

        public string SubmittedByDepartment { get; set; }

        [NotMapped]

        public DateTime? SubmittedDate { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }

        
        public IncidentOpinion Clone()
        {
            return (IncidentOpinion)this.MemberwiseClone();
        }
    }

    public class IncidentOpinionListParams
    {
        // Default params that must come with values
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public int LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }

        public long IncidentId { get; set; }

        public int IncidentDetailId { get; set; }

        public int InvestigatorId { get; set; }

        public int RequestedUserId { get; set; }

        // Optional params
        public string FacilityId { get; set; }

        public DateTime? IncidentFromDate { get; set; }
        public DateTime? IncidentToDate { get; set; }
    }
    public class IncidentOpinionUpdate
    {
        public IncidentOpinion incidentOpinion { get; set; }
        public string response { get; set; }
    }

    public class IncidentApprovalOpinion
    {
        public long OpinionId { get; set; }
        public string OpinionNo { get; set; }
        public long IncidentId { get; set; }
        public long RequestedUserId { get; set; }
        public DateTime RequestedDate { get; set; }
        public string RequestorComments { get; set; }
        public long? OpinionUserId { get; set; }
        public string FacilityName { get; set; }
        public string OpinionUserName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public DateTime? ResponseDate { get; set; }
        public string OpinionComments { get; set; }
        public string OpinionStatus { get; set; }
    }
}
