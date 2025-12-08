using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentClosure_ContributingFactor")]
    public class IncidentClosure_ContributingFactor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ContributingFactorId { get; set; }
        public long IncidentClosureId { get; set; }
        public int MainFactorId { get; set; }
        public int SubFactorId { get; set; }
        public bool IsDelete { get; set; }

        public IncidentClosure_ContributingFactor Clone()
        {
            return (IncidentClosure_ContributingFactor)this.MemberwiseClone();
        }
    }

    public class ContributingFactor
    {
        public long ContributingFactorId { get; set; }
        public int MainFactorId { get; set; }
        public int SubFactorId { get; set; }
        public string MainFactor { get; set; }
        public string MainFactorCode { get; set; }
        public string SubFactor { get; set; }
        public string SubFactorCode { get; set; }
    }

    public class IncidentClosure_ContributingFactorSave
    {
        public int MainFactorId { get; set; }
        public int SubFactorId { get; set; }
    }
}
