using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Data;
using System;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentInvestigation_Actions")]
    public class InvestigationActionTaken
    {
        [Key]
        public long InvestigationActionsId { get; set; }
        public long IncidentInvestigationId { get; set; }
        public int RowNo { get; set; }
        public string AssignedTask { get; set; }
        public long ResponsibleStaffId { get; set; }
        public DateTime TargetDate { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]

        public string ResponsibleStaffName { get; set; }

        [NotMapped]

        public string DepartmentName { get; set; }

        [NotMapped]

        public string DesignationName { get; set; }

        [NotMapped]

        public string TaskAssigned { get; set; }

        [NotMapped]

        public string Responsiblestaff { get; set; }

        [NotMapped]

        public long IncidentId { get; set; }
    }
}
