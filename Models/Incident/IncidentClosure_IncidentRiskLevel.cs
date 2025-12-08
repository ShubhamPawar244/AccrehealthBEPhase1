using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentClosure_IncidentRiskLevel")]
    public class IncidentClosure_IncidentRiskLevel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IncidentRiskLevelId { get; set; }
        public long IncidentClosureId { get; set; }
        public int CategoryAffectedId { get; set; }
        public int ConsequenceLevelId { get; set; }
        public int ConsequenceId { get; set; }
        public bool IsDelete { get; set; }

        public IncidentClosure_IncidentRiskLevel Clone()
        {
            return (IncidentClosure_IncidentRiskLevel)this.MemberwiseClone();
        }
    }

    public class IncidentRiskLevelClosure
    {
        public long IncidentRiskLevelId { get; set; }
        public int CategoryAffectedId { get; set; }
        public int ConsequenceLevelId { get; set; }
        public int ConsequenceId { get; set; }
        public string CategoryAffected {  get; set; }
        public string ConsequenceLevel {  get; set; }
        public string Consequence { get; set; }
    }

    public class IncidentClosure_IncidentRiskLevelSave
    {
        public int CategoryAffectedId { get; set; }
        public int ConsequenceLevelId { get; set; }
        public int ConsequenceId { get; set; }
    }
}
