using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentClosure_Actions")]
    public class IncidentClosure_Actions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ClosureActionId { get; set; }
        public long IncidentClosureId { get; set; }
        public int RowNo { get; set; }
        public string TaskAssigned { get; set; }
        public DateTime TargetDate { get; set; }
        public long UserId { get; set; }
        public bool IsDelete { get; set; }

        public IncidentClosure_Actions Clone()
        {
            return (IncidentClosure_Actions)this.MemberwiseClone();
        }
    }

    public class Actions
    {
        public long ClosureActionId { get; set; }
        public int RowNo { get; set; }
        public string TaskAssigned { get; set; }
        public DateTime TargetDate { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
    }

    public class IncidentClosure_ActionsSave
    {
        public int RowNo { get; set; }
        public string TaskAssigned { get; set; }
        public DateTime TargetDate { get; set; }
        public long UserId { get; set; }
        public bool IsDelete { get; set; }
        public long ClosureActionId { get; set; }
    }
}
