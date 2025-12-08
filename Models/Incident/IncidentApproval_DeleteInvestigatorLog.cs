using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_im_IncidentApproval_DeleteInvestigatorLog")]
    public class IncidentApproval_DeleteInvestigatorLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long DeleteInvestigatorLogId { get; set; }
        public long IncidentApprovalId {get;set;}
        public long IncidentId {get;set;}
        public long FacilityId {get;set;}
        public long IncidentInvestigationId {get;set;}
        public string OpinionId {get;set;}
        public long? InvestigationApprovalId {get;set;}
        public long InvestigatorId {get;set;}
        public long CreatedBy {get;set;}
        public DateTime CreatedDate {get;set;}
    }
}
