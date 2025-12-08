
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System.Collections.Generic;
using WebAPI.Models.Common;
namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentInvestigationApproval")]
    public class IncidentInvestigationApproval
    {
        [Key]
        public long InvestigationApprovalId { get; set; }
        public long IncidentInvestigationId { get; set; }
        public long IncidentId { get; set; }
        public long FacilityId { get; set; }
        public long InvestigatorId { get; set; }
        public Nullable<long> InvestigationApprovalUserId { get; set; }
        public DateTime InvestigationApprovedDate { get; set; }
        public string ApproverRemarks { get; set; }
        public string ApproverStatus { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsDelete { get; set; }
        public bool IsEdited {  get; set; }

        [NotMapped]

        public string InvestigatorName { get; set; }

        [NotMapped]

        public string DepartmentName { get; set; }

        [NotMapped]

        public string DesignationName { get; set; }

        [NotMapped]

        public string IncidentNo { get; set; }

        [NotMapped]
        public DateTime IncidentDate { get; set; }

        [NotMapped]
        public DateTime ReportedDate { get; set; }

        [NotMapped]
        public DateTime? RequestReceivedDate { get; set; }

        [NotMapped]
        public string IncidentNumber { get; set; }

        [NotMapped]
        public string IncidentDetail { get; set; }

        [NotMapped]
        public string IncidentType { get; set; }

        [NotMapped]
        public string IncidentStatus { get; set; }

        [NotMapped]
        public string SubmittedBy { get; set; }

        [NotMapped]
        public DateTime? SubmittedDate { get; set; }

        [NotMapped]
        public int TATDays { get; set; }

        [NotMapped]
        public string TATCompliance { get; set; }

        [NotMapped]
        public int ModuleId { get; set; }

        [NotMapped]
        public int MenuId { get; set; }
        
        [NotMapped]
        public long LoginUserId { get; set; }

        [NotMapped]
        public int LocationDetails { get; set; }

        [NotMapped]
        public int IncidentStatusId { get; set; }
        
        [NotMapped]
        public string MailId { get; set; }

        [NotMapped]
        public string UserName { get; set; }

        [NotMapped]
        public string FacilityName { get; set; }
        [NotMapped]
        public long IncidentApprovalId { get; set; }
        public IncidentInvestigationApproval Clone()
        {
            return (IncidentInvestigationApproval)this.MemberwiseClone();
        }
    }

        public class IncidentInvestigationView
        {
            public IncidentInvestigationApproval Investigation { get; set; }
            public List<InvestigationActionTaken> ActionTaken { get; set; }
            public List<InvestigationEventSequence> EventSequence { get; set; }
            public List<InvestigationAttachment> Attachments { get; set; }
            public List<IncidentOpinion> Opinions { get; set; }
        }    
    public class IncidentInvestigationApprovalListParams
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int HeaderFacilityId { get; set; }
        public long LoginUserId { get; set; }
        public int ModuleId { get; set; }
        public int MenuId { get; set; }
        public long IncidentId { get; set; }
        public int IncidentDetailId { get; set; }
        public int InvestigatorId { get; set; }
        public int DepartmentId { get; set; }
        public string FacilityId { get; set; }
        public string FacilityName { get; set; }
        public DateTime? IncidentFromDate { get; set; }
        public DateTime? IncidentToDate { get; set; }
        public DateTime? RequestReceivedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
