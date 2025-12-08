using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_IM_IncidentApproval_AssignedInvestigators")]
    public class IncidentApprovalInvestigators
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long AssignedInvestigatorsId { get; set; } // Primary Key
        public long IncidentApprovalId { get; set; }      // Foreign Key to Incident Approval
        public int RowNo { get; set; }                    // Row Number
        public long UserId { get; set; }                  // User ID
        public bool IsNew { get; set; }                   // Indicates if it's a new record
        public bool IsDelete { get; set; }                // Indicates if the record is marked for deletion
        public string Comments { get; set; }

        [NotMapped]
        public string UserName { get; set; }              // User Name (not mapped to the database)

        [NotMapped]
        public string DepartmentName { get; set; }        // Department Name (not mapped to the database)

        [NotMapped]
        public string DesignationName { get; set; }

        [NotMapped]
        public string AssignedBy { get; set; }

        [NotMapped]
        public DateTime AssignOn { get; set; }
    }
}
