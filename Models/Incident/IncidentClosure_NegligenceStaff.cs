using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentClosure_NegligenceStaff")]
    public class IncidentClosure_NegligenceStaff
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ClosureNegligenceStaffId { get; set; }
        public long IncidentClosureId { get; set; }
        public int StaffNegligenceId { get; set; }
        public long UserId { get; set; }
        public bool IsDelete { get; set; }

        public IncidentClosure_NegligenceStaff Clone()
        {
            return (IncidentClosure_NegligenceStaff)this.MemberwiseClone();
        }
    }

    public class NegligenceStaff
    {
        public long ClosureNegligenceStaffId { get; set; }
        public int StaffNegligenceId { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string NegligenceLevel { get; set; }
    }

    public class IncidentClosure_NegligenceStaffSave
    {
        public int StaffNegligenceId { get; set; }
        public long UserId { get; set; }
    }
}
