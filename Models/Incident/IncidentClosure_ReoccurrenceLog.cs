using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentClosure_ReoccurrenceLog")]
    public class IncidentClosure_ReoccurrenceLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ReoccurrenceLogId { get; set; }
        public long IncidentClosureId { get; set; }
        public string IncidentNo { get; set; }
        public long IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public DateTime IncidentDate { get; set; }
        public string LocationDetails { get; set; }
        public bool IsDelete { get; set; }
        public string IncidentReason { get; set; }
        public string Recommendation { get; set; }

        public IncidentClosure_ReoccurrenceLog Clone()
        {
            return (IncidentClosure_ReoccurrenceLog)this.MemberwiseClone();
        }
    }

    public class IncidentClosure_ReoccurrenceLogSave
    {
        public string IncidentNo { get; set; }
        public long IncidentDetailId { get; set; }
        public string IncidentDetail { get; set; }
        public DateTime IncidentDate { get; set; }
        public string LocationDetails { get; set; }
        public string IncidentReason { get; set; }
        public string Recommendation { get; set; }
    }
}
