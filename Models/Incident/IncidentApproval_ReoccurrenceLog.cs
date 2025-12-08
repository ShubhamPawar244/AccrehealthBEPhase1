using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentApproval_ReoccurrenceLog")]
    public class IncidentApproval_ReoccurrenceLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ReoccurrenceLogId { get; set; }
        public long IncidentApprovalId { get; set; }
        public string IncidentNo { get; set; }
        public long IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public DateTime IncidentDate { get; set; }
        public string LocationDetails { get; set; }
        public bool IsDelete { get; set; }
        public string IncidentReason { get; set; }
        public string Recommendation { get; set; }
    }
}
