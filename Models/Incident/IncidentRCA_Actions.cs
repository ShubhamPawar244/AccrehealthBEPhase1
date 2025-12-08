using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentRCA_Actions")]
    public class IncidentRCA_Actions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long RCAActionsId { get; set; }
        public long RCAId { get; set; }
        public int RowNo { get; set; }
        public string AssignedTask { get; set; }
        public string RootCauseFinding { get; set; }
        public string RootCauseReference { get; set; }
        public long UserId { get; set; }
        public DateTime TargetDate { get; set; }
        public bool IsAddedInClosure { get; set; }
        public bool IsManuallyAdded { get; set; }
        public bool IsDelete { get; set; }
        public string RootCause { get; set; }
        public string ExistingControl { get; set; }
        public string EffectivenessMeasure { get; set; }
    }

    public class RCAActions
    {
        public int RowNo { get; set; }
        public string AssignedTask { get; set; }
        public string RootCauseFinding { get; set; }
        public string RootCauseReference { get; set; }
        public long UserId { get; set; }
        public DateTime TargetDate { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string UserName { get; set; }
        public string RootCause { get; set; }
        public string ExistingControl { get; set; }
        public string EffectivenessMeasure { get; set; }
    }
}
