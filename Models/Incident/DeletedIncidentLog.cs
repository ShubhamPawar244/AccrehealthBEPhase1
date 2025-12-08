using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_DeletedIncidentLog")]
    public class DeletedIncidentLog
    {
        public long DeletedIncidentLogId { get; set; }
        // Incident Details
        public string IncidentNo { get; set; }
        public long IncidentId { get; set; }
        public string DeletedStatus { get; set; }
        public string DeletedReason { get; set; }
        public long? IncidentApprovalId { get; set; }
        public string IncidentInvestigationId { get; set; }
        public string InvestigationApprovalId { get; set; }
        public long? RCAId { get; set; }
        public long? IncidentClosureId { get; set; }
        public long DeletedBy { get; set; }
        public DateTime DeletedDate { get; set; }
    }
}
