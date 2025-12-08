using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentInvestigation_ReAssignedOpinionLog")]
    public class InvestigationReAssigned
    {
        [Key]
        public long ReAssignedOpinionLogId { get; set; } // IDENTITY(1,1)
        public long IncidentInvestigationId { get; set; }
        public string ReAssignedRemarks { get; set; } // Nullable
        public long OpinionId { get; set; }
        public long OpinionUserId { get; set; }
        public long ReAssignedOpinionUserId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]

        public string DepartmentName { get; set; }

        [NotMapped]

        public string DesignationName { get; set; }

        [NotMapped]

        public string OpinionNo { get; set; }

        [NotMapped]

        public string PreviousRespondentName { get; set; }

        [NotMapped]

        public string RespondentName { get; set; }

        [NotMapped]

        public string Comments { get; set; }

        [NotMapped]

        public string IncidentNo { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }

        
    }

    public class ReassignSave
    {
        public long IncidentInvestigationId { get; set; }
        public string ReAssignedRemarks { get; set; } // Nullable

        public List<OpinionReassign> opinionReassign { get; set; }

        [NotMapped]
        public long LoginUserId { get; set; }
        [NotMapped]
        public int ModuleId { get; set; }
        [NotMapped]
        public int MenuId { get; set; }

        [NotMapped]
        public string OpinionNo { get; set; }
    }
public class OpinionReassign
    {
        public long OpinionId { get; set; }
        public long OpinionUserId { get; set; }
        public long ReAssignedOpinionUserId { get; set; }

    }
   

}
