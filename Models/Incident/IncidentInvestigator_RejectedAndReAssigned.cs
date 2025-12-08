using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.MainMaster;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentInvestigator_RejectedAndReAssigned")]
    public class IncidentInvestigator_RejectedAndReAssigned
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long InvestigatorRejectedId { get; set; }
        public long IncidentInvestigationId { get; set; }
        public long FacilityId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long RejectedInvestigatorId { get; set; }
        public DateTime? InvestigatorRejectedDate { get; set; }
        public string RejectedReason { get; set; }
        public bool IsAssigned { get; set; }
        public long AssignedBy { get; set; }
        public long? ReAssignedInvestigatorId { get; set; }
        public DateTime? InvestigatorReAssignedDate { get; set; }
        public string ReAssigneRemarks { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public string PrevInvestigatorName { get; set; }
        [NotMapped]
        public string PrevInvDepartment { get; set; }
        [NotMapped]
        public string PrevInvDesignation { get; set; }
        [NotMapped]
        public string AssignerUserName { get; set; }
        [NotMapped]
        public string AssignedUserName { get; set; }
        [NotMapped]
        public string AssignUserDepartment { get; set; }
        [NotMapped]
        public string AssignUserDesignation { get; set; }
    }

    public class ReplaceHistory
    {
        public long InvestigatorRejectedId { get; set; }
        public long IncidentInvestigationId { get; set; }
        public long FacilityId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long RejectedInvestigatorId { get; set; }
        public DateTime? InvestigatorRejectedDate { get; set; }
        public string RejectedReason { get; set; }
        public string PrevInvestigatorName { get; set; }
        public string PrevInvDepartment { get; set; }
        public string PrevInvDesignation { get; set; }
        public long AssignedInvestigatorsId { get; set; }
    }
}
