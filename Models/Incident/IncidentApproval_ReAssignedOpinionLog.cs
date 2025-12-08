using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models.Incident
{
    [Table("tbl_im_IncidentApproval_ReAssignedOpinionLog")]
    public class IncidentApproval_ReAssignedOpinionLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ReAssignedOpinionLogId { get; set; }
        public long IncidentApprovalId { get; set; }
        public long OpinionId { get; set; }
        public long OpinionUserId { get; set; }
        public long ReAssignedOpinionUserId { get; set; }
        public string ReAssignedRemarks { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDelete { get; set; }

        [NotMapped]
        public string OpinionNo { get; set; }
        [NotMapped]
        public string PrevRespondentName { get; set; }
        [NotMapped]
        public string PrevInvDepartment { get; set; }
        [NotMapped]
        public string PrevInvDesignation { get; set; }
        [NotMapped]
        public string AssignedUserName { get; set; }
        [NotMapped]
        public string AssignUserDepartment { get; set; }
        [NotMapped]
        public string AssignUserDesignation { get; set; }
        [NotMapped]
        public DateTime ReAssignedDate { get; set; }
        [NotMapped]
        public string ReAssignedBy { get; set; }
    }
}
